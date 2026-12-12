using UnityEngine;

namespace SolarSystemAR.Core
{
    /// <summary>
    /// Nguồn số liệu DUY NHẤT của dự án cho mỗi thiên thể. AU là bán trục lớn
    /// (khoảng cách trung bình) theo NASA NSSDC, làm tròn 3 chữ số thập phân;
    /// ScaleCalculator, SolarSystemManager và ScaleTest đều đọc từ đây.
    /// </summary>
    [CreateAssetMenu(fileName = "PlanetData", menuName = "Solar System AR/Planet Data")]
    public sealed class PlanetData : ScriptableObject
    {
        public const float EarthMeanRadiusKm = 6371f;

        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField, TextArea(2, 5)] private string summary;
        [SerializeField, Min(0f)] private float distanceFromSunAu;
        [SerializeField, Min(0f)] private float meanRadiusKm;
        [SerializeField, Min(0f)] private float orbitalPeriodDays;
        [SerializeField, Min(0f)] private float rotationPeriodHours;
        [SerializeField, Range(0f, 180f)] private float axialTiltDegrees;
        [SerializeField, Min(0)] private int knownMoons;
        [SerializeField] private Color displayColor = Color.white;
        [SerializeField] private bool hasRings;
        [SerializeField] private string sourceUrl;

        public string Id => id;
        public string DisplayName => displayName;
        public string Summary => summary;
        public float DistanceFromSunAu => distanceFromSunAu;
        public float MeanRadiusKm => meanRadiusKm;
        public float OrbitalPeriodDays => orbitalPeriodDays;
        public float RotationPeriodHours => rotationPeriodHours;
        /// <summary>Độ nghiêng trục quay; trên 90° nghĩa là tự quay ngược chiều (Sao Kim, Sao Thiên Vương).</summary>
        public float AxialTiltDegrees => axialTiltDegrees;
        public int KnownMoons => knownMoons;
        public Color DisplayColor => displayColor;
        public bool HasRings => hasRings;
        public string SourceUrl => sourceUrl;
        public bool IsStar => distanceFromSunAu <= 0f;

#if UNITY_EDITOR
        public void Configure(
            string newId,
            string newDisplayName,
            string newSummary,
            float newDistanceFromSunAu,
            float newMeanRadiusKm,
            float newOrbitalPeriodDays,
            float newRotationPeriodHours,
            float newAxialTiltDegrees,
            int newKnownMoons,
            Color newDisplayColor,
            bool newHasRings,
            string newSourceUrl)
        {
            id = newId;
            displayName = newDisplayName;
            summary = newSummary;
            distanceFromSunAu = newDistanceFromSunAu;
            meanRadiusKm = newMeanRadiusKm;
            orbitalPeriodDays = newOrbitalPeriodDays;
            rotationPeriodHours = newRotationPeriodHours;
            axialTiltDegrees = newAxialTiltDegrees;
            knownMoons = newKnownMoons;
            displayColor = newDisplayColor;
            hasRings = newHasRings;
            sourceUrl = newSourceUrl;
        }
#endif
    }
}
