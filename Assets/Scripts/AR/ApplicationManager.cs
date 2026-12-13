using System;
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
        }

        private void OnEnable()
        {
            ARSession.stateChanged += HandleSessionStateChanged;
            EvaluateTrackingHealth(forceNotify: true);
        }

        private void OnDisable()
        {
            ARSession.stateChanged -= HandleSessionStateChanged;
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
                NotTrackingReason.InsufficientFeatures => $"{baseHint} (hướng camera vào bề mặt có chi tiết).",
                NotTrackingReason.Relocalizing => $"{baseHint} (đang định vị lại vị trí).",
                NotTrackingReason.CameraUnavailable => "Không thể truy cập camera. Hãy kiểm tra quyền camera.",
                _ => $"{baseHint}.",
            };
        }
    }
}
