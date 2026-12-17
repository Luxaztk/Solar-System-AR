using System;
using System.Collections.Generic;
using SolarSystemAR.Core;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace SolarSystemAR.AR
{
    /// <summary>
    /// Khi Mặt Trời được đặt, sinh 8 hành tinh thẳng hàng theo hướng người dùng
    /// đang nhìn. Vị trí tính bằng <see cref="SolarSystemScale.CalculatePosition"/>
    /// (bên trong gọi <see cref="ScaleCalculator.CalculatePosition"/>) với AU lấy từ
    /// <see cref="PlanetData"/> (nguồn số liệu duy nhất). Thang đang dùng đổi được lúc chạy
    /// bằng <see cref="SetScale"/> (chế độ "Trong phòng" / "Đi bộ ngoài trời").
    /// Hành tinh cách Mặt Trời từ <see cref="SolarSystemScale.IndividualAnchorMinMetres"/>
    /// trở lên được tạo anchor riêng bằng <see cref="ARAnchorManager.TryAddAnchorAsync"/>
    /// để giảm trôi khi đi bộ xa; ở chế độ trong phòng mọi hành tinh gắn vào anchor Mặt Trời
    /// (cần cho quỹ đạo quay sau này).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SolarSystemManager : MonoBehaviour
    {
        [SerializeField] private ARPlacementManager placementManager;
        [SerializeField] private ARAnchorManager anchorManager;
        [SerializeField] private SolarSystemScale scale;
        [Tooltip("Prefab 8 hành tinh (mỗi prefab có PlanetRuntimeView + PlanetData).")]
        [SerializeField] private GameObject[] planetPrefabs = Array.Empty<GameObject>();
        [SerializeField] private Camera viewCamera;

        private readonly List<PlanetRuntimeView> spawned = new();
        private readonly List<ARAnchor> planetAnchors = new();
        private int placementGeneration;

        /// <summary>Mặt Trời + các hành tinh đang hiển thị.</summary>
        public IReadOnlyList<PlanetRuntimeView> Bodies => spawned;

        /// <summary>Số anchor riêng đã tạo thành công cho các hành tinh xa.</summary>
        public int IndividualAnchorCount => planetAnchors.Count;

        /// <summary>Hướng ngang (đã chuẩn hóa) từ Mặt Trời ra các hành tinh.</summary>
        public Vector3 LayoutDirection { get; private set; } = Vector3.forward;

        public PlanetRuntimeView Sun { get; private set; }
        public SolarSystemScale Scale => scale;

        public event Action<SolarSystemManager> SystemSpawned;
        public event Action SystemCleared;

        /// <summary>Phát khi đổi thang tỉ lệ (chế độ).</summary>
        public event Action<SolarSystemScale> ScaleChanged;

        /// <summary>
        /// Đổi thang tỉ lệ. Nếu hệ đang hiển thị thì đặt lại để người dùng đặt Mặt Trời mới
        /// theo thang mới (tránh hành tinh nhảy chỗ ngay trước mặt).
        /// </summary>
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

        private void HandleSunPlaced(ARAnchor anchor, GameObject sunObject)
        {
            Clear();
            var generation = placementGeneration;
            Sun = sunObject.GetComponent<PlanetRuntimeView>();
            if (Sun != null) spawned.Add(Sun);

            var origin = sunObject.transform.position;
            var cameraToUse = viewCamera != null ? viewCamera : Camera.main;
            LayoutDirection = ChooseDirection(cameraToUse, origin);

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
                var worldPosition = scale.CalculatePosition(origin, LayoutDirection, view.Data);
                instance.transform.position = worldPosition;
                spawned.Add(view);

                if (anchorManager != null && scale.DistanceMetres(view.Data) >= scale.IndividualAnchorMinMetres)
                {
                    AttachIndividualAnchorAsync(instance.transform, worldPosition, view.Data.Id, generation);
                }
            }

            Debug.Log($"[SolarSystem] Spawned {spawned.Count} bodies, scale '{scale.DisplayName}' " +
                      $"({scale.DistanceMode}, {scale.MetresPerAU:0.##}) towards {LayoutDirection}.");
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

        /// <summary>
        /// Hướng = hướng nhìn ngang của camera; nếu camera nhìn thẳng xuống
        /// (hướng ngang ≈ 0) thì dùng hướng từ camera tới Mặt Trời.
        /// </summary>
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

            foreach (var view in spawned)
            {
                // Mặt Trời do ARPlacementManager quản lý; chỉ hủy hành tinh.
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
