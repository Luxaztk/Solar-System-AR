using UnityEngine;

namespace SolarSystemAR.UI
{
    /// <summary>
    /// Ép một khối UI vào vùng an toàn của màn hình (tránh tai thỏ, lỗ camera và thanh
    /// điều hướng cử chỉ). Anchor gốc được lưu lại rồi ánh xạ vào <see cref="Screen.safeArea"/>,
    /// nên dùng được cho cả khối phủ toàn màn hình (HUD) lẫn khối neo cạnh dưới (Info Panel).
    /// Phần tử phải nằm trong một cha phủ toàn màn hình (Canvas hoặc overlay toàn màn hình).
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    [DisallowMultipleComponent]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        [SerializeField, HideInInspector] private Vector2 designAnchorMin;
        [SerializeField, HideInInspector] private Vector2 designAnchorMax;
        [SerializeField, HideInInspector] private bool hasDesignAnchors;

        private Rect lastSafeArea;
        private Vector2Int lastScreenSize;

        private RectTransform Rect => (RectTransform)transform;

        private void Awake()
        {
            CaptureDesignAnchors();
            Apply();
        }

        private void OnEnable() => Apply();

        private void Update()
        {
            if (Screen.safeArea != lastSafeArea || Screen.width != lastScreenSize.x || Screen.height != lastScreenSize.y)
            {
                Apply();
            }
        }

        private void CaptureDesignAnchors()
        {
            if (hasDesignAnchors) return;
            designAnchorMin = Rect.anchorMin;
            designAnchorMax = Rect.anchorMax;
            hasDesignAnchors = true;
        }

        private void Apply()
        {
            CaptureDesignAnchors();
            lastSafeArea = Screen.safeArea;
            lastScreenSize = new Vector2Int(Screen.width, Screen.height);
            if (Screen.width <= 0 || Screen.height <= 0) return;

            var safeMin = new Vector2(lastSafeArea.xMin / Screen.width, lastSafeArea.yMin / Screen.height);
            var safeMax = new Vector2(lastSafeArea.xMax / Screen.width, lastSafeArea.yMax / Screen.height);
            Rect.anchorMin = MapIntoSafeArea(designAnchorMin, safeMin, safeMax);
            Rect.anchorMax = MapIntoSafeArea(designAnchorMax, safeMin, safeMax);
        }

        /// <summary>Ánh xạ một anchor (0–1 theo màn hình) vào vùng an toàn (0–1 theo màn hình).</summary>
        public static Vector2 MapIntoSafeArea(Vector2 designAnchor, Vector2 safeMin, Vector2 safeMax)
        {
            return new Vector2(
                Mathf.Lerp(safeMin.x, safeMax.x, designAnchor.x),
                Mathf.Lerp(safeMin.y, safeMax.y, designAnchor.y));
        }
    }
}
