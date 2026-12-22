using UnityEngine;

namespace SolarSystemAR.Core
{
    /// <summary>Cách đổi khoảng cách AU sang mét.</summary>
    public enum SolarDistanceMode
    {
        /// <summary>Đúng tỉ lệ: mét = AU × <see cref="SolarSystemScale.MetresPerAU"/> (đi bộ ngoài trời).</summary>
        Linear = 0,

        /// <summary>
        /// Nén: mét = √AU × <see cref="SolarSystemScale.MetresPerAU"/> (mô hình mặt bàn).
        /// </summary>
        SqrtCompressed = 1,

        /// <summary>
        /// Căn bậc hai chuẩn hóa về đoạn [<see cref="SolarSystemScale.MinOrbitRadiusMetres"/>,
        /// <see cref="SolarSystemScale.MaxOrbitRadiusMetres"/>] từ Sao Thủy đến Sao Hải Vương
        /// (mô hình trong phòng 0,25 m – 3,00 m).
        /// </summary>
        NormalizedSqrt = 2,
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
        private const float NeptuneAu = 30.069f;

        [Tooltip("Tên hiển thị của chế độ trên menu.")]
        [SerializeField] private string displayName = "Đi bộ ngoài trời";

        [Tooltip("Linear: đúng tỉ lệ khoảng cách. SqrtCompressed: nén theo căn bậc hai để vừa trong phòng.")]
        [SerializeField] private SolarDistanceMode distanceMode = SolarDistanceMode.Linear;

        [Tooltip("Linear: số mét cho 1 AU. SqrtCompressed: số mét cho √1 AU (Trái Đất).")]
        [SerializeField, Min(0.01f)] private float metresPerAU = ScaleCalculator.DefaultMetresPerAU;

        [Tooltip("NormalizedSqrt: bán kính quỹ đạo Sao Thủy (mét).")]
        [SerializeField, Min(0.01f)] private float minOrbitRadiusMetres = 0.25f;

        [Tooltip("NormalizedSqrt: bán kính quỹ đạo Sao Hải Vương (mét).")]
        [SerializeField, Min(0.05f)] private float maxOrbitRadiusMetres = 3f;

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

        [Header("Độ cao & Quỹ đạo")]
        [Tooltip("Độ cao tâm hệ hành tinh phía trên mặt phẳng đã đặt (mét). Mặt bàn ~0,20 m; Trong phòng/Ngoài trời ~1,0 m.")]
        [SerializeField, Min(0f)] private float elevationAbovePlaneMetres = 1f;

        [Tooltip("Bật chuyển động quỹ đạo chậm quanh Mặt Trời (dùng cho Mặt bàn & Trong phòng).")]
        [SerializeField] private bool enableOrbitalMotion;

        [Tooltip("Hệ số nhân tốc độ quỹ đạo của chế độ này (nhỏ hơn = di chuyển chậm hơn để dễ chạm).")]
        [SerializeField, Min(0f)] private float orbitSpeedMultiplier = 1f;

        public string DisplayName => string.IsNullOrEmpty(displayName) ? name : displayName;
        public SolarDistanceMode DistanceMode => distanceMode;
        /// <summary>True khi khoảng cách đúng tỉ lệ (chế độ đi bộ).</summary>
        public bool IsTrueToScale => distanceMode == SolarDistanceMode.Linear;
        public float MetresPerAU => metresPerAU;
        public float MinOrbitRadiusMetres => minOrbitRadiusMetres;
        public float MaxOrbitRadiusMetres => Mathf.Max(minOrbitRadiusMetres, maxOrbitRadiusMetres);
        public float EarthDiameterMetres => earthDiameterMetres;
        public float MinimumPlanetDiameterMetres => minimumPlanetDiameterMetres;
        public float PlanetSizeCurveExponent => planetSizeCurveExponent;
        public float SunDiameterMetres => sunDiameterMetres;
        public float ArrivalRadiusMinMetres => arrivalRadiusMinMetres;
        public float ArrivalRadiusMaxMetres => Mathf.Max(arrivalRadiusMinMetres, arrivalRadiusMaxMetres);
        public float IndividualAnchorMinMetres => individualAnchorMinMetres;
        public float ElevationAbovePlaneMetres => elevationAbovePlaneMetres;
        public bool EnableOrbitalMotion => enableOrbitalMotion;
        public float OrbitSpeedMultiplier => orbitSpeedMultiplier;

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
            if (astronomicalUnits <= 0f) return 0f;

            if (distanceMode == SolarDistanceMode.NormalizedSqrt)
            {
                var sqrtMin = Mathf.Sqrt(MercuryAu);
                var sqrtMax = Mathf.Sqrt(NeptuneAu);
                var t = Mathf.Clamp01((Mathf.Sqrt(astronomicalUnits) - sqrtMin) / (sqrtMax - sqrtMin));
                return minOrbitRadiusMetres + (MaxOrbitRadiusMetres - minOrbitRadiusMetres) * t;
            }

            return distanceMode == SolarDistanceMode.SqrtCompressed
                ? ScaleCalculator.CompressedAuToMeters(astronomicalUnits, metresPerAU)
                : ScaleCalculator.AuToMeters(astronomicalUnits, metresPerAU);
        }

        /// <summary>Vị trí thế giới của thiên thể: gốc (Mặt Trời) + hướng ngang × khoảng cách theo thang.</summary>
        public Vector3 CalculatePosition(Vector3 origin, Vector3 horizontalDirection, PlanetData data)
        {
            var distanceMetres = DistanceMetres(data);
            return ScaleCalculator.CalculatePosition(origin, horizontalDirection, distanceMetres, 1f);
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
            float anchorMinMetres, float elevationMetres = 1f, bool orbitalMotion = false, float orbitSpeed = 1f)
        {
            displayName = displayNameValue;
            distanceMode = mode;
            arrivalRadiusMinMetres = arrivalMin;
            arrivalRadiusMaxMetres = arrivalMax;
            individualAnchorMinMetres = anchorMinMetres;
            elevationAbovePlaneMetres = Mathf.Max(0f, elevationMetres);
            enableOrbitalMotion = orbitalMotion;
            orbitSpeedMultiplier = Mathf.Max(0f, orbitSpeed);
            OnValidate();
        }

        public void ConfigureNormalizedOrbitRange(float minRadius, float maxRadius)
        {
            minOrbitRadiusMetres = Mathf.Max(0.01f, minRadius);
            maxOrbitRadiusMetres = Mathf.Max(minOrbitRadiusMetres, maxRadius);
            OnValidate();
        }
#endif
    }
}
