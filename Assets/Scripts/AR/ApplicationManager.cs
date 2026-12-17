using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace SolarSystemAR.AR
{
    /// <summary>
    /// Giám sát vòng đời phiên ARCore (trạng thái tracking, pause/resume, giữ màn hình sáng)
    /// và phát cảnh báo khi tracking kém để <see cref="ARStatusView"/> hiển thị trên HUD.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ApplicationManager : MonoBehaviour
    {
        [Header("Hiệu năng")]
        [Tooltip("Khung hình mục tiêu. Android mặc định 30 fps làm hình camera và hành tinh trông giật/trễ.")]
        [SerializeField, Range(30, 120)] private int m_TargetFrameRate = 60;

        [Tooltip("Chọn cấu hình camera ARCore 60 fps nếu thiết bị hỗ trợ (tracking mượt hơn khi di chuyển).")]
        [SerializeField] private bool m_PreferHighFrameRateCamera = true;

        [SerializeField] private ARCameraManager m_CameraManager;

        private const int MaxCameraConfigurationAttempts = 3;

        private bool m_CameraConfigured;
        private int m_CameraConfigurationAttempts;
        private bool m_IsTrackingHealthy = true;
        private string m_TrackingWarning = string.Empty;
        private int m_PreviousSleepTimeout = SleepTimeout.SystemSetting;

        /// <summary>True khi ARSession đang tracking ổn định (hoặc đang chạy trong Editor).</summary>
        public bool IsTrackingHealthy => m_IsTrackingHealthy;

        /// <summary>Thông báo cảnh báo hiện tại; rỗng khi tracking bình thường.</summary>
        public string TrackingWarning => m_TrackingWarning;

        /// <summary>Phát sự kiện (isHealthy, warningMessage) mỗi khi trạng thái tracking đổi.</summary>
        public event Action<bool, string> TrackingHealthChanged;

        private void Awake()
        {
            m_PreviousSleepTimeout = Screen.sleepTimeout;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = m_TargetFrameRate;
            if (m_CameraManager == null) m_CameraManager = FindAnyObjectByType<ARCameraManager>();
        }

        private void OnEnable()
        {
            ARSession.stateChanged += HandleSessionStateChanged;
            if (m_CameraManager != null && m_PreferHighFrameRateCamera && !m_CameraConfigured)
            {
                m_CameraManager.frameReceived += HandleFirstCameraFrame;
            }

            EvaluateTrackingHealth(forceNotify: true);
        }

        private void OnDisable()
        {
            ARSession.stateChanged -= HandleSessionStateChanged;
            if (m_CameraManager != null) m_CameraManager.frameReceived -= HandleFirstCameraFrame;
        }

        /// <summary>
        /// Lần đầu có hình camera: chọn cấu hình 60 fps (độ phân giải gần 1280×720 nhất) nếu có.
        /// Cấu hình camera chỉ đọc được khi phiên ARCore đã chạy nên không làm trong Awake.
        /// </summary>
        private void HandleFirstCameraFrame(ARCameraFrameEventArgs _)
        {
            m_CameraConfigurationAttempts++;
            try
            {
                using var configurations = m_CameraManager.GetConfigurations(Allocator.Temp);
                if (!configurations.IsCreated || configurations.Length == 0)
                {
                    HandleCameraConfigurationFailure("ARCore chưa trả về cấu hình camera.");
                    return;
                }

                var best = -1;
                var bestScore = int.MaxValue;
                for (var i = 0; i < configurations.Length; i++)
                {
                    var config = configurations[i];
                    if (!config.framerate.HasValue || config.framerate.Value < m_TargetFrameRate) continue;
                    var score = CameraConfigurationScore(
                        config.width,
                        config.height,
                        config.framerate.Value,
                        m_TargetFrameRate);
                    if (score < bestScore)
                    {
                        bestScore = score;
                        best = i;
                    }
                }

                if (best < 0)
                {
                    m_CameraConfigured = true;
                    m_CameraManager.frameReceived -= HandleFirstCameraFrame;
                    Debug.Log($"[ApplicationManager] Thiết bị không có cấu hình camera ARCore " +
                              $">= {m_TargetFrameRate} fps; giữ mặc định.");
                    return;
                }

                var chosen = configurations[best];
                var current = m_CameraManager.currentConfiguration;
                if (!current.HasValue || current.Value != chosen)
                {
                    m_CameraManager.currentConfiguration = chosen;
                }

                m_CameraConfigured = true;
                m_CameraManager.frameReceived -= HandleFirstCameraFrame;
                Debug.Log($"[ApplicationManager] Camera ARCore: {chosen}.");
            }
            catch (Exception exception)
            {
                HandleCameraConfigurationFailure($"Không đổi được cấu hình camera: {exception.Message}");
            }
        }

        private void HandleCameraConfigurationFailure(string message)
        {
            if (m_CameraConfigurationAttempts >= MaxCameraConfigurationAttempts)
            {
                m_CameraConfigured = true;
                m_CameraManager.frameReceived -= HandleFirstCameraFrame;
                Debug.LogWarning($"[ApplicationManager] {message} Giữ cấu hình mặc định sau " +
                                 $"{m_CameraConfigurationAttempts} lần thử.");
            }
        }

        /// <summary>
        /// Ưu tiên đúng FPS mục tiêu trước, rồi mới chọn độ phân giải gần 1280×720.
        /// Tránh chọn 90/120 fps chỉ vì độ phân giải gần hơn khi app đang chạy 60 fps.
        /// </summary>
        public static int CameraConfigurationScore(int width, int height, int frameRate, int targetFrameRate)
        {
            const int frameRateWeight = 100000;
            return Mathf.Abs(frameRate - targetFrameRate) * frameRateWeight +
                   Mathf.Abs(width - 1280) + Mathf.Abs(height - 720);
        }

        private void OnDestroy()
        {
            Screen.sleepTimeout = m_PreviousSleepTimeout;
        }

        private void Update()
        {
            EvaluateTrackingHealth(forceNotify: false);
        }

        private void OnApplicationPause(bool paused)
        {
            if (!paused)
            {
                EvaluateTrackingHealth(forceNotify: true);
            }
        }

        private void HandleSessionStateChanged(ARSessionStateChangedEventArgs args)
        {
            EvaluateTrackingHealth(forceNotify: false);
        }

        private void EvaluateTrackingHealth(bool forceNotify)
        {
            ComputeTrackingState(out var healthy, out var warning);
            if (!forceNotify && healthy == m_IsTrackingHealthy && warning == m_TrackingWarning)
            {
                return;
            }

            m_IsTrackingHealthy = healthy;
            m_TrackingWarning = warning;
            TrackingHealthChanged?.Invoke(m_IsTrackingHealthy, m_TrackingWarning);
        }

        private static void ComputeTrackingState(out bool healthy, out string warning)
        {
#if UNITY_EDITOR
            healthy = true;
            warning = string.Empty;
            return;
#else
            var state = ARSession.state;
            switch (state)
            {
                case ARSessionState.Unsupported:
                    healthy = false;
                    warning = "Thiết bị không hỗ trợ ARCore.";
                    return;

                case ARSessionState.NeedsInstall:
                case ARSessionState.Installing:
                    healthy = false;
                    warning = "Đang cài đặt hoặc cần cập nhật Google Play Services for AR.";
                    return;

                case ARSessionState.SessionInitializing:
                    healthy = false;
                    warning = "Đang khởi tạo AR... Giữ máy ổn định, quét lại xung quanh.";
                    return;

                case ARSessionState.SessionTracking:
                    var reason = ARSession.notTrackingReason;
                    if (reason == NotTrackingReason.None)
                    {
                        healthy = true;
                        warning = string.Empty;
                        return;
                    }

                    healthy = false;
                    warning = FormatNotTrackingWarning(reason);
                    return;

                case ARSessionState.None:
                case ARSessionState.CheckingAvailability:
                case ARSessionState.Ready:
                default:
                    // Chưa bắt đầu tracking hoặc đang sẵn sàng; không đè thông báo hướng dẫn ban đầu.
                    healthy = true;
                    warning = string.Empty;
                    return;
            }
#endif
        }

        private static string FormatNotTrackingWarning(NotTrackingReason reason)
        {
            const string baseHint = "Giữ máy ổn định, quét lại xung quanh";
            return reason switch
            {
                NotTrackingReason.InsufficientLight => $"{baseHint} (thiếu ánh sáng).",
                NotTrackingReason.ExcessiveMotion => $"{baseHint} (di chuyển chậm lại).",
                NotTrackingReason.InsufficientFeatures => $"{baseHint} (hướng camera vào bề mặt có chi tiết, đừng để vật che sát camera).",
                NotTrackingReason.Relocalizing => "Đang định vị lại sau khi bị che. Đứng yên 1–2 giây, hướng camera vào chỗ cũ.",
                NotTrackingReason.CameraUnavailable => "Không thể truy cập camera. Hãy kiểm tra quyền camera.",
                _ => $"{baseHint}.",
            };
        }
    }
}
