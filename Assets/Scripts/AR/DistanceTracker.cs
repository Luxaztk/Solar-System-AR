using System;
using System.Collections.Generic;
using System.Globalization;
using SolarSystemAR.Core;
using SolarSystemAR.UI;
using UnityEngine;

namespace SolarSystemAR.AR
{
    /// <summary>
    /// Đo khoảng cách người dùng ↔ thiên thể bằng tư thế camera ARCore (không dùng GPS),
    /// theo định hướng trong docs/gps-direction.md:
    /// <list type="number">
    /// <item>Mỗi frame tính khoảng cách ngang (XZ) từ camera tới từng thiên thể trong
    /// <see cref="SolarSystemManager.Bodies"/>.</item>
    /// <item>Khi người dùng đi tới đủ gần một thiên thể chưa khám phá, tự chọn thiên thể đó
    /// (mở Info Panel + đánh dấu đã khám phá): "khám phá bằng cách đi tới".</item>
    /// <item>GPS là lưới an toàn: so quãng đường ARCore với quãng đường GPS kể từ lúc đặt
    /// Mặt Trời; lệch quá ngưỡng thì cảnh báo và gợi ý Đặt lại. Không bao giờ dịch chuyển
    /// hành tinh theo GPS.</item>
    /// </list>
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DistanceTracker : MonoBehaviour
    {
        [SerializeField] private SolarSystemManager solarSystem;
        [SerializeField] private PlanetPreviewSelector selector;
        [SerializeField] private DiscoveryProgressController discovery;
        [SerializeField] private LocationServiceController location;
        [SerializeField] private Camera viewCamera;

        [Header("Khám phá bằng cách đi tới")]
        [SerializeField] private bool discoverByWalking = true;
        [Tooltip("Bán kính 'đã tới' nhỏ nhất (mét, đo theo phương ngang).")]
        [SerializeField, Min(0.05f)] private float minArrivalRadiusMetres = 0.15f;
        [Tooltip("Bán kính 'đã tới' lớn nhất (mét). Hành tinh ngoài cách nhau xa nên dùng giá trị này.")]
        [SerializeField, Min(0.1f)] private float maxArrivalRadiusMetres = 0.6f;

        [Header("GPS làm lưới an toàn")]
        [SerializeField] private bool requestLocationOnPlacement = true;
        [Tooltip("Chỉ so sánh GPS với ARCore khi một trong hai đã đi được ít nhất chừng này mét.")]
        [SerializeField, Min(1f)] private float driftCheckMinTravelMetres = 15f;
        [Tooltip("Ngưỡng lệch tối thiểu (mét); thực tế dùng max(giá trị này, 2 × sai số GPS).")]
        [SerializeField, Min(1f)] private float driftFloorMetres = 8f;

        private readonly List<PlanetRuntimeView> bodies = new();
        private readonly List<float> arrivalRadii = new();
        private readonly List<Vector3> positionsBuffer = new();
        private readonly HashSet<string> reachedIds = new();

        private bool hasGpsStart;
        private double gpsStartLatitude;
        private double gpsStartLongitude;
        private Vector3 arAtGpsStart;
        private string gpsStatusLine = "GPS: chưa bắt đầu (đặt Mặt Trời để bắt đầu đo).";

        /// <summary>Khoảng cách ngang từ camera tới Mặt Trời (mét); -1 nếu chưa đặt.</summary>
        public float DistanceFromSunMetres { get; private set; } = -1f;

        /// <summary>Thiên thể gần camera nhất và khoảng cách ngang tới nó.</summary>
        public PlanetRuntimeView NearestBody { get; private set; }
        public float NearestDistanceMetres { get; private set; } = -1f;

        /// <summary>Quãng đường (dịch chuyển thẳng) theo ARCore và GPS kể từ bản ghi GPS đầu tiên.</summary>
        public float ArTravelMetres { get; private set; }
        public float GpsTravelMetres { get; private set; }

        public bool HasDriftWarning { get; private set; }
        public string DriftWarning { get; private set; } = string.Empty;

        /// <summary>Một dòng tóm tắt để hiển thị trong bảng GPS.</summary>
        public string GpsStatusLine => gpsStatusLine;

        /// <summary>Phát khi người dùng đi tới sát một thiên thể lần đầu (mỗi lần đặt Mặt Trời).</summary>
        public event Action<PlanetRuntimeView> BodyReached;

        /// <summary>Phát khi trạng thái cảnh báo lệch GPS/ARCore thay đổi.</summary>
        public event Action<bool, string> DriftStateChanged;

        private void OnEnable()
        {
            if (solarSystem == null) return;
            solarSystem.SystemSpawned += HandleSystemSpawned;
            solarSystem.SystemCleared += HandleSystemCleared;
            if (solarSystem.Bodies.Count > 0) HandleSystemSpawned(solarSystem);
        }

        private void OnDisable()
        {
            if (solarSystem == null) return;
            solarSystem.SystemSpawned -= HandleSystemSpawned;
            solarSystem.SystemCleared -= HandleSystemCleared;
        }

        private void HandleSystemSpawned(SolarSystemManager system)
        {
            bodies.Clear();
            reachedIds.Clear();
            foreach (var body in system.Bodies)
            {
                if (body != null && body.Data != null) bodies.Add(body);
            }

            RecomputeArrivalRadii();
            ResetGpsBaseline();

            if (requestLocationOnPlacement && location != null && !location.HasRequestedLocation)
            {
                location.RequestLocationAccess();
            }
        }

        private void HandleSystemCleared()
        {
            bodies.Clear();
            arrivalRadii.Clear();
            reachedIds.Clear();
            NearestBody = null;
            NearestDistanceMetres = -1f;
            DistanceFromSunMetres = -1f;
            ResetGpsBaseline();
        }

        private void ResetGpsBaseline()
        {
            hasGpsStart = false;
            ArTravelMetres = 0f;
            GpsTravelMetres = 0f;
            SetDrift(false, string.Empty);
            gpsStatusLine = bodies.Count > 0
                ? "GPS: đang chờ bản ghi vị trí đầu tiên sau khi đặt Mặt Trời."
                : "GPS: chưa bắt đầu (đặt Mặt Trời để bắt đầu đo).";
        }

        private void RecomputeArrivalRadii()
        {
            positionsBuffer.Clear();
            foreach (var body in bodies) positionsBuffer.Add(body.transform.position);

            // Thang đang dùng quyết định bán kính: trong phòng hành tinh cách nhau ~10 cm nên
            // vùng "đã tới" nhỏ hơn nhiều so với chế độ đi bộ ngoài trời.
            var scale = solarSystem != null ? solarSystem.Scale : null;
            var minRadius = scale != null ? scale.ArrivalRadiusMinMetres : minArrivalRadiusMetres;
            var maxRadius = scale != null ? scale.ArrivalRadiusMaxMetres : maxArrivalRadiusMetres;
            ComputeArrivalRadii(positionsBuffer, minRadius, maxRadius, arrivalRadii);
        }

        private void Update()
        {
            if (bodies.Count == 0) return;
            var cam = viewCamera != null ? viewCamera : Camera.main;
            if (cam == null) return;

            // Hành tinh xa có thể được gắn anchor riêng sau khi sinh (vị trí đổi nhẹ khi
            // ARCore tinh chỉnh), nên đọc lại vị trí mỗi frame.
            positionsBuffer.Clear();
            for (var i = bodies.Count - 1; i >= 0; i--)
            {
                if (bodies[i] == null)
                {
                    bodies.RemoveAt(i);
                    if (i < arrivalRadii.Count) arrivalRadii.RemoveAt(i);
                }
            }

            foreach (var body in bodies) positionsBuffer.Add(body.transform.position);
            if (arrivalRadii.Count != bodies.Count) RecomputeArrivalRadii();

            var cameraPosition = cam.transform.position;
            UpdateNearest(cameraPosition);
            UpdateArrival(cameraPosition);
            UpdateGpsCheck(cameraPosition);
        }

        private void UpdateNearest(Vector3 cameraPosition)
        {
            NearestBody = null;
            NearestDistanceMetres = -1f;
            DistanceFromSunMetres = -1f;
            for (var i = 0; i < bodies.Count; i++)
            {
                var distance = GeoMath.HorizontalDistance(cameraPosition, positionsBuffer[i]);
                if (bodies[i].Data.IsStar) DistanceFromSunMetres = distance;
                if (NearestDistanceMetres < 0f || distance < NearestDistanceMetres)
                {
                    NearestDistanceMetres = distance;
                    NearestBody = bodies[i];
                }
            }
        }

        private void UpdateArrival(Vector3 cameraPosition)
        {
            if (!discoverByWalking) return;
            var index = FindReachedBody(positionsBuffer, arrivalRadii, cameraPosition);
            if (index < 0) return;

            var body = bodies[index];
            // Mặt Trời là điểm xuất phát (người dùng đứng ngay cạnh khi đặt): chỉ khám phá bằng chạm.
            if (body.Data.IsStar || !reachedIds.Add(body.Data.Id)) return;
            if (discovery != null && discovery.IsDiscovered(body.Data)) return;

            if (selector != null)
            {
                selector.Select(body);
            }
            else if (discovery != null)
            {
                discovery.MarkDiscovered(body.Data);
            }

            BodyReached?.Invoke(body);
        }

        private void UpdateGpsCheck(Vector3 cameraPosition)
        {
            if (location == null || !location.HasLocationFix)
            {
                // Cảnh báo cũ không còn đáng tin khi GPS đã dừng/mất fix. Giữ baseline để
                // tiếp tục so sánh nếu GPS trở lại trong cùng lần đặt, nhưng xóa cảnh báo HUD.
                SetDrift(false, string.Empty);
                if (location != null && location.HasRequestedLocation)
                {
                    gpsStatusLine = hasGpsStart
                        ? $"GPS: tạm mất dữ liệu ({location.StatusMessage})"
                        : "GPS: đang chờ bản ghi vị trí đầu tiên sau khi đặt Mặt Trời.";
                }

                return;
            }

            var fix = location.LastLocation;
            if (!hasGpsStart)
            {
                hasGpsStart = true;
                gpsStartLatitude = fix.latitude;
                gpsStartLongitude = fix.longitude;
                arAtGpsStart = cameraPosition;
            }

            ArTravelMetres = GeoMath.HorizontalDistance(cameraPosition, arAtGpsStart);
            GpsTravelMetres = (float)GeoMath.HaversineMetres(
                gpsStartLatitude, gpsStartLongitude, fix.latitude, fix.longitude);

            var threshold = GeoMath.DriftThresholdMetres(fix.horizontalAccuracy, driftFloorMetres);
            var c = CultureInfo.InvariantCulture;
            gpsStatusLine =
                $"Đã đi theo ARCore: {ArTravelMetres.ToString("0.0", c)} m · theo GPS: {GpsTravelMetres.ToString("0.0", c)} m " +
                $"(±{fix.horizontalAccuracy.ToString("0.0", c)} m)";

            var travelled = Mathf.Max(ArTravelMetres, GpsTravelMetres) >= driftCheckMinTravelMetres;
            var drifted = travelled && IsDrifted(ArTravelMetres, GpsTravelMetres, threshold);
            SetDrift(drifted, drifted
                ? $"Vị trí AR có thể đã trôi (lệch GPS ~{Mathf.Abs(ArTravelMetres - GpsTravelMetres).ToString("0", c)} m). " +
                  "Nếu hành tinh lệch khỏi lối đi, bấm ĐẶT LẠI."
                : string.Empty);
        }

        private void SetDrift(bool drifted, string message)
        {
            if (HasDriftWarning == drifted && DriftWarning == message) return;
            HasDriftWarning = drifted;
            DriftWarning = message;
            DriftStateChanged?.Invoke(drifted, message);
        }

        // ───────────────────── Hàm thuần, có EditMode test ─────────────────────

        /// <summary>
        /// Bán kính "đã tới" cho từng thiên thể: một nửa khoảng cách tới thiên thể gần nhất
        /// (để hai vùng không chồng nhau), kẹp trong [min, max]. Ở 1 m/AU: Sao Thủy/Sao Kim ~0,15 m,
        /// Sao Hỏa ~0,26 m, các hành tinh ngoài 0,6 m.
        /// </summary>
        public static void ComputeArrivalRadii(IReadOnlyList<Vector3> positions, float minRadius, float maxRadius,
            List<float> result)
        {
            result.Clear();
            for (var i = 0; i < positions.Count; i++)
            {
                var nearestGap = float.MaxValue;
                for (var j = 0; j < positions.Count; j++)
                {
                    if (i == j) continue;
                    nearestGap = Mathf.Min(nearestGap, GeoMath.HorizontalDistance(positions[i], positions[j]));
                }

                var radius = nearestGap == float.MaxValue ? maxRadius : nearestGap * 0.5f;
                result.Add(Mathf.Clamp(radius, minRadius, maxRadius));
            }
        }

        /// <summary>
        /// Chỉ số thiên thể mà camera đang đứng trong vùng "đã tới"; nếu nhiều vùng,
        /// chọn vùng có tỉ lệ khoảng cách / bán kính nhỏ nhất. -1 nếu không có.
        /// </summary>
        public static int FindReachedBody(IReadOnlyList<Vector3> positions, IReadOnlyList<float> radii,
            Vector3 cameraPosition)
        {
            var best = -1;
            var bestRatio = float.MaxValue;
            var count = Mathf.Min(positions.Count, radii.Count);
            for (var i = 0; i < count; i++)
            {
                if (radii[i] <= 0f) continue;
                var ratio = GeoMath.HorizontalDistance(cameraPosition, positions[i]) / radii[i];
                if (ratio <= 1f && ratio < bestRatio)
                {
                    bestRatio = ratio;
                    best = i;
                }
            }

            return best;
        }

        /// <summary>GPS và ARCore lệch nhau quá ngưỡng.</summary>
        public static bool IsDrifted(float arTravelMetres, float gpsTravelMetres, float thresholdMetres)
        {
            return Mathf.Abs(arTravelMetres - gpsTravelMetres) > thresholdMetres;
        }

#if UNITY_EDITOR
        public void Configure(SolarSystemManager system, PlanetPreviewSelector planetSelector,
            DiscoveryProgressController discoveryProgress, LocationServiceController locationController,
            Camera cameraValue)
        {
            solarSystem = system;
            selector = planetSelector;
            discovery = discoveryProgress;
            location = locationController;
            viewCamera = cameraValue;
        }
#endif
    }
}
