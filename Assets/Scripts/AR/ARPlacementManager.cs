using System;
using System.Collections.Generic;
using SolarSystemAR.Core;
using SolarSystemAR.UI;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace SolarSystemAR.AR
{
    /// <summary>
    /// Places one Sun on a detected plane and keeps it attached to an AR anchor.
    /// UI (status text + reset) lives on the shared Canvas: see ARStatusView,
    /// which listens to <see cref="StatusChanged"/> and calls <see cref="ResetPlacement"/>.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ARRaycastManager))]
    [RequireComponent(typeof(ARAnchorManager))]
    public sealed class ARPlacementManager : MonoBehaviour
    {
        private static readonly List<ARRaycastHit> RaycastHits = new();
        private const TrackableType PrimaryPlacementTypes = TrackableType.PlaneWithinPolygon;
        private const TrackableType FallbackPlacementTypes =
            TrackableType.PlaneWithinBounds | TrackableType.PlaneEstimated | TrackableType.FeaturePoint;
        private const float HorizontalSurfaceMinUpDot = 0.9f;
        private const float FallbackProbeIntervalSeconds = 0.25f;
        private const float MotionHintDelaySeconds = 6f;
        private const float EnvironmentHintDelaySeconds = 15f;
        private const string InitialScanMessage =
            "Hướng camera xuống sàn hoặc mặt bàn, rồi quét chậm sang trái–phải.";
        private const string MotionScanMessage =
            "Chưa thấy mặt phẳng. Giữ máy cách bề mặt 0,5–1,5 m và quét chậm theo hình vòng cung.";
        private const string EnvironmentScanMessage =
            "Chưa đủ điểm ảnh. Hãy tăng ánh sáng và thử bề mặt có hoa văn; tránh nền trơn, bóng hoặc tối.";
        private const string EstimatedSurfaceReadyMessage =
            "Đã ước lượng được mặt bàn. Chạm vào giữa màn hình để đặt Mặt Trời.";

        [Header("Placement")]
        [SerializeField]
        private GameObject m_SunPrefab;

        [SerializeField, Min(0.05f)]
        private float m_PlaceholderDiameter = 0.15f;

        [SerializeField, Min(0f)]
        [Tooltip("Độ cao tâm hệ hành tinh phía trên mặt phẳng đã đặt (mét). Mặc định 1 m để đứng tương tác thoải mái.")]
        private float m_SystemElevationAbovePlaneMetres = 1f;

        [SerializeField, Min(0f)]
        [Tooltip("Thời gian chờ sau khi AR bắt đầu tracking trước khi cho phép raycast lên mặt phẳng ước lượng.")]
        private float m_EstimatedPlaneFallbackDelay = 1.5f;

        private ARRaycastManager m_RaycastManager;
        private ARAnchorManager m_AnchorManager;
        private ARPlaneManager m_PlaneManager;
        [SerializeField] private AROcclusionManager m_OcclusionManager;
        [SerializeField] private EnvironmentDepthMode m_DepthModeAfterPlacement = EnvironmentDepthMode.Fastest;
        private ARAnchor m_PlacementAnchor;
        private GameObject m_SunInstance;
        private Material m_RuntimeSunMaterial;
        private bool m_IsCreatingAnchor;
        private bool m_HasDetectedPlane;
        private int m_PlacementGeneration;
        private float m_ScanStartedAt;
        private float m_TrackingStartedAt = -1f;
        private float m_NextFallbackProbeAt;
        private bool m_WasSessionTracking;
        private string m_StatusMessage = InitialScanMessage;

        /// <summary>Raised after the Sun is placed: (anchor, sun instance).</summary>
        public event Action<ARAnchor, GameObject> SunPlaced;

        /// <summary>Raised after the Sun and its anchor are removed.</summary>
        public event Action PlacementReset;

        /// <summary>Raised whenever the user-facing status message changes.</summary>
        public event Action<string> StatusChanged;

        public bool HasPlacement => m_PlacementAnchor != null && m_SunInstance != null;

        public string StatusMessage
        {
            get => m_StatusMessage;
            private set
            {
                if (m_StatusMessage == value) return;
                m_StatusMessage = value;
                StatusChanged?.Invoke(value);
            }
        }

        public GameObject SunInstance => m_SunInstance;

        /// <summary>Thang tỉ lệ đang dùng; Mặt Trời mới đặt lấy đường kính theo thang này.</summary>
        public SolarSystemScale ActiveScale { get; set; }

        public GameObject SunPrefab
        {
            get => m_SunPrefab;
            set => m_SunPrefab = value;
        }

#if UNITY_EDITOR
        public AROcclusionManager OcclusionManager
        {
            set => m_OcclusionManager = value;
        }
#endif

        private void Awake()
        {
            m_RaycastManager = GetComponent<ARRaycastManager>();
            m_AnchorManager = GetComponent<ARAnchorManager>();
            m_PlaneManager = GetComponent<ARPlaneManager>();
            if (m_OcclusionManager == null)
            {
                m_OcclusionManager = FindAnyObjectByType<AROcclusionManager>();
            }
            if (m_PlaneManager != null)
            {
                // Ứng dụng chỉ đặt hệ Mặt Trời trên sàn/mặt bàn. Ép lại ở runtime để
                // scene cũ hoặc prefab bị lệch cấu hình không làm ARCore dò tường vô ích.
                m_PlaneManager.requestedDetectionMode = PlaneDetectionMode.Horizontal;
            }

            if (m_OcclusionManager != null)
            {
                // Environment Depth che vật ảo nằm sau vật thật. Plane debug nằm đúng trên
                // bề mặt thật nên sai số depth khiến lưới bị cắt/chìm. Tắt cả manager thay vì
                // chỉ đổi requested mode vì AR Foundation đồng bộ mode sau Awake và có thể bật
                // Fastest trở lại trước khi ARCore nhận cấu hình đầu tiên.
                SetEnvironmentOcclusionActive(false);
            }

            m_ScanStartedAt = Time.realtimeSinceStartup;
        }

        private void OnEnable()
        {
            EnhancedTouchSupport.Enable();
            if (m_PlaneManager != null)
            {
                m_PlaneManager.trackablesChanged.AddListener(HandlePlanesChanged);
                m_HasDetectedPlane = CountUsablePlanes() > 0;
            }
        }

        private void OnDisable()
        {
            if (m_PlaneManager != null)
            {
                m_PlaneManager.trackablesChanged.RemoveListener(HandlePlanesChanged);
            }

            EnhancedTouchSupport.Disable();
        }

        private void Update()
        {
            var isSessionTracking = ARSession.state == ARSessionState.SessionTracking;
            if (isSessionTracking && !m_WasSessionTracking)
            {
                var trackingReadyAt = Time.realtimeSinceStartup;
                var initializationDuration = trackingReadyAt - m_ScanStartedAt;
                m_TrackingStartedAt = trackingReadyAt;
                m_ScanStartedAt = m_TrackingStartedAt;
                Debug.Log($"[ARPlacement] AR tracking ready after " +
                          $"{initializationDuration:F2}s.");
            }
            else if (!isSessionTracking && m_WasSessionTracking && !HasPlacement)
            {
                m_TrackingStartedAt = -1f;
                m_ScanStartedAt = Time.realtimeSinceStartup;
            }

            m_WasSessionTracking = isSessionTracking;
            UpdateScanGuidance();

            if (HasPlacement || m_IsCreatingAnchor || Touch.activeTouches.Count == 0)
            {
                return;
            }

            var touch = Touch.activeTouches[0];
            if (touch.phase != UnityEngine.InputSystem.TouchPhase.Began)
            {
                return;
            }

            // Chạm vào nút/menu/panel Canvas không được "lọt" xuống đặt Mặt Trời.
            if (UiPointer.IsOverUi(touch.screenPosition))
            {
                return;
            }

#if !UNITY_EDITOR
            if (ARSession.state != ARSessionState.SessionTracking)
            {
                StatusMessage = "AR chưa sẵn sàng. Giữ máy ổn định, quét lại xung quanh.";
                return;
            }
#endif

            if (!TryGetPlacementHit(touch.screenPosition, out var hit))
            {
                StatusMessage = m_HasDetectedPlane
                    ? "Đã thấy mặt phẳng, nhưng điểm chạm nằm ngoài vùng đặt. Hãy chạm vào vùng lưới."
                    : "Chưa nhận diện được mặt phẳng. Hãy quét chậm trên bề mặt có chi tiết.";
                var trackingDuration = m_TrackingStartedAt < 0f
                    ? 0f
                    : Time.realtimeSinceStartup - m_TrackingStartedAt;
                Debug.Log($"[ARPlacement] Raycast miss at {touch.screenPosition}; " +
                          $"planes={CountTrackedPlanes()}, trackingFor={trackingDuration:F2}s.");
                return;
            }

            CreatePlacementAnchorAsync(hit.pose);
        }

        private bool TryGetPlacementHit(
            Vector2 screenPosition,
            out ARRaycastHit hit,
            bool logFallback = true)
        {
            if (m_RaycastManager.Raycast(screenPosition, RaycastHits, PrimaryPlacementTypes) &&
                TrySelectHorizontalHit(requireTrackedPlane: true, out hit))
            {
                return true;
            }

            var trackingDuration = m_TrackingStartedAt < 0f
                ? 0f
                : Time.realtimeSinceStartup - m_TrackingStartedAt;
            if (trackingDuration >= m_EstimatedPlaneFallbackDelay &&
                m_RaycastManager.Raycast(screenPosition, RaycastHits, FallbackPlacementTypes) &&
                TrySelectHorizontalHit(requireTrackedPlane: false, out hit))
            {
                if (logFallback)
                {
                    Debug.Log($"[ARPlacement] Used fallback raycast ({hit.hitType}) after " +
                              $"{trackingDuration:F2}s of tracking.");
                }

                return true;
            }

            hit = default;
            return false;
        }

        private bool TrySelectHorizontalHit(bool requireTrackedPlane, out ARRaycastHit hit)
        {
            foreach (var candidate in RaycastHits)
            {
                if (!IsHorizontalSurface(candidate.pose.rotation * Vector3.up))
                {
                    continue;
                }

                var plane = m_PlaneManager != null
                    ? m_PlaneManager.GetPlane(candidate.trackableId)
                    : null;
                if (requireTrackedPlane && !IsUsablePlane(plane))
                {
                    continue;
                }

                // PlaneWithinBounds vẫn tham chiếu một ARPlane: nếu có trackable thì
                // không nhận plane đã mất tracking hoặc mặt ngang hướng xuống.
                if (plane != null && !IsUsablePlane(plane))
                {
                    continue;
                }

                hit = candidate;
                return true;
            }

            hit = default;
            return false;
        }

        private void HandlePlanesChanged(ARTrackablesChangedEventArgs<ARPlane> eventArgs)
        {
            var planeCount = CountTrackedPlanes();
            var usablePlaneCount = CountUsablePlanes();
            if (eventArgs.added.Count > 0)
            {
                var elapsed = Time.realtimeSinceStartup - m_ScanStartedAt;
                foreach (var plane in eventArgs.added)
                {
                    Debug.Log($"[ARPlacement] Plane added after {elapsed:F2}s: " +
                              $"id={plane.trackableId}, alignment={plane.alignment}, " +
                              $"size={plane.size}, tracking={plane.trackingState}.");
                }
            }

            if (eventArgs.added.Count > 0 || eventArgs.removed.Count > 0)
            {
                Debug.Log($"[ARPlacement] Plane count={planeCount} " +
                          $"usableHorizontal={usablePlaneCount} " +
                          $"(added={eventArgs.added.Count}, updated={eventArgs.updated.Count}, " +
                          $"removed={eventArgs.removed.Count}).");
            }

            var hadDetectedPlane = m_HasDetectedPlane;
            m_HasDetectedPlane = usablePlaneCount > 0;
            if (HasPlacement || m_IsCreatingAnchor)
            {
                return;
            }

            if (m_HasDetectedPlane && !hadDetectedPlane)
            {
                var elapsed = Time.realtimeSinceStartup - m_ScanStartedAt;
                StatusMessage = "Đã nhận diện mặt phẳng. Chạm vào vùng lưới để đặt Mặt Trời.";
                Debug.Log($"[ARPlacement] First usable plane detected after {elapsed:F2}s.");
            }
            else if (!m_HasDetectedPlane && hadDetectedPlane)
            {
                m_ScanStartedAt = Time.realtimeSinceStartup;
                StatusMessage = "Mất mặt phẳng. Hãy quét chậm trên bề mặt có chi tiết.";
            }
        }

        private int CountTrackedPlanes()
        {
            if (m_PlaneManager == null)
            {
                return 0;
            }

            var count = 0;
            foreach (var _ in m_PlaneManager.trackables)
            {
                count++;
            }

            return count;
        }

        private int CountUsablePlanes()
        {
            if (m_PlaneManager == null)
            {
                return 0;
            }

            var count = 0;
            foreach (var plane in m_PlaneManager.trackables)
            {
                if (IsUsablePlane(plane))
                {
                    count++;
                }
            }

            return count;
        }

        private void UpdateScanGuidance()
        {
            if (HasPlacement || m_IsCreatingAnchor || m_HasDetectedPlane ||
                ARSession.state != ARSessionState.SessionTracking || m_TrackingStartedAt < 0f)
            {
                return;
            }

            var now = Time.realtimeSinceStartup;
            var trackingDuration = now - m_TrackingStartedAt;
            if (trackingDuration >= m_EstimatedPlaneFallbackDelay && now >= m_NextFallbackProbeAt)
            {
                m_NextFallbackProbeAt = now + FallbackProbeIntervalSeconds;
                var screenCentre = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
                if (TryGetPlacementHit(screenCentre, out _, logFallback: false))
                {
                    StatusMessage = GetScanGuidance(trackingDuration, estimatedSurfaceReady: true);
                    return;
                }
            }

            StatusMessage = GetScanGuidance(trackingDuration, estimatedSurfaceReady: false);
        }

        private static bool IsUsablePlane(ARPlane plane) =>
            plane != null &&
            plane.trackingState == TrackingState.Tracking &&
            plane.alignment == PlaneAlignment.HorizontalUp;

        /// <summary>Raycast fallback chỉ được đặt trên bề mặt gần song song mặt đất.</summary>
        public static bool IsHorizontalSurface(Vector3 surfaceUp) =>
            surfaceUp.sqrMagnitude > 1e-6f &&
            Vector3.Dot(surfaceUp.normalized, Vector3.up) >= HorizontalSurfaceMinUpDot;

        /// <summary>Hướng dẫn tăng dần theo thời gian khi ARCore chưa sinh plane hợp lệ.</summary>
        public static string GetScanGuidance(float trackingSeconds)
        {
            return GetScanGuidance(trackingSeconds, estimatedSurfaceReady: false);
        }

        /// <summary>Ưu tiên báo ngay khi raycast dự phòng đã tìm được mặt ngang để người dùng biết có thể chạm đặt.</summary>
        public static string GetScanGuidance(float trackingSeconds, bool estimatedSurfaceReady)
        {
            if (estimatedSurfaceReady)
            {
                return EstimatedSurfaceReadyMessage;
            }

            if (trackingSeconds >= EnvironmentHintDelaySeconds)
            {
                return EnvironmentScanMessage;
            }

            return trackingSeconds >= MotionHintDelaySeconds
                ? MotionScanMessage
                : InitialScanMessage;
        }

        private async void CreatePlacementAnchorAsync(Pose hitPose)
        {
            var generation = m_PlacementGeneration;
            m_IsCreatingAnchor = true;
            StatusMessage = "Đang tạo anchor...";

            var result = await m_AnchorManager.TryAddAnchorAsync(hitPose);
            if (this == null)
            {
                return;
            }

            m_IsCreatingAnchor = false;
            if (generation != m_PlacementGeneration)
            {
                if (result.value != null && !m_AnchorManager.TryRemoveAnchor(result.value))
                {
                    Destroy(result.value.gameObject);
                }

                return;
            }

            if (result.status.IsError() || result.value == null)
            {
                StatusMessage = $"Không thể tạo anchor ({result.status}). Hãy thử lại.";
                Debug.LogWarning($"[ARPlacement] Anchor creation failed: {result.status}");
                return;
            }

            m_PlacementAnchor = result.value;
            m_SunInstance = CreateSunInstance(m_PlacementAnchor.transform);
            SetPlaneVisualization(false);
            SetEnvironmentOcclusionActive(true);
            StatusMessage = "Đã đặt Mặt Trời. Đi dọc theo hướng các hành tinh và chạm để xem thông tin.";
            Debug.Log($"[ARPlacement] Sun placed at {hitPose.position} with anchor " +
                      $"{m_PlacementAnchor.trackableId}.");
            SunPlaced?.Invoke(m_PlacementAnchor, m_SunInstance);
        }

        private GameObject CreateSunInstance(Transform anchorTransform)
        {
            GameObject sun;
            if (m_SunPrefab != null)
            {
                sun = Instantiate(m_SunPrefab, anchorTransform);
            }
            else
            {
                sun = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                sun.name = "Sun Placeholder";
                sun.transform.SetParent(anchorTransform, false);
                sun.transform.localScale = Vector3.one * m_PlaceholderDiameter;

                // Keep an explicit runtime reference so IL2CPP does not strip
                // SphereCollider before GameObject.CreatePrimitive can add it.
                var collider = sun.GetComponent<SphereCollider>();
                if (collider != null)
                {
                    Destroy(collider);
                }

                ConfigurePlaceholderMaterial(sun.GetComponent<Renderer>());
            }

            // Đặt đáy quả cầu chạm đúng mặt phẳng, dựa trên kích thước THẬT của
            // vật thể (prefab Mặt Trời theo SolarSystemScale hoặc placeholder),
            // thay vì luôn dùng m_PlaceholderDiameter.
            sun.transform.localRotation = Quaternion.identity;
            var sunView = sun.GetComponent<PlanetRuntimeView>();
            if (sunView != null && ActiveScale != null)
            {
                sunView.ApplyScale(ActiveScale);
            }

            var radius = GetSphereRadius(sun);
            var anchorScale = Mathf.Max(anchorTransform.lossyScale.y, 1e-5f);
            var targetElevation = ActiveScale != null
                ? ActiveScale.ElevationAbovePlaneMetres
                : m_SystemElevationAbovePlaneMetres;
            var elevationAbovePlane = Mathf.Max(targetElevation, radius);
            sun.transform.localPosition = Vector3.up * (elevationAbovePlane / anchorScale);
            return sun;
        }

        /// <summary>
        /// Bán kính thế giới của vật thể: ưu tiên PlanetRuntimeView, nếu không có thì
        /// lấy từ bounds của các MeshFilter (bỏ qua nhãn TextMesh phía trên).
        /// </summary>
        private float GetSphereRadius(GameObject sun)
        {
            var view = sun.GetComponent<PlanetRuntimeView>();
            if (view != null)
            {
                return view.Radius;
            }

            var hasBounds = false;
            var bounds = new Bounds(sun.transform.position, Vector3.zero);
            foreach (var meshFilter in sun.GetComponentsInChildren<MeshFilter>())
            {
                var meshRenderer = meshFilter.GetComponent<Renderer>();
                if (meshRenderer == null) continue;
                if (!hasBounds)
                {
                    bounds = meshRenderer.bounds;
                    hasBounds = true;
                }
                else
                {
                    bounds.Encapsulate(meshRenderer.bounds);
                }
            }

            return hasBounds ? bounds.extents.y : m_PlaceholderDiameter * 0.5f;
        }

        private void ConfigurePlaceholderMaterial(Renderer sunRenderer)
        {
            if (sunRenderer == null)
            {
                return;
            }

            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            if (shader == null)
            {
                Debug.LogWarning("[ARPlacement] No compatible shader found for placeholder Sun.");
                return;
            }

            var sunColor = new Color(1f, 0.38f, 0.02f, 1f);
            m_RuntimeSunMaterial = new Material(shader)
            {
                name = "Runtime Sun Placeholder Material",
                color = sunColor,
            };

            if (m_RuntimeSunMaterial.HasProperty("_BaseColor"))
            {
                m_RuntimeSunMaterial.SetColor("_BaseColor", sunColor);
            }

            if (m_RuntimeSunMaterial.HasProperty("_EmissionColor"))
            {
                m_RuntimeSunMaterial.EnableKeyword("_EMISSION");
                m_RuntimeSunMaterial.SetColor("_EmissionColor", sunColor * 2.5f);
            }

            sunRenderer.sharedMaterial = m_RuntimeSunMaterial;
        }

        public void ResetPlacement()
        {
            m_PlacementGeneration++;
            m_IsCreatingAnchor = false;

            if (m_SunInstance != null)
            {
                Destroy(m_SunInstance);
                m_SunInstance = null;
            }

            if (m_PlacementAnchor != null)
            {
                if (!m_AnchorManager.TryRemoveAnchor(m_PlacementAnchor))
                {
                    Destroy(m_PlacementAnchor.gameObject);
                }

                m_PlacementAnchor = null;
            }

            if (m_RuntimeSunMaterial != null)
            {
                Destroy(m_RuntimeSunMaterial);
                m_RuntimeSunMaterial = null;
            }

            SetEnvironmentOcclusionActive(false);
            SetPlaneVisualization(true);
            m_HasDetectedPlane = CountUsablePlanes() > 0;
            if (!m_HasDetectedPlane)
            {
                m_ScanStartedAt = Time.realtimeSinceStartup;
            }

            StatusMessage = m_HasDetectedPlane
                ? "Đã đặt lại. Chạm vào vùng lưới để đặt Mặt Trời."
                : "Đã đặt lại. Hãy quét chậm để tìm mặt phẳng.";
            Debug.Log("[ARPlacement] Placement reset.");
            PlacementReset?.Invoke();
        }

        private void SetPlaneVisualization(bool visible)
        {
            if (m_PlaneManager == null)
            {
                return;
            }

            if (visible && !m_PlaneManager.enabled)
            {
                m_PlaneManager.enabled = true;
            }

            foreach (var plane in m_PlaneManager.trackables)
            {
                if (plane.TryGetComponent<ARPlaneVisualOffset>(out var visualOffset))
                {
                    visualOffset.SetVisible(visible);
                    continue;
                }

                foreach (var planeRenderer in plane.GetComponentsInChildren<Renderer>(true))
                {
                    planeRenderer.enabled = visible;
                }
            }

            if (!visible)
            {
                m_PlaneManager.enabled = false;
            }
        }

        private void SetEnvironmentOcclusionActive(bool active)
        {
            if (m_OcclusionManager == null || m_DepthModeAfterPlacement == EnvironmentDepthMode.Disabled)
            {
                return;
            }

            if (active)
            {
                m_OcclusionManager.enabled = true;
                m_OcclusionManager.requestedEnvironmentDepthMode = m_DepthModeAfterPlacement;
                Debug.Log($"[ARPlacement] Environment Depth enabled after placement ({m_DepthModeAfterPlacement}).");
                return;
            }

            m_OcclusionManager.requestedEnvironmentDepthMode = EnvironmentDepthMode.Disabled;
            m_OcclusionManager.enabled = false;
            Debug.Log("[ARPlacement] Environment Depth manager disabled while scanning so the plane grid stays visible.");
        }
    }
}
