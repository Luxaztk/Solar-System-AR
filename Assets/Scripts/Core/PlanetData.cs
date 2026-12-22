using System;
using System.Collections.Generic;
using UnityEngine;

namespace SolarSystemAR.Core
{
    /// <summary>Một lớp cấu trúc bên trong thiên thể (dùng cho chế độ Mặt cắt 3D).</summary>
    [Serializable]
    public struct PlanetLayerData
    {
        public string name;
        public string description;
        [Range(0.05f, 1f)] public float outerRadiusRatio;
        public Color color;
    }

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
        [Tooltip("Nhiệt độ trung bình (°C). Mặt Trời: nhiệt độ bề mặt quang quyển.")]
        [SerializeField] private float meanTemperatureC;
        [Tooltip("Gia tốc trọng trường bề mặt (m/s²); khí khổng lồ tính ở mức áp suất 1 bar.")]
        [SerializeField, Min(0f)] private float surfaceGravity;
        [SerializeField, TextArea(2, 4)] private string funFact;
        [SerializeField] private string sourceUrl;
        [Tooltip("Các lớp cấu trúc bên trong (sắp xếp từ ngoài vào trong, bán kính chuẩn hóa 0..1).")]
        [SerializeField] private PlanetLayerData[] internalLayers = Array.Empty<PlanetLayerData>();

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
        public float MeanTemperatureC => meanTemperatureC;
        public float SurfaceGravity => surfaceGravity;
        public string FunFact => funFact;
        public string SourceUrl => sourceUrl;
        public IReadOnlyList<PlanetLayerData> InternalLayers => internalLayers;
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

        public void ConfigureExtraFacts(float newMeanTemperatureC, float newSurfaceGravity, string newFunFact)
        {
            meanTemperatureC = newMeanTemperatureC;
            surfaceGravity = newSurfaceGravity;
            funFact = newFunFact;
        }

        public void ConfigureInternalLayers(PlanetLayerData[] layers)
        {
            internalLayers = layers ?? Array.Empty<PlanetLayerData>();
        }
#endif
    }
}
