using UnityEngine;

namespace SolarSystemAR.Core
{
    /// <summary>
    /// Thang tỉ lệ dùng chung cho toàn bộ app.
    /// <list type="bullet">
    /// <item>Khoảng cách: đúng tỉ lệ, qua <see cref="ScaleCalculator"/> với <see cref="MetresPerAU"/>.</item>
    /// <item>Kích thước 8 hành tinh: dùng đường cong hiển thị để các hành tinh đá vẫn dễ nhìn,
    /// trong khi vẫn giữ thứ tự kích thước tương đối.</item>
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

        [Tooltip("Đường kính hiển thị của Trái Đất trong AR (mét).")]
        [SerializeField, Min(0.001f)] private float earthDiameterMetres = 0.08f;

        [Tooltip("Đường kính hiển thị tối thiểu của một hành tinh (mét), giúp Sao Thủy và Sao Hỏa dễ khám phá.")]
        [SerializeField, Min(0.01f)] private float minimumPlanetDiameterMetres = 0.05f;

        [Tooltip("Số mũ nén chênh lệch kích thước. 1 = đúng tỉ lệ; nhỏ hơn 1 làm hành tinh nhỏ dễ thấy hơn.")]
        [SerializeField, Range(0.25f, 1f)] private float planetSizeCurveExponent = 0.65f;

        [Tooltip("Đường kính Mặt Trời trong AR (mét). Phải nhỏ hơn 2 × quỹ đạo Sao Thủy (0,774 × m/AU).")]
        [SerializeField, Min(0.01f)] private float sunDiameterMetres = 0.6f;

        public float MetresPerAU => metresPerAU;
        public float EarthDiameterMetres => earthDiameterMetres;
        public float MinimumPlanetDiameterMetres => minimumPlanetDiameterMetres;
        public float PlanetSizeCurveExponent => planetSizeCurveExponent;
        public float SunDiameterMetres => sunDiameterMetres;

        /// <summary>Đường kính hiển thị (mét) của một thiên thể theo thang này.</summary>
        public float DiameterMetres(PlanetData data)
        {
            if (data == null) return earthDiameterMetres;
            if (data.IsStar) return sunDiameterMetres;

            var earthRadiusRatio = Mathf.Max(data.MeanRadiusKm / PlanetData.EarthMeanRadiusKm, 0.0001f);
            var explorationDiameter = earthDiameterMetres * Mathf.Pow(earthRadiusRatio, planetSizeCurveExponent);
            return Mathf.Max(minimumPlanetDiameterMetres, explorationDiameter);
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
            minimumPlanetDiameterMetres = Mathf.Max(0.01f, minimumPlanetDiameterMetres);
            planetSizeCurveExponent = Mathf.Clamp(planetSizeCurveExponent, 0.25f, 1f);

            // Giữ khe hở tối thiểu giữa bề mặt Mặt Trời và quỹ đạo Sao Thủy.
            var maxSun = 2f * 0.387f * metresPerAU * 0.85f;
            sunDiameterMetres = Mathf.Min(sunDiameterMetres, maxSun);
        }

#if UNITY_EDITOR
        public void Configure(float metresPerAUValue, float earthDiameter, float sunDiameter,
            float minimumPlanetDiameter = 0.05f, float sizeCurveExponent = 0.65f)
        {
            metresPerAU = metresPerAUValue;
            earthDiameterMetres = earthDiameter;
            sunDiameterMetres = sunDiameter;
            minimumPlanetDiameterMetres = minimumPlanetDiameter;
            planetSizeCurveExponent = sizeCurveExponent;
            OnValidate();
        }
#endif
    }
}
