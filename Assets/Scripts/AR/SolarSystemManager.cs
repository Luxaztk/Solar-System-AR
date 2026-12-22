using System;
using System.Collections.Generic;
using SolarSystemAR.Core;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace SolarSystemAR.AR
{
    /// <summary>
    /// Khi Mặt Trời được đặt, sinh 8 hành tinh và vòng quỹ đạo đồng tâm.
    /// - Chế độ Ngoài trời (<see cref="SolarDistanceMode.Linear"/>): đặt thẳng hàng theo hướng nhìn,
    ///   tạo ARAnchor riêng cho hành tinh xa để giảm trôi khi đi bộ 30 m.
    /// - Chế độ Mặt bàn &amp; Trong phòng (<see cref="SolarSystemScale.EnableOrbitalMotion"/>):
    ///   hành tinh chuyển động quỹ đạo chậm ngược chiều kim đồng hồ quanh Mặt Trời và tự tạm dừng
    ///   khi mở bảng thông tin để dễ quan sát / bật mặt cắt / xoay tay.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SolarSystemManager : MonoBehaviour
    {
        private struct OrbitState
        {
            public PlanetRuntimeView View;
            public float RadiusMetres;
            public float AngleRadians;
            public float AngularSpeedDegPerSec;
        }

        [SerializeField] private ARPlacementManager placementManager;
        [SerializeField] private ARAnchorManager anchorManager;
        [SerializeField] private SolarSystemScale scale;
        [Tooltip("Prefab 8 hành tinh (mỗi prefab có PlanetRuntimeView + PlanetData).")]
        [SerializeField] private GameObject[] planetPrefabs = Array.Empty<GameObject>();
        [SerializeField] private Camera viewCamera;

        private readonly List<PlanetRuntimeView> spawned = new();
        private readonly List<ARAnchor> planetAnchors = new();
        private readonly List<OrbitState> orbitStates = new();
        private OrbitRingRenderer orbitRingRenderer;
        private AsteroidBeltRenderer asteroidBeltRenderer;
        private int placementGeneration;
        private bool showOrbits = true;

        /// <summary>Mặt Trời + các hành tinh đang hiển thị.</summary>
        public IReadOnlyList<PlanetRuntimeView> Bodies => spawned;

        /// <summary>Số anchor riêng đã tạo thành công cho các hành tinh xa.</summary>
        public int IndividualAnchorCount => planetAnchors.Count;

        /// <summary>Hướng ngang (đã chuẩn hóa) từ Mặt Trời ra các hành tinh.</summary>
        public Vector3 LayoutDirection { get; private set; } = Vector3.forward;

        public PlanetRuntimeView Sun { get; private set; }
        public SolarSystemScale Scale => scale;

        /// <summary>Tạm dừng chuyển động quỹ đạo khi người dùng đang mở PlanetInfoPanel.</summary>
        public bool IsOrbitPausedForInspection { get; set; }

        public bool ShowOrbits
        {
            get => showOrbits;
            set
            {
                showOrbits = value;
                if (orbitRingRenderer != null) orbitRingRenderer.SetVisible(value);
            }
        }

        public event Action<SolarSystemManager> SystemSpawned;
        public event Action SystemCleared;
        public event Action<SolarSystemScale> ScaleChanged;

        public void SetScale(SolarSystemScale newScale)
        {
            if (newScale == null || newScale == scale) return;
            scale = newScale;
            if (placementManager != null)
            {
                placementManager.ActiveScale = newScale;
                if (placementManager.HasPlacement) placementManager.ResetPlacement();
            }

            ScaleChanged?.Invoke(newScale);
        }

        private void Awake()
        {
            orbitRingRenderer = GetComponent<OrbitRingRenderer>();
            if (orbitRingRenderer == null)
            {
                orbitRingRenderer = gameObject.AddComponent<OrbitRingRenderer>();
            }

            asteroidBeltRenderer = GetComponent<AsteroidBeltRenderer>();
            if (asteroidBeltRenderer == null)
            {
                asteroidBeltRenderer = gameObject.AddComponent<AsteroidBeltRenderer>();
            }
        }

        private void OnEnable()
        {
            if (placementManager == null) placementManager = GetComponent<ARPlacementManager>();
            if (anchorManager == null) anchorManager = GetComponent<ARAnchorManager>();
            if (placementManager == null) return;
            if (scale != null) placementManager.ActiveScale = scale;
            placementManager.SunPlaced += HandleSunPlaced;
            placementManager.PlacementReset += Clear;
        }

        private void OnDisable()
        {
            if (placementManager == null) return;
            placementManager.SunPlaced -= HandleSunPlaced;
            placementManager.PlacementReset -= Clear;
        }

        private void OnDestroy()
        {
            Clear();
        }

        private void Update()
        {
            if (Sun == null || scale == null)
            {
                return;
            }

            if (asteroidBeltRenderer != null)
            {
                asteroidBeltRenderer.Tick(IsOrbitPausedForInspection);
            }

            if (!scale.EnableOrbitalMotion || orbitStates.Count == 0)
            {
                return;
            }

            if (PlanetRuntimeView.IsRotationPaused || IsOrbitPausedForInspection)
            {
                return;
            }

            var speedMultiplier = PlanetRuntimeView.RotationSpeedMultiplier;
            if (speedMultiplier <= 0f) return;

            var sunPosition = Sun.transform.position;
            var dt = Time.deltaTime;
            for (var i = 0; i < orbitStates.Count; i++)
            {
                var state = orbitStates[i];
                if (state.View == null) continue;

                // Tăng góc dương trong mặt phẳng XZ => quay ngược chiều kim đồng hồ nhìn từ cực Bắc (+Y).
                state.AngleRadians += state.AngularSpeedDegPerSec * speedMultiplier * Mathf.Deg2Rad * dt;
                if (state.AngleRadians > Mathf.PI * 2f)
                {
                    state.AngleRadians -= Mathf.PI * 2f;
                }

                var offset = new Vector3(Mathf.Cos(state.AngleRadians), 0f, Mathf.Sin(state.AngleRadians)) * state.RadiusMetres;
                state.View.transform.position = sunPosition + offset;
                orbitStates[i] = state;
            }
        }

        /// <summary>
        /// Tốc độ góc quỹ đạo trực quan (độ/giây): Trái Đất = 6°/s (1 vòng / 60 giây),
        /// các hành tinh khác nén theo lũy thừa 0,45 của chu kỳ năm thật, kẹp trong [0,6°, 14°]/s.
        /// </summary>
        public static float VisualOrbitDegreesPerSecond(PlanetData planet)
        {
            if (planet == null || planet.OrbitalPeriodDays <= 0f) return 0f;
            const float earthDegPerSec = 6f;
            const float earthOrbitDays = 365.26f;
            var ratio = earthOrbitDays / planet.OrbitalPeriodDays;
            return Mathf.Clamp(earthDegPerSec * Mathf.Pow(ratio, 0.45f), 0.6f, 14f);
        }

        private void HandleSunPlaced(ARAnchor anchor, GameObject sunObject)
        {
            Clear();
            var generation = placementGeneration;
            Sun = sunObject.GetComponent<PlanetRuntimeView>();
            if (Sun != null) spawned.Add(Sun);

            var origin = sunObject.transform.position;
            var cameraToUse = viewCamera != null ? viewCamera : Camera.main;
            LayoutDirection = ChooseDirection(cameraToUse, origin);
            var baseAngle = Mathf.Atan2(LayoutDirection.z, LayoutDirection.x);
            var useOrbitalSpread = scale != null && scale.EnableOrbitalMotion;

            var planetIndex = 0;
            foreach (var prefab in planetPrefabs)
            {
                if (prefab == null) continue;
                var instance = Instantiate(prefab, anchor.transform);
                var view = instance.GetComponent<PlanetRuntimeView>();
                if (view == null || view.Data == null)
                {
                    Debug.LogWarning($"[SolarSystem] Prefab {prefab.name} thiếu PlanetRuntimeView/PlanetData.", prefab);
                    Destroy(instance);
                    continue;
                }

                view.ApplyScale(scale);
                var radiusMetres = scale.DistanceMetres(view.Data);
                Vector3 worldPosition;

                if (useOrbitalSpread)
                {
                    // Phân bố góc ban đầu cách đều ~42° quanh Mặt Trời để nhìn trọn 8 hành tinh ngay lập tức.
                    var startAngle = baseAngle + planetIndex * (42f * Mathf.Deg2Rad);
                    var dir = new Vector3(Mathf.Cos(startAngle), 0f, Mathf.Sin(startAngle));
                    worldPosition = origin + dir * radiusMetres;
                    orbitStates.Add(new OrbitState
                    {
                        View = view,
                        RadiusMetres = radiusMetres,
                        AngleRadians = startAngle,
                        AngularSpeedDegPerSec = VisualOrbitDegreesPerSecond(view.Data) * scale.OrbitSpeedMultiplier,
                    });
                }
                else
                {
                    worldPosition = scale.CalculatePosition(origin, LayoutDirection, view.Data);
                }

                instance.transform.position = worldPosition;
                spawned.Add(view);
                planetIndex++;

                if (!useOrbitalSpread && anchorManager != null && radiusMetres >= scale.IndividualAnchorMinMetres)
                {
                    AttachIndividualAnchorAsync(instance.transform, worldPosition, view.Data.Id, generation);
                }
            }

            if (orbitRingRenderer != null)
            {
                orbitRingRenderer.SetVisible(showOrbits);
                orbitRingRenderer.BuildRings(anchor.transform, sunObject.transform.localPosition, spawned, scale);
            }

            if (asteroidBeltRenderer != null)
            {
                asteroidBeltRenderer.BuildBelt(anchor.transform, sunObject.transform.localPosition, scale);
            }

            Debug.Log($"[SolarSystem] Spawned {spawned.Count} bodies, scale '{scale.DisplayName}' " +
                      $"({scale.DistanceMode}, orbitMotion={useOrbitalSpread}) towards {LayoutDirection}.");
            SystemSpawned?.Invoke(this);
        }

        private async void AttachIndividualAnchorAsync(Transform planetTransform, Vector3 worldPosition,
            string planetId, int generation)
        {
            var result = await anchorManager.TryAddAnchorAsync(new Pose(worldPosition, Quaternion.identity));
            if (this == null || generation != placementGeneration || planetTransform == null)
            {
                if (result.value != null)
                {
                    RemoveAnchorSafe(result.value);
                }

                return;
            }

            if (result.status.IsError() || result.value == null)
            {
                Debug.LogWarning($"[SolarSystem] Không thể tạo anchor riêng cho {planetId} ({result.status}); " +
                                 "giữ gắn vào anchor Mặt Trời.");
                return;
            }

            planetAnchors.Add(result.value);
            planetTransform.SetParent(result.value.transform, worldPositionStays: true);
            Debug.Log($"[SolarSystem] Đã gắn anchor riêng {result.value.trackableId} cho {planetId}.");
        }

        private static Vector3 ChooseDirection(Camera cameraToUse, Vector3 origin)
        {
            if (cameraToUse == null) return Vector3.forward;
            var forward = cameraToUse.transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.01f)
            {
                forward = origin - cameraToUse.transform.position;
                forward.y = 0f;
            }

            return forward.sqrMagnitude < 1e-6f ? Vector3.forward : forward.normalized;
        }

        private void Clear()
        {
            placementGeneration++;
            orbitStates.Clear();

            if (orbitRingRenderer != null)
            {
                orbitRingRenderer.Clear();
            }

            if (asteroidBeltRenderer != null)
            {
                asteroidBeltRenderer.Clear();
            }

            foreach (var view in spawned)
            {
                if (view != null && view != Sun) Destroy(view.gameObject);
            }

            spawned.Clear();
            Sun = null;

            foreach (var planetAnchor in planetAnchors)
            {
                RemoveAnchorSafe(planetAnchor);
            }

            planetAnchors.Clear();
            SystemCleared?.Invoke();
        }

        private void RemoveAnchorSafe(ARAnchor anchor)
        {
            if (anchor == null) return;
            if (anchorManager == null || !anchorManager.TryRemoveAnchor(anchor))
            {
                Destroy(anchor.gameObject);
            }
        }

#if UNITY_EDITOR
        public void Configure(ARPlacementManager placement, SolarSystemScale scaleSettings,
            GameObject[] prefabs, Camera cameraValue, ARAnchorManager anchorManagerValue = null)
        {
            placementManager = placement;
            anchorManager = anchorManagerValue != null ? anchorManagerValue : placement != null ? placement.GetComponent<ARAnchorManager>() : null;
            scale = scaleSettings;
            planetPrefabs = prefabs;
            viewCamera = cameraValue;
        }
#endif
    }
}
