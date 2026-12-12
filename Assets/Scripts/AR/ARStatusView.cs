using UnityEngine;
using UnityEngine.UI;

namespace SolarSystemAR.AR
{
    /// <summary>
    /// Phần hiển thị Canvas cho ARPlacementManager (thay cho OnGUI trước đây):
    /// dòng trạng thái và nút "Đặt lại" chỉ hiện khi đã đặt Mặt Trời.
    /// </summary>
    public sealed class ARStatusView : MonoBehaviour
    {
        [SerializeField] private ARPlacementManager placementManager;
        [SerializeField] private Text statusText;
        [SerializeField] private Button resetButton;

        private void Awake()
        {
            if (resetButton != null)
            {
                resetButton.onClick.AddListener(() => placementManager.ResetPlacement());
            }
        }

        private void OnEnable()
        {
            if (placementManager == null) return;
            placementManager.StatusChanged += Refresh;
            placementManager.SunPlaced += OnPlaced;
            placementManager.PlacementReset += OnReset;
            Refresh(placementManager.StatusMessage);
        }

        private void OnDisable()
        {
            if (placementManager == null) return;
            placementManager.StatusChanged -= Refresh;
            placementManager.SunPlaced -= OnPlaced;
            placementManager.PlacementReset -= OnReset;
        }

        private void OnPlaced(UnityEngine.XR.ARFoundation.ARAnchor anchor, GameObject sun) => Refresh(placementManager.StatusMessage);
        private void OnReset() => Refresh(placementManager.StatusMessage);

        private void Refresh(string message)
        {
            if (statusText != null) statusText.text = message;
            if (resetButton != null) resetButton.gameObject.SetActive(placementManager.HasPlacement);
        }

#if UNITY_EDITOR
        public void Configure(ARPlacementManager manager, Text status, Button reset)
        {
            placementManager = manager;
            statusText = status;
            resetButton = reset;
        }
#endif
    }
}
