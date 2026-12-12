using UnityEngine;

namespace SolarSystemAR.Core
{
    /// <summary>
    /// Thang tỉ lệ dùng chung cho toàn bộ app.
    /// <list type="bullet">
    /// <item>Khoảng cách: đúng tỉ lệ, qua <see cref="ScaleCalculator"/> với <see cref="MetresPerAU"/>.</item>
    /// <item>Kích thước 8 hành tinh: đúng tỉ lệ với nhau, neo theo <see cref="EarthDiameterMetres"/>.</item>
    /// <item>Mặt Trời: thu nhỏ còn <see cref="SunDiameterMetres"/> (thật ra gấp 109 lần Trái Đất),
    /// nếu không sẽ nuốt quỹ đạo Sao Thủy và Sao Kim. App cần ghi rõ điều này cho người học.</item>
    /// </list>
    /// Hai thang (khoảng cách và kích thước) không thể đồng thời đúng tỉ lệ:
    /// ở 1 m/AU, Trái Đất thật chỉ 0,09 mm.
    /// </summary>
    [CreateAssetMenu(fileName = "SolarSystemScale", menuName = "Solar System AR/Solar System Scale")]
    public sealed class SolarSystemScale : ScriptableObject
    {
        [Tooltip("Số mét ngoài đời cho 1 AU. 1 m/AU → Sao Hải Vương cách Mặt Trời ~30 m.")]
        [SerializeField, Min(0.01f)] private float metresPerAU = ScaleCalculator.DefaultMetresPerAU;

        [Tooltip("Đường kính Trái Đất trong AR (mét). Các hành tinh khác suy ra theo bán kính thật.")]
        [SerializeField, Min(0.001f)] private float earthDiameterMetres = 0.03f;

        [Tooltip("Đường kính Mặt Trời trong AR (mét). Phải nhỏ hơn 2 × quỹ đạo Sao Thủy (0,774 × m/AU).")]
        [SerializeField, Min(0.01f)] private float sunDiameterMetres = 0.6f;

        public float MetresPerAU => metresPerAU;
        public float EarthDiameterMetres => earthDiameterMetres;
        public float SunDiameterMetres => sunDiameterMetres;

        /// <summary>Đường kính hiển thị (mét) của một thiên thể theo thang này.</summary>
        public float DiameterMetres(PlanetData data)
        {
            if (data == null) return earthDiameterMetres;
            if (data.IsStar) return sunDiameterMetres;
            return earthDiameterMetres * data.MeanRadiusKm / PlanetData.EarthMeanRadiusKm;
        }

        /// <summary>Khoảng cách tới Mặt Trời (mét), tính qua ScaleCalculator.</summary>
        public float DistanceMetres(PlanetData data)
        {
            return data == null ? 0f : ScaleCalculator.AuToMeters(data.DistanceFromSunAu, metresPerAU);
        }

        /// <summary>Tỉ lệ Mặt Trời đang bị thu nhỏ so với thực tế (vd. 0,18 = còn 18%).</summary>
        public float SunShrinkFactor(PlanetData sun)
        {
            if (sun == null || sun.MeanRadiusKm <= 0f) return 1f;
            var trueDiameter = earthDiameterMetres * sun.MeanRadiusKm / PlanetData.EarthMeanRadiusKm;
            return sunDiameterMetres / trueDiameter;
        }

        private void OnValidate()
        {
            // Giữ khe hở tối thiểu giữa bề mặt Mặt Trời và quỹ đạo Sao Thủy.
            var maxSun = 2f * 0.387f * metresPerAU * 0.85f;
            sunDiameterMetres = Mathf.Min(sunDiameterMetres, maxSun);
        }

#if UNITY_EDITOR
        public void Configure(float metresPerAUValue, float earthDiameter, float sunDiameter)
        {
            metresPerAU = metresPerAUValue;
            earthDiameterMetres = earthDiameter;
            sunDiameterMetres = sunDiameter;
            OnValidate();
        }
#endif
    }
}
