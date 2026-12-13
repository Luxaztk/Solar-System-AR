using SolarSystemAR.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SolarSystemAR.UI
{
    /// <summary>
    /// Điều khiển cơ chế tự quay của hệ hành tinh:
    /// 1) Nút trên HUD chuyển chế độ tốc độ (1× → 2× → 0.5× → Dừng quay).
    /// 2) Khi đang mở <see cref="PlanetInfoPanel"/>, cho phép vuốt ngang ngoài vùng UI
    ///    để xoay thủ công thiên thể đang xem và tự tiếp tục quay sau khi thả tay.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlanetRotationController : MonoBehaviour
    {
        private static readonly float[] SpeedPresets = { 1f, 2f, 0.5f, 0f };
        private static readonly string[] PresetLabels = { "QUAY 1×", "QUAY 2×", "QUAY 0.5×", "DỪNG QUAY" };

        [SerializeField] private Button rotationButton;
        [SerializeField] private Text rotationButtonLabel;
        [SerializeField] private PlanetPreviewSelector selector;
        [SerializeField] private PlanetInfoPanel infoPanel;
        [Tooltip("Độ xoay (độ) cho mỗi pixel vuốt ngang.")]
        [SerializeField, Min(0.05f)] private float dragDegreesPerPixel = 0.35f;
        [SerializeField, Min(0f)] private float resumeDelaySeconds = 2f;

        private int presetIndex;
        private PlanetRuntimeView inspectedBody;
        private bool isDraggingPlanet;

        private void Awake()
        {
            if (rotationButton != null)
            {
                rotationButton.onClick.AddListener(CyclePreset);
            }
        }

        private void OnEnable()
        {
            if (selector != null)
            {
                selector.Selected += HandlePlanetSelected;
            }

            PlanetRuntimeView.RotationSettingsChanged += RefreshButtonLabel;
            ApplyPreset(presetIndex);
        }

        private void OnDisable()
        {
            if (selector != null)
            {
                selector.Selected -= HandlePlanetSelected;
            }

            PlanetRuntimeView.RotationSettingsChanged -= RefreshButtonLabel;
            isDraggingPlanet = false;
        }

        private void Update()
        {
            HandleInspectDrag();
        }

        /// <summary>Chuyển tuần tự qua các mức 1× → 2× → 0.5× → Dừng quay.</summary>
        public void CyclePreset()
        {
            presetIndex = (presetIndex + 1) % SpeedPresets.Length;
            ApplyPreset(presetIndex);
        }

        private void ApplyPreset(int index)
        {
            var speed = SpeedPresets[index];
            PlanetRuntimeView.IsRotationPaused = speed <= 0f;
            if (speed > 0f)
            {
                PlanetRuntimeView.RotationSpeedMultiplier = speed;
            }

            RefreshButtonLabel();
        }

        private void RefreshButtonLabel()
        {
            if (rotationButtonLabel == null) return;
            rotationButtonLabel.text = PlanetRuntimeView.IsRotationPaused
                ? PresetLabels[PresetLabels.Length - 1]
                : PresetLabels[presetIndex];
        }

        private void HandlePlanetSelected(PlanetRuntimeView body)
        {
            inspectedBody = body;
            isDraggingPlanet = false;
        }

        private void HandleInspectDrag()
        {
            if (inspectedBody == null || infoPanel == null || !infoPanel.gameObject.activeSelf)
            {
                isDraggingPlanet = false;
                return;
            }

            if (!UiPointer.TryGetActivePointer(out var pressedThisFrame, out var position, out var delta))
            {
                isDraggingPlanet = false;
                return;
            }

            if (pressedThisFrame)
            {
                isDraggingPlanet = !UiPointer.IsOverUi(position);
                return;
            }

            if (isDraggingPlanet && Mathf.Abs(delta.x) > 0.01f)
            {
                inspectedBody.ApplyManualSpin(-delta.x * dragDegreesPerPixel, resumeDelaySeconds);
            }
        }

#if UNITY_EDITOR
        public void Configure(Button button, Text label, PlanetPreviewSelector planetSelector, PlanetInfoPanel panel)
        {
            rotationButton = button;
            rotationButtonLabel = label;
            selector = planetSelector;
            infoPanel = panel;
        }
#endif
    }
}
