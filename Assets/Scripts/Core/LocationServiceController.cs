using System.Collections;
using UnityEngine;

#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

namespace SolarSystemAR.Core
{
    /// <summary>
    /// Requests device location access and exposes a diagnostic GPS readout.
    /// GPS is for context and diagnostics only; it must not position planets.
    /// Mặc định KHÔNG xin quyền lúc mở app: quyền được xin khi người dùng đặt
    /// Mặt Trời (DistanceTracker) hoặc bấm "Yêu cầu / Thử lại" trong bảng GPS.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LocationServiceController : MonoBehaviour
    {
        [Header("Location Service")]
        [SerializeField]
        private bool m_RequestOnStart;

        [SerializeField, Min(1f)]
        private float m_InitializationTimeoutSeconds = 20f;

        [SerializeField, Min(1f)]
        private float m_DesiredAccuracyInMeters = 10f;

        [SerializeField, Min(0f)]
        private float m_UpdateDistanceInMeters = 10f;

        private Coroutine m_InitializationRoutine;
        private bool m_HasRequestedLocation;
        private bool m_HasLocationFix;
        private LocationInfo m_LastLocation;
        private string m_StatusMessage = "Vị trí chưa được yêu cầu.";

        /// <summary>Whether a GPS/location fix is currently available.</summary>
        public bool HasLocationFix => m_HasLocationFix;

        /// <summary>Latest diagnostic location. Check HasLocationFix before reading.</summary>
        public LocationInfo LastLocation => m_LastLocation;

        /// <summary>Human-readable permission and service state.</summary>
        public string StatusMessage => m_StatusMessage;

        /// <summary>Dịch vụ vị trí đã được khởi động (sau khi có quyền).</summary>
        public bool HasRequestedLocation => m_HasRequestedLocation;

        private void Start()
        {
            if (m_RequestOnStart)
            {
                RequestLocationAccess();
            }
        }

        private void Update()
        {
            if (!m_HasRequestedLocation)
            {
                return;
            }

            var service = Input.location;
            if (service.status == LocationServiceStatus.Running)
            {
                if (!service.isEnabledByUser)
                {
                    m_HasLocationFix = false;
                    m_StatusMessage = "Dịch vụ vị trí đã tắt trên thiết bị.";
                    return;
                }

                m_LastLocation = service.lastData;
                m_HasLocationFix = HasUsableFix(
                    service.status,
                    service.isEnabledByUser,
                    m_LastLocation.timestamp);
                m_StatusMessage = m_HasLocationFix
                    ? "Đã nhận dữ liệu vị trí; độ chính xác do thiết bị báo."
                    : "Dịch vụ đang chạy, chờ bản ghi vị trí đầu tiên.";
            }
            else
            {
                // Không giữ lại fix cũ khi Android dừng GPS hoặc Unity đang khởi tạo lại
                // service. DistanceTracker chỉ được phép so sánh với bản ghi đang hợp lệ.
                m_HasLocationFix = false;
                switch (service.status)
                {
                    case LocationServiceStatus.Failed:
                        m_StatusMessage = GetFailureMessage();
                        break;
                    case LocationServiceStatus.Initializing:
                        m_StatusMessage = "Đang khởi tạo dịch vụ vị trí...";
                        break;
                    case LocationServiceStatus.Stopped:
                        m_StatusMessage = "Dịch vụ vị trí đã dừng. Bấm Thử lại để khởi động lại.";
                        break;
                }
            }
        }

        /// <summary>
        /// Một bản ghi chỉ hợp lệ khi service đang chạy, vị trí được bật và timestamp dương.
        /// Tách thành hàm thuần để kiểm thử regression trạng thái GPS dừng/khởi tạo lại.
        /// </summary>
        public static bool HasUsableFix(LocationServiceStatus status, bool isEnabledByUser, double timestamp)
        {
            return status == LocationServiceStatus.Running && isEnabledByUser && timestamp > 0d;
        }

        /// <summary>
        /// Starts the Unity location service. On Android this triggers the
        /// operating-system permission prompt when permission has not been granted.
        /// </summary>
        public void RequestLocationAccess()
        {
            if (Input.location.status == LocationServiceStatus.Running)
            {
                m_HasRequestedLocation = true;
                m_StatusMessage = "Dịch vụ vị trí đang bật.";
                return;
            }

            if (m_InitializationRoutine != null)
            {
                StopCoroutine(m_InitializationRoutine);
                m_InitializationRoutine = null;
            }

            m_HasLocationFix = false;

#if UNITY_ANDROID && !UNITY_EDITOR
            // Xin quyền tường minh trước khi Start: Input.location.Start không đảm bảo
            // tự hiện hộp thoại quyền trên mọi phiên bản Android.
            if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
            {
                m_StatusMessage = "Đang chờ bạn cấp quyền vị trí...";
                var callbacks = new PermissionCallbacks();
                callbacks.PermissionGranted += _ => StartLocationService();
                callbacks.PermissionDenied += _ =>
                    m_StatusMessage = "Quyền vị trí bị từ chối. GPS chỉ dùng để chẩn đoán nên app vẫn chạy bình thường; " +
                                      "có thể cấp lại trong Cài đặt rồi bấm Thử lại.";
                callbacks.PermissionDeniedAndDontAskAgain += _ =>
                    m_StatusMessage = "Quyền vị trí bị từ chối vĩnh viễn. Vào Cài đặt > Ứng dụng > Solar System AR > Quyền để bật lại.";
                Permission.RequestUserPermission(Permission.FineLocation, callbacks);
                return;
            }
#endif

            StartLocationService();
        }

        private void StartLocationService()
        {
            if (this == null)
            {
                return;
            }

            m_HasRequestedLocation = true;
            m_StatusMessage = "Đang khởi tạo dịch vụ vị trí...";

            try
            {
                Input.location.Start(
                    m_DesiredAccuracyInMeters,
                    m_UpdateDistanceInMeters);
                m_InitializationRoutine = StartCoroutine(WaitForInitialization());
            }
            catch (System.Exception exception)
            {
                m_HasRequestedLocation = false;
                m_StatusMessage = $"Không thể khởi động dịch vụ vị trí: {exception.Message}";
                Debug.LogWarning($"[LocationService] {m_StatusMessage}", this);
            }
        }

        private IEnumerator WaitForInitialization()
        {
            var deadline = Time.realtimeSinceStartup + m_InitializationTimeoutSeconds;
            while (Input.location.status == LocationServiceStatus.Initializing &&
                   Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            m_InitializationRoutine = null;
            switch (Input.location.status)
            {
                case LocationServiceStatus.Running:
                    m_StatusMessage = "Dịch vụ vị trí đã bật; đang chờ dữ liệu GPS.";
                    break;

                case LocationServiceStatus.Failed:
                    m_StatusMessage = GetFailureMessage();
                    Debug.LogWarning($"[LocationService] {m_StatusMessage}", this);
                    break;

                case LocationServiceStatus.Initializing:
                    Input.location.Stop();
                    m_StatusMessage = $"Hết thời gian chờ ({m_InitializationTimeoutSeconds:F0} giây). " +
                                      "Kiểm tra quyền và dịch vụ vị trí rồi thử lại.";
                    Debug.LogWarning($"[LocationService] {m_StatusMessage}", this);
                    break;

                default:
                    m_StatusMessage = "Dịch vụ vị trí chưa khởi động. Hãy thử yêu cầu lại.";
                    break;
            }
        }

        private static string GetFailureMessage()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
            {
                return "Quyền vị trí bị từ chối hoặc chưa được cấp. Cấp quyền trong Cài đặt ứng dụng rồi thử lại.";
            }
#endif

            if (!Input.location.isEnabledByUser)
            {
                return "Dịch vụ vị trí đang tắt trên thiết bị. Bật Location/GPS rồi thử lại.";
            }

            return "Không nhận được vị trí. Kiểm tra tín hiệu hoặc quyền ứng dụng rồi thử lại.";
        }

        private void OnDestroy()
        {
            if (m_InitializationRoutine != null)
            {
                StopCoroutine(m_InitializationRoutine);
            }

            if (m_HasRequestedLocation && Input.location.status != LocationServiceStatus.Stopped)
            {
                Input.location.Stop();
            }
        }

        /// <summary>Trạng thái dịch vụ để hiển thị (Canvas: LocationDiagnosticsView).</summary>
        public string ServiceStateText => m_HasRequestedLocation
            ? Input.location.status.ToString()
            : "Chưa khởi động";

        /// <summary>Dịch vụ vị trí có bật trên thiết bị không, để hiển thị.</summary>
        public string EnabledStateText
        {
            get
            {
                if (!m_HasRequestedLocation)
                {
                    return "Chưa kiểm tra";
                }

                return Input.location.isEnabledByUser ? "Bật / được phép" : "Tắt hoặc chưa được phép";
            }
        }
    }
}
