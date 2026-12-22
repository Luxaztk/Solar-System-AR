using SolarSystemAR.Core;
using UnityEngine;

namespace SolarSystemAR.UI
{
    /// <summary>
    /// Chọn thiên thể bằng chạm, theo hình chiếu trên màn hình thay vì Physics.Raycast:
    /// mỗi thiên thể có "vùng chạm" tối thiểu ~48 dp quanh tâm, nên Sao Thủy (1 cm)
    /// hay Mặt Trời không collider vẫn chạm trúng ngay ở lần chạm đầu tiên.
    /// Nếu nhiều vùng chồng nhau, chọn thiên thể có tâm gần điểm chạm nhất.
    /// </summary>
    public sealed class PlanetPreviewSelector : MonoBehaviour
    {
        [SerializeField] private Camera raycastCamera;
        [SerializeField] private PlanetInfoPanel infoPanel;
        [SerializeField] private DiscoveryProgressController discoveryProgress;
        [Tooltip("Bán kính vùng chạm tối thiểu, đơn vị dp (Android khuyến nghị nút ≥ 48 dp).")]
        [SerializeField, Min(8f)] private float minTouchRadiusDp = 28f;
        [Tooltip("Ngưỡng dịch chuyển tối đa (dp) để tính là chạm chọn; vượt quá sẽ hiểu là vuốt xoay tay.")]
        [SerializeField, Min(4f)] private float maxTapDragDp = 14f;

        private bool isTrackingTap;
        private bool tapExceededDrag;
        private Vector2 tapStartPosition;
        private Vector2 tapLastPosition;

        public event System.Action<PlanetRuntimeView> Selected;

        private void OnDisable()
        {
            isTrackingTap = false;
            tapExceededDrag = false;
        }

        private void Update()
        {
            if (UiPointer.TryGetActivePointer(out var pressedThisFrame, out var screenPosition, out _))
            {
                if (pressedThisFrame)
                {
                    isTrackingTap = !UiPointer.IsOverUi(screenPosition);
                    tapExceededDrag = false;
                    tapStartPosition = screenPosition;
                    tapLastPosition = screenPosition;
                }
                else if (isTrackingTap)
                {
                    tapLastPosition = screenPosition;
                    if (Vector2.Distance(tapStartPosition, screenPosition) > DpToPixels(maxTapDragDp))
                    {
                        tapExceededDrag = true;
                    }
                }

                return;
            }

            if (!isTrackingTap)
            {
                return;
            }

            isTrackingTap = false;
            if (tapExceededDrag || UiPointer.IsOverUi(tapLastPosition))
            {
                return;
            }

            var cameraToUse = raycastCamera != null ? raycastCamera : Camera.main;
            if (cameraToUse == null)
            {
                return;
            }

            var picked = Pick(cameraToUse, tapLastPosition, DpToPixels(minTouchRadiusDp));
            if (picked == null)
            {
                return;
            }

            Select(picked);
        }

        /// <summary>
        /// Chọn một thiên thể như khi người dùng chạm vào nó: mở Info Panel, đánh dấu đã
        /// khám phá và phát <see cref="Selected"/>. DistanceTracker gọi hàm này khi người
        /// dùng đi tới sát thiên thể.
        /// </summary>
        public void Select(PlanetRuntimeView view)
        {
            if (view == null || view.Data == null)
            {
                return;
            }

            if (infoPanel != null)
            {
                infoPanel.Show(view.Data);
            }

            if (discoveryProgress != null)
            {
                discoveryProgress.MarkDiscovered(view.Data);
            }

            Selected?.Invoke(view);
        }

        /// <summary>Tìm thiên thể có vùng chạm chứa điểm chạm; null nếu không có.</summary>
        public static PlanetRuntimeView Pick(Camera camera, Vector2 screenPosition, float minRadiusPixels)
        {
            PlanetRuntimeView best = null;
            var bestScore = float.MaxValue;
            var halfFovTan = Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            var pixelsPerUnitAtOneMetre = camera.pixelHeight * 0.5f / halfFovTan;

            foreach (var view in PlanetRuntimeView.Active)
            {
                if (view == null || view.Data == null) continue;
                var centre = camera.WorldToScreenPoint(view.transform.position);
                if (centre.z <= camera.nearClipPlane) continue; // phía sau camera

                var projectedRadius = view.Radius / centre.z * pixelsPerUnitAtOneMetre;
                var hitRadius = Mathf.Max(projectedRadius, minRadiusPixels);
                var distance = Vector2.Distance(screenPosition, centre);
                if (distance > hitRadius) continue;

                // Ưu tiên tâm gần điểm chạm; hoà thì ưu tiên vật gần camera.
                var score = distance / hitRadius + centre.z * 1e-4f;
                if (score < bestScore)
                {
                    bestScore = score;
                    best = view;
                }
            }

            return best;
        }

        private static float DpToPixels(float dp)
        {
            var dpi = Screen.dpi > 0f ? Screen.dpi : 160f * Screen.height / 800f;
            return dp * dpi / 160f;
        }

#if UNITY_EDITOR
        public void Configure(Camera cameraValue, PlanetInfoPanel panel, DiscoveryProgressController discovery)
        {
            raycastCamera = cameraValue;
            infoPanel = panel;
            discoveryProgress = discovery;
        }
#endif
    }
}
