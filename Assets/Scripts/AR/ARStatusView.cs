using UnityEngine;
using UnityEngine.UI;

namespace SolarSystemAR.AR
{
    /// <summary>
    /// Phần hiển thị Canvas cho ARPlacementManager (thay cho OnGUI trước đây):
    /// dòng trạng thái (tự ưu tiên cảnh báo tracking kém từ <see cref="ApplicationManager"/>)
    /// và nút "Đặt lại" chỉ hiện khi đã đặt Mặt Trời.
    /// </summary>
    public sealed class ARStatusView : MonoBehaviour
    {
        private static readonly Color WarningColor = new(0.992f, 0.722f, 0.075f, 1f);

        [SerializeField] private ARPlacementManager placementManager;
        [SerializeField] private ApplicationManager applicationManager;
        [SerializeField] private Text statusText;
        [SerializeField] private Button resetButton;

        private Color m_NormalColor = new(0.624f, 0.706f, 0.800f, 1f);
        private bool m_HasCachedNormalColor;

        private void Awake()
        {
            if (statusText != null)
            {
                m_NormalColor = statusText.color;
                m_HasCachedNormalColor = true;
            }

            if (resetButton != null)
            {
                resetButton.onClick.AddListener(() => placementManager.ResetPlacement());
            }
        }

        private void OnEnable()
        {
            if (applicationManager == null)
            {
                applicationManager = FindAnyObjectByType<ApplicationManager>();
            }

            if (placementManager != null)
            {
                placementManager.StatusChanged += HandleStatusChanged;
                placementManager.SunPlaced += OnPlaced;
                placementManager.PlacementReset += OnReset;
            }

            if (applicationManager != null)
            {
                applicationManager.TrackingHealthChanged += HandleTrackingHealthChanged;
            }

            Refresh();
        }

        private void OnDisable()
        {
            if (placementManager != null)
            {
                placementManager.StatusChanged -= HandleStatusChanged;
                placementManager.SunPlaced -= OnPlaced;
                placementManager.PlacementReset -= OnReset;
            }

            if (applicationManager != null)
            {
                applicationManager.TrackingHealthChanged -= HandleTrackingHealthChanged;
            }
        }

        private void HandleStatusChanged(string _) => Refresh();
        private void HandleTrackingHealthChanged(bool _, string __) => Refresh();
        private void OnPlaced(UnityEngine.XR.ARFoundation.ARAnchor anchor, GameObject sun) => Refresh();
        private void OnReset() => Refresh();

        private void Refresh()
        {
            if (statusText != null)
            {
                var hasWarning = applicationManager != null &&
                                 !applicationManager.IsTrackingHealthy &&
                                 !string.IsNullOrEmpty(applicationManager.TrackingWarning);
                if (hasWarning)
                {
                    statusText.text = applicationManager.TrackingWarning;
                    statusText.color = WarningColor;
                }
                else
                {
                    statusText.text = placementManager != null ? placementManager.StatusMessage : string.Empty;
                    if (m_HasCachedNormalColor)
                    {
                        statusText.color = m_NormalColor;
                    }
                }
            }

            if (resetButton != null && placementManager != null)
            {
                resetButton.gameObject.SetActive(placementManager.HasPlacement);
            }
        }

#if UNITY_EDITOR
        public void Configure(ARPlacementManager manager, Text status, Button reset,
            ApplicationManager appManager = null)
        {
            placementManager = manager;
            applicationManager = appManager;
            statusText = status;
            resetButton = reset;
        }
#endif
    }
}
