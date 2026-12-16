using System.Globalization;
using SolarSystemAR.AR;
using SolarSystemAR.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SolarSystemAR.UI
{
    /// <summary>
    /// Bảng chẩn đoán GPS trên Canvas (thay cho OnGUI của LocationServiceController).
    /// Mở/đóng bằng nút "GPS" trên HUD; cập nhật 2 lần/giây khi đang mở.
    /// </summary>
    public sealed class LocationDiagnosticsView : MonoBehaviour
    {
        [SerializeField] private LocationServiceController controller;
        [Tooltip("Nếu có: thêm khoảng cách ARCore tới Mặt Trời và so sánh quãng đường AR/GPS.")]
        [SerializeField] private DistanceTracker distanceTracker;
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Text bodyText;
        [SerializeField] private Button toggleButton;
        [SerializeField] private Button retryButton;
        [SerializeField] private Button closeButton;

        private float nextRefresh;

        private void Awake()
        {
            if (toggleButton != null) toggleButton.onClick.AddListener(() => SetOpen(!panelRoot.activeSelf));
            if (closeButton != null) closeButton.onClick.AddListener(() => SetOpen(false));
            if (retryButton != null) retryButton.onClick.AddListener(() => controller.RequestLocationAccess());
        }

        private void SetOpen(bool open)
        {
            panelRoot.SetActive(open);
            nextRefresh = 0f;
        }

        private void Update()
        {
            if (!panelRoot.activeSelf || controller == null || Time.unscaledTime < nextRefresh) return;
            nextRefresh = Time.unscaledTime + 0.5f;

            var text = $"Trạng thái: <b>{controller.ServiceStateText}</b>\n" +
                       $"Vị trí trên máy: {controller.EnabledStateText}\n" +
                       $"{controller.StatusMessage}";
            if (controller.HasLocationFix)
            {
                var c = CultureInfo.InvariantCulture;
                var l = controller.LastLocation;
                text += $"\n\nVĩ độ: {l.latitude.ToString("F6", c)}\n" +
                        $"Kinh độ: {l.longitude.ToString("F6", c)}\n" +
                        $"Sai số báo cáo: ±{l.horizontalAccuracy.ToString("F1", c)} m";
            }

            if (distanceTracker != null)
            {
                var c = CultureInfo.InvariantCulture;
                text += distanceTracker.DistanceFromSunMetres >= 0f
                    ? $"\n\nCách Mặt Trời (ARCore): {distanceTracker.DistanceFromSunMetres.ToString("0.0", c)} m"
                    : "\n\nChưa đặt Mặt Trời.";
                text += $"\n{distanceTracker.GpsStatusLine}";
                if (distanceTracker.HasDriftWarning)
                {
                    text += $"\n<color=#FDB813>{distanceTracker.DriftWarning}</color>";
                }
            }

            bodyText.text = text;
        }

#if UNITY_EDITOR
        public void Configure(LocationServiceController locationController, GameObject root, Text body,
            Button toggle, Button retry, Button close, DistanceTracker tracker = null)
        {
            controller = locationController;
            distanceTracker = tracker;
            panelRoot = root;
            bodyText = body;
            toggleButton = toggle;
            retryButton = retry;
            closeButton = close;
        }
#endif
    }
}
