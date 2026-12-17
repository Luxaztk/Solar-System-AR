using UnityEngine;

namespace SolarSystemAR.Core
{
    /// <summary>Cách đổi khoảng cách AU sang mét.</summary>
    public enum SolarDistanceMode
    {
        /// <summary>Đúng tỉ lệ: mét = AU × <see cref="SolarSystemScale.MetresPerAU"/> (đi bộ ngoài trời).</summary>
        Linear = 0,

        /// <summary>
        /// Nén: mét = √AU × <see cref="SolarSystemScale.MetresPerAU"/>. Giữ đúng thứ tự và các hành tinh
        /// trong không bị dồn cục, nhưng khoảng cách tương đối KHÔNG đúng tỉ lệ (mô hình trong phòng,
        /// dùng được cho quỹ đạo quay sau này).
        /// </summary>
        SqrtCompressed = 1,
    }

    /// <summary>
    /// Thang tỉ lệ dùng chung cho toàn bộ app. Có hai asset:
    /// <list type="bullet">
    /// <item><c>SolarSystemScale.asset</c> – "Đi bộ ngoài trời": 1 m/AU, Sao Hải Vương ~30 m.</item>
    /// <item><c>SolarSystemScale_Room.asset</c> – "Trong phòng": √AU × 0,5 m, Sao Hải Vương ~2,7 m.</item>
    /// </list>
    /// Kích thước hành tinh luôn dùng đường cong hiển thị (giữ thứ tự to–nhỏ, hành tinh đá vẫn dễ nhìn);
    /// Mặt Trời luôn thu nhỏ để không nuốt quỹ đạo Sao Thủy. Hai thang (khoảng cách và kích thước)
    /// không thể đồng thời đúng tỉ lệ: ở 1 m/AU, Trái Đất thật chỉ 0,09 mm.
    /// </summary>
    [CreateAssetMenu(fileName = "SolarSystemScale", menuName = "Solar System AR/Solar System Scale")]
    public sealed class SolarSystemScale : ScriptableObject
    {
        private const float MercuryAu = 0.387f;

        [Tooltip("Tên hiển thị của chế độ trên menu.")]
        [SerializeField] private string displayName = "Đi bộ ngoài trời";

        [Tooltip("Linear: đúng tỉ lệ khoảng cách. SqrtCompressed: nén theo căn bậc hai để vừa trong phòng.")]
        [SerializeField] private SolarDistanceMode distanceMode = SolarDistanceMode.Linear;

        [Tooltip("Linear: số mét cho 1 AU. SqrtCompressed: số mét cho √1 AU (Trái Đất).")]
        [SerializeField, Min(0.01f)] private float metresPerAU = ScaleCalculator.DefaultMetresPerAU;

        [Tooltip("Đường kính hiển thị của Trái Đất trong AR (mét).")]
        [SerializeField, Min(0.001f)] private float earthDiameterMetres = 0.08f;

        [Tooltip("Đường kính hiển thị tối thiểu của một hành tinh (mét), giúp Sao Thủy và Sao Hỏa dễ khám phá.")]
        [SerializeField, Min(0.01f)] private float minimumPlanetDiameterMetres = 0.05f;

        [Tooltip("Số mũ nén chênh lệch kích thước. 1 = đúng tỉ lệ; nhỏ hơn 1 làm hành tinh nhỏ dễ thấy hơn.")]
        [SerializeField, Range(0.25f, 1f)] private float planetSizeCurveExponent = 0.65f;

        [Tooltip("Đường kính Mặt Trời trong AR (mét). Luôn nhỏ hơn 2 × khoảng cách tới Sao Thủy.")]
        [SerializeField, Min(0.01f)] private float sunDiameterMetres = 0.6f;

        [Header("Đi tới thiên thể (DistanceTracker)")]
        [SerializeField, Min(0.02f)] private float arrivalRadiusMinMetres = 0.15f;
        [SerializeField, Min(0.05f)] private float arrivalRadiusMaxMetres = 0.6f;

        [Header("Anchor")]
        [Tooltip("Hành tinh cách Mặt Trời từ chừng này mét trở lên được tạo ARAnchor riêng để giảm trôi.")]
        [SerializeField, Min(0f)] private float individualAnchorMinMetres = 4f;

        public string DisplayName => string.IsNullOrEmpty(displayName) ? name : displayName;
        public SolarDistanceMode DistanceMode => distanceMode;
        /// <summary>True khi khoảng cách đúng tỉ lệ (chế độ đi bộ).</summary>
        public bool IsTrueToScale => distanceMode == SolarDistanceMode.Linear;
        public float MetresPerAU => metresPerAU;
        public float EarthDiameterMetres => earthDiameterMetres;
        public float MinimumPlanetDiameterMetres => minimumPlanetDiameterMetres;
        public float PlanetSizeCurveExponent => planetSizeCurveExponent;
        public float SunDiameterMetres => sunDiameterMetres;
        public float ArrivalRadiusMinMetres => arrivalRadiusMinMetres;
        public float ArrivalRadiusMaxMetres => Mathf.Max(arrivalRadiusMinMetres, arrivalRadiusMaxMetres);
        public float IndividualAnchorMinMetres => individualAnchorMinMetres;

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
            return data == null ? 0f : DistanceMetresForAu(data.DistanceFromSunAu);
        }

        /// <summary>Đổi AU sang mét theo chế độ của thang này.</summary>
        public float DistanceMetresForAu(float astronomicalUnits)
        {
            return distanceMode == SolarDistanceMode.SqrtCompressed
                ? ScaleCalculator.CompressedAuToMeters(astronomicalUnits, metresPerAU)
                : ScaleCalculator.AuToMeters(astronomicalUnits, metresPerAU);
        }

        /// <summary>Vị trí thế giới của thiên thể: gốc (Mặt Trời) + hướng ngang × khoảng cách theo thang.</summary>
        public Vector3 CalculatePosition(Vector3 origin, Vector3 horizontalDirection, PlanetData data)
        {
            var au = data == null ? 0f : data.DistanceFromSunAu;
            return distanceMode == SolarDistanceMode.SqrtCompressed
                ? ScaleCalculator.CalculatePosition(origin, horizontalDirection, Mathf.Sqrt(au), metresPerAU)
                : ScaleCalculator.CalculatePosition(origin, horizontalDirection, au, metresPerAU);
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
            arrivalRadiusMaxMetres = Mathf.Max(arrivalRadiusMinMetres, arrivalRadiusMaxMetres);

            // Giữ khe hở tối thiểu giữa bề mặt Mặt Trời và quỹ đạo Sao Thủy.
            var maxSun = 2f * DistanceMetresForAu(MercuryAu) * 0.85f;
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

        public void ConfigureMode(string displayNameValue, SolarDistanceMode mode, float arrivalMin, float arrivalMax,
            float anchorMinMetres)
        {
            displayName = displayNameValue;
            distanceMode = mode;
            arrivalRadiusMinMetres = arrivalMin;
            arrivalRadiusMaxMetres = arrivalMax;
            individualAnchorMinMetres = anchorMinMetres;
            OnValidate();
        }
#endif
    }
}
