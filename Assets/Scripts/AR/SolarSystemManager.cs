using System;
using System.Collections.Generic;
using SolarSystemAR.Core;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace SolarSystemAR.AR
{
    /// <summary>
    /// Khi Mặt Trời được đặt, sinh 8 hành tinh thẳng hàng theo hướng người dùng
    /// đang nhìn. Vị trí tính bằng <see cref="ScaleCalculator.CalculatePosition"/>
    /// với AU lấy từ <see cref="PlanetData"/> (nguồn số liệu duy nhất) và
    /// m/AU lấy từ <see cref="SolarSystemScale"/>. Tất cả gắn vào anchor của
    /// Mặt Trời để cùng được ARCore theo dõi.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SolarSystemManager : MonoBehaviour
    {
        [SerializeField] private ARPlacementManager placementManager;
        [SerializeField] private SolarSystemScale scale;
        [Tooltip("Prefab 8 hành tinh (mỗi prefab có PlanetRuntimeView + PlanetData).")]
        [SerializeField] private GameObject[] planetPrefabs = Array.Empty<GameObject>();
        [SerializeField] private Camera viewCamera;

        private readonly List<PlanetRuntimeView> spawned = new();

        /// <summary>Mặt Trời + các hành tinh đang hiển thị.</summary>
        public IReadOnlyList<PlanetRuntimeView> Bodies => spawned;

        /// <summary>Hướng ngang (đã chuẩn hóa) từ Mặt Trời ra các hành tinh.</summary>
        public Vector3 LayoutDirection { get; private set; } = Vector3.forward;

        public PlanetRuntimeView Sun { get; private set; }
        public SolarSystemScale Scale => scale;

        public event Action<SolarSystemManager> SystemSpawned;

        private void OnEnable()
        {
            if (placementManager == null) placementManager = GetComponent<ARPlacementManager>();
            if (placementManager == null) return;
            placementManager.SunPlaced += HandleSunPlaced;
            placementManager.PlacementReset += Clear;
        }

        private void OnDisable()
        {
            if (placementManager == null) return;
            placementManager.SunPlaced -= HandleSunPlaced;
            placementManager.PlacementReset -= Clear;
        }

        private void HandleSunPlaced(ARAnchor anchor, GameObject sunObject)
        {
            Clear();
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
                instance.transform.position = ScaleCalculator.CalculatePosition(
                    origin, LayoutDirection, view.Data.DistanceFromSunAu, scale.MetresPerAU);
                spawned.Add(view);
            }

            Debug.Log($"[SolarSystem] Spawned {spawned.Count} bodies at {scale.MetresPerAU:0.##} m/AU " +
                      $"towards {LayoutDirection}.");
            SystemSpawned?.Invoke(this);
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
            foreach (var view in spawned)
            {
                // Mặt Trời do ARPlacementManager quản lý; chỉ hủy hành tinh.
                if (view != null && view != Sun) Destroy(view.gameObject);
            }

            spawned.Clear();
            Sun = null;
        }

#if UNITY_EDITOR
        public void Configure(ARPlacementManager placement, SolarSystemScale scaleSettings,
            GameObject[] prefabs, Camera cameraValue)
        {
            placementManager = placement;
            scale = scaleSettings;
            planetPrefabs = prefabs;
            viewCamera = cameraValue;
        }
#endif
    }
}
