using SolarSystemAR.AR;
using SolarSystemAR.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SolarSystemAR.UI
{
    /// <summary>
    /// Điều khiển cơ chế tự quay, quỹ đạo, trục/hướng quay và mặt cắt của hệ hành tinh:
    /// 1) Nút trên HUD chuyển chế độ tốc độ (1× → 2× → 0.5× → Dừng quay).
    /// 2) Nút trên HUD bật/tắt trục quay, hướng quay và vòng quỹ đạo.
    /// 3) Khi mở <see cref="PlanetInfoPanel"/>, tự tạm dừng quỹ đạo để dễ quan sát,
    ///    bật/tắt Mặt cắt lớp 3D và cho phép vuốt ngang xoay tay 360°.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlanetRotationController : MonoBehaviour
    {
        private static readonly float[] SpeedPresets = { 1f, 2f, 0.5f, 0f };
        private static readonly string[] PresetLabels = { "QUAY 1×", "QUAY 2×", "QUAY 0.5×", "DỪNG QUAY" };

        [SerializeField] private Button rotationButton;
        [SerializeField] private Text rotationButtonLabel;
        [SerializeField] private Button guidesButton;
        [SerializeField] private Text guidesButtonLabel;
        [SerializeField] private SolarSystemManager solarSystem;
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

            if (guidesButton != null)
            {
                guidesButton.onClick.AddListener(ToggleGuides);
            }
        }

        private void OnEnable()
        {
            if (selector != null)
            {
                selector.Selected += HandlePlanetSelected;
            }

            if (infoPanel != null)
            {
                infoPanel.CutawayToggled += HandleCutawayToggled;
            }

            PlanetRuntimeView.RotationSettingsChanged += RefreshButtonLabel;
            PlanetRuntimeView.GuidesVisibilityChanged += RefreshGuidesLabel;
            ApplyPreset(presetIndex);
            RefreshGuidesLabel();
        }

        private void OnDisable()
        {
            if (selector != null)
            {
                selector.Selected -= HandlePlanetSelected;
            }

            if (infoPanel != null)
            {
                infoPanel.CutawayToggled -= HandleCutawayToggled;
            }

            PlanetRuntimeView.RotationSettingsChanged -= RefreshButtonLabel;
            PlanetRuntimeView.GuidesVisibilityChanged -= RefreshGuidesLabel;
            ClearActiveCutaway();
            isDraggingPlanet = false;
            if (solarSystem != null) solarSystem.IsOrbitPausedForInspection = false;
        }

        private void Update()
        {
            var isPanelOpen = infoPanel != null && infoPanel.gameObject.activeSelf;
            if (solarSystem != null)
            {
                solarSystem.IsOrbitPausedForInspection = isPanelOpen;
            }

            if (!isPanelOpen && inspectedBody != null && inspectedBody.IsCutaway)
            {
                inspectedBody.SetCutaway(false);
            }

            HandleInspectDrag(isPanelOpen);
        }

        /// <summary>Chuyển tuần tự qua các mức 1× → 2× → 0.5× → Dừng quay.</summary>
        public void CyclePreset()
        {
            presetIndex = (presetIndex + 1) % SpeedPresets.Length;
            ApplyPreset(presetIndex);
        }

        /// <summary>Bật/tắt hiển thị trục tự quay, mũi tên hướng quay và vòng quỹ đạo.</summary>
        public void ToggleGuides()
        {
            var next = !PlanetRuntimeView.ShowAxisGuides;
            PlanetRuntimeView.ShowAxisGuides = next;
            if (solarSystem != null)
            {
                solarSystem.ShowOrbits = next;
            }

            RefreshGuidesLabel();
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

        private void RefreshGuidesLabel()
        {
            if (guidesButtonLabel == null) return;
            guidesButtonLabel.text = PlanetRuntimeView.ShowAxisGuides ? "TRỤC: BẬT" : "TRỤC: TẮT";
        }

        private void HandlePlanetSelected(PlanetRuntimeView body)
        {
            if (inspectedBody != null && inspectedBody != body && inspectedBody.IsCutaway)
            {
                inspectedBody.SetCutaway(false);
            }

            inspectedBody = body;
            isDraggingPlanet = false;
        }

        private void HandleCutawayToggled(bool active)
        {
            if (inspectedBody != null)
            {
                inspectedBody.SetCutaway(active);
            }
        }

        private void ClearActiveCutaway()
        {
            if (inspectedBody != null && inspectedBody.IsCutaway)
            {
                inspectedBody.SetCutaway(false);
            }
        }

        private void HandleInspectDrag(bool isPanelOpen)
        {
            if (!isPanelOpen || inspectedBody == null)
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
        public void Configure(Button button, Text label, PlanetPreviewSelector planetSelector, PlanetInfoPanel panel,
            SolarSystemManager system = null, Button guides = null, Text guidesLabel = null)
        {
            rotationButton = button;
            rotationButtonLabel = label;
            guidesButton = guides;
            guidesButtonLabel = guidesLabel;
            solarSystem = system;
            selector = planetSelector;
            infoPanel = panel;
        }
#endif
    }
}
