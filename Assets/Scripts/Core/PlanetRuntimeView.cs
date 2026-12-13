using System;
using System.Collections.Generic;
using UnityEngine;

namespace SolarSystemAR.Core
{
    /// <summary>
    /// Gốc của một prefab thiên thể. Cấu trúc prefab:
    /// <code>
    /// Root (PlanetRuntimeView, scale = đường kính hiển thị theo SolarSystemScale)
    ///  ├─ Tilt (nghiêng theo trục quay thật)
    ///  │   ├─ Body (sphere đường kính 1, tự quay quanh trục Y cục bộ)
    ///  │   └─ Ring (riêng Sao Thổ, gắn dưới Tilt để không quay cứng theo Body)
    ///  └─ Nhãn 3D (PlanetLabel3D, tự giữ kích thước dễ đọc)
    /// </code>
    /// Không cần collider: việc chọn thiên thể dùng hình chiếu trên màn hình
    /// (xem PlanetPreviewSelector) nên vật thể nhỏ như Sao Thủy vẫn chạm trúng ngay.
    /// </summary>
    public sealed class PlanetRuntimeView : MonoBehaviour
    {
        private static readonly List<PlanetRuntimeView> ActiveViews = new();

        private static bool s_IsRotationPaused;
        private static float s_RotationSpeedMultiplier = 1f;

        [SerializeField] private PlanetData data;
        [SerializeField] private Transform body;
        [SerializeField] private SolarSystemScale scale;
        [Tooltip("Nhân thêm kích thước (chỉ dùng trong scene demo; AR để 1).")]
        [SerializeField, Min(0.001f)] private float displayMultiplier = 1f;
        [SerializeField] private bool applyScaleOnAwake = true;

        private float manualSpinResumeTime;

        /// <summary>Tất cả thiên thể đang hiển thị, dùng cho chọn bằng chạm.</summary>
        public static IReadOnlyList<PlanetRuntimeView> Active => ActiveViews;

        /// <summary>Tạm dừng tự quay cho toàn bộ hệ hành tinh.</summary>
        public static bool IsRotationPaused
        {
            get => s_IsRotationPaused;
            set
            {
                if (s_IsRotationPaused == value) return;
                s_IsRotationPaused = value;
                RotationSettingsChanged?.Invoke();
            }
        }

        /// <summary>Hệ số nhân tốc độ tự quay toàn cục (mặc định 1x).</summary>
        public static float RotationSpeedMultiplier
        {
            get => s_RotationSpeedMultiplier;
            set
            {
                var clamped = Mathf.Clamp(value, 0f, 8f);
                if (Mathf.Approximately(s_RotationSpeedMultiplier, clamped)) return;
                s_RotationSpeedMultiplier = clamped;
                RotationSettingsChanged?.Invoke();
            }
        }

        public static event Action RotationSettingsChanged;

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
            if (body == null || s_IsRotationPaused || s_RotationSpeedMultiplier <= 0f)
            {
                return;
            }

            if (Time.unscaledTime < manualSpinResumeTime)
            {
                return;
            }

            // Hệ tọa độ tay trái của Unity: góc âm quanh trục +Y quay ngược chiều kim đồng hồ
            // khi nhìn từ cực Bắc (Tây → Đông, đúng chiều tự quay của Trái Đất).
            // Sao Kim (177.4°) và Sao Thiên Vương (97.77°) tự động quay nghịch chiều nhờ Tilt > 90°.
            var degrees = VisualSpinDegreesPerSecond(data) * s_RotationSpeedMultiplier * Time.deltaTime;
            body.Rotate(Vector3.up, -degrees, Space.Self);
        }

        /// <summary>
        /// Xoay thủ công quả cầu quanh trục tự quay cục bộ (dùng cho thao tác vuốt quan sát)
        /// và tạm hoãn tự quay trong <paramref name="resumeDelaySeconds"/> giây.
        /// </summary>
        public void ApplyManualSpin(float deltaDegrees, float resumeDelaySeconds = 2f)
        {
            if (body == null) return;
            body.Rotate(Vector3.up, deltaDegrees, Space.Self);
            manualSpinResumeTime = Time.unscaledTime + Mathf.Max(0f, resumeDelaySeconds);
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
        /// Tốc độ quay hiển thị (độ/giây): Trái Đất 18°/s (1 vòng / 20 giây), các thiên thể khác
        /// tỉ lệ theo chu kỳ tự quay thật và nén lũy thừa 0.55 trong [0.6, 45] độ/giây để giữ rõ
        /// thứ tự nhanh–chậm (Sao Mộc ~29°/s → Trái Đất 18°/s → Sao Thủy ~1.9°/s → Sao Kim ~0.9°/s).
        /// </summary>
        public static float VisualSpinDegreesPerSecond(PlanetData planet)
        {
            if (planet == null || planet.RotationPeriodHours <= 0f) return 8f;
            const float earthDegreesPerSecond = 18f;
            const float earthRotationHours = 23.93f;
            var ratio = earthRotationHours / planet.RotationPeriodHours;
            return Mathf.Clamp(earthDegreesPerSecond * Mathf.Pow(ratio, 0.55f), 0.6f, 45f);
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
