using System.Collections.Generic;
using UnityEngine;

namespace SolarSystemAR.Core
{
    /// <summary>
    /// Gốc của một prefab thiên thể. Cấu trúc prefab:
    /// <code>
    /// Root (PlanetRuntimeView, scale = đường kính theo SolarSystemScale)
    ///  ├─ Tilt (nghiêng theo trục quay thật)
    ///  │   └─ Body (sphere đường kính 1, tự quay quanh trục Y; Sao Thổ có Ring con)
    ///  └─ Nhãn 3D (PlanetLabel3D, tự giữ kích thước dễ đọc)
    /// </code>
    /// Không cần collider: việc chọn thiên thể dùng hình chiếu trên màn hình
    /// (xem PlanetPreviewSelector) nên vật thể nhỏ như Sao Thủy vẫn chạm trúng ngay.
    /// </summary>
    public sealed class PlanetRuntimeView : MonoBehaviour
    {
        private static readonly List<PlanetRuntimeView> ActiveViews = new();

        [SerializeField] private PlanetData data;
        [SerializeField] private Transform body;
        [SerializeField] private SolarSystemScale scale;
        [Tooltip("Nhân thêm kích thước (chỉ dùng trong scene demo; AR để 1).")]
        [SerializeField, Min(0.001f)] private float displayMultiplier = 1f;
        [SerializeField] private bool applyScaleOnAwake = true;

        /// <summary>Tất cả thiên thể đang hiển thị, dùng cho chọn bằng chạm.</summary>
        public static IReadOnlyList<PlanetRuntimeView> Active => ActiveViews;

        public PlanetData Data => data;
        public Transform Body => body != null ? body : transform;

        /// <summary>Bán kính thế giới của quả cầu (mét).</summary>
        public float Radius => transform.lossyScale.x * 0.5f;

        private void Awake()
        {
            if (applyScaleOnAwake)
            {
                ApplyScale(scale, displayMultiplier);
            }
        }

        private void OnEnable() => ActiveViews.Add(this);
        private void OnDisable() => ActiveViews.Remove(this);

        private void Update()
        {
            if (body != null)
            {
                body.Rotate(Vector3.up, VisualSpinDegreesPerSecond(data) * Time.deltaTime, Space.Self);
            }
        }

        /// <summary>Đặt kích thước theo thang tỉ lệ. Gọi lại được khi đổi thang lúc chạy.</summary>
        public void ApplyScale(SolarSystemScale scaleSettings, float multiplier = 1f)
        {
            if (scaleSettings == null) return;
            scale = scaleSettings;
            displayMultiplier = multiplier;
            transform.localScale = Vector3.one * (scaleSettings.DiameterMetres(data) * multiplier);
        }

        /// <summary>
        /// Tốc độ quay để nhìn thấy được: Trái Đất 1 vòng / 20 giây, các thiên thể khác
        /// tỉ lệ theo chu kỳ tự quay thật, kẹp trong [2, 40] độ/giây.
        /// </summary>
        public static float VisualSpinDegreesPerSecond(PlanetData planet)
        {
            if (planet == null || planet.RotationPeriodHours <= 0f) return 8f;
            const float earthDegreesPerSecond = 18f;
            return Mathf.Clamp(earthDegreesPerSecond * 23.93f / planet.RotationPeriodHours, 2f, 40f);
        }

#if UNITY_EDITOR
        public void Configure(PlanetData planetData, Transform bodyTransform, SolarSystemScale scaleSettings,
            float multiplier = 1f)
        {
            data = planetData;
            body = bodyTransform;
            scale = scaleSettings;
            displayMultiplier = multiplier;
            ApplyScale(scaleSettings, multiplier);
        }
#endif
    }
}
