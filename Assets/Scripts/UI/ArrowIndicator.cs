using System.Collections.Generic;
using SolarSystemAR.AR;
using SolarSystemAR.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SolarSystemAR.UI
{
    /// <summary>
    /// Mũi tên điều hướng trên HUD Canvas chỉ hướng và khoảng cách ARCore tới thiên thể mục tiêu.
    /// Mặc định tự chọn thiên thể chưa khám phá gần nhất theo thứ tự AU; người dùng có thể chạm
    /// vào thanh điều hướng để chuyển mục tiêu thủ công qua từng thiên thể.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ArrowIndicator : MonoBehaviour
    {
        [SerializeField] private SolarSystemManager solarSystem;
        [SerializeField] private DiscoveryProgressController discoveryProgress;
        [SerializeField] private PlanetInfoPanel infoPanel;
        [SerializeField] private Camera viewCamera;
        [SerializeField] private GameObject root;
        [SerializeField] private RectTransform arrowTransform;
        [SerializeField] private Text labelText;
        [SerializeField] private Button cycleTargetButton;
        [SerializeField, Min(0.2f)] private float arrivalDistanceMetres = 1.5f;
        [SerializeField, Min(1f)] private float rotationSmoothSpeed = 12f;

        private readonly List<PlanetRuntimeView> orderedBodies = new();
        private PlanetRuntimeView currentTarget;
        private float currentAngleZ;

        public PlanetRuntimeView CurrentTarget => currentTarget;

        private void Awake()
        {
            if (cycleTargetButton != null)
            {
                cycleTargetButton.onClick.AddListener(CycleTarget);
            }
        }

        private void OnEnable()
        {
            if (solarSystem != null)
            {
                solarSystem.SystemSpawned += HandleSystemSpawned;
                solarSystem.SystemCleared += HandleSystemCleared;
            }

            if (discoveryProgress != null)
            {
                discoveryProgress.BodyDiscovered += HandleBodyDiscovered;
            }

            if (infoPanel != null)
            {
                infoPanel.GuideRequested += HandleGuideRequested;
            }

            RebuildOrderedBodies();
            SelectNextAutoTarget();
            RefreshVisibility();
        }

        private void OnDisable()
        {
            if (solarSystem != null)
            {
                solarSystem.SystemSpawned -= HandleSystemSpawned;
                solarSystem.SystemCleared -= HandleSystemCleared;
            }

            if (discoveryProgress != null)
            {
                discoveryProgress.BodyDiscovered -= HandleBodyDiscovered;
            }

            if (infoPanel != null)
            {
                infoPanel.GuideRequested -= HandleGuideRequested;
            }
        }

        /// <summary>Nút "Dẫn đường" trên Info Panel: chọn đúng thiên thể đang xem làm mục tiêu.</summary>
        private void HandleGuideRequested(PlanetData data)
        {
            if (orderedBodies.Count == 0) RebuildOrderedBodies();
            foreach (var body in orderedBodies)
            {
                if (body != null && body.Data == data)
                {
                    SetTarget(body);
                    RefreshVisibility();
                    return;
                }
            }
        }

        private void Update()
        {
            if (root == null) return;

            var shouldShow = ShouldShowIndicator();
            if (root.activeSelf != shouldShow)
            {
                root.SetActive(shouldShow);
            }

            if (!shouldShow || currentTarget == null)
            {
                return;
            }

            var cam = viewCamera != null ? viewCamera : Camera.main;
            if (cam == null) return;

            var camTransform = cam.transform;
            var targetPosition = currentTarget.transform.position;
            var distance = Vector3.Distance(camTransform.position, targetPosition);

            // Tính góc ngang so với hướng nhìn của camera (0° = phía trước, dương = bên phải).
            var localOffset = camTransform.InverseTransformPoint(targetPosition);
            var horizontal = new Vector2(localOffset.x, localOffset.z);
            var targetAngleZ = horizontal.sqrMagnitude > 1e-4f
                ? -Mathf.Atan2(horizontal.x, horizontal.y) * Mathf.Rad2Deg
                : 0f;

            currentAngleZ = Mathf.LerpAngle(
                currentAngleZ,
                targetAngleZ,
                1f - Mathf.Exp(-rotationSmoothSpeed * Time.deltaTime));

            if (arrowTransform != null)
            {
                arrowTransform.localEulerAngles = new Vector3(0f, 0f, currentAngleZ);
            }

            if (labelText != null && currentTarget.Data != null)
            {
                var name = currentTarget.Data.DisplayName;
                labelText.text = distance <= arrivalDistanceMetres
                    ? $"Đã tới gần {name} · Chạm để xem"
                    : $"Hướng tới {name} · {distance:0.0} m";
            }
        }

        /// <summary>Chuyển mục tiêu điều hướng sang thiên thể kế tiếp trong danh sách.</summary>
        public void CycleTarget()
        {
            if (orderedBodies.Count == 0)
            {
                RebuildOrderedBodies();
            }

            if (orderedBodies.Count == 0) return;

            var currentIndex = currentTarget != null ? orderedBodies.IndexOf(currentTarget) : -1;
            var nextIndex = (currentIndex + 1) % orderedBodies.Count;
            currentTarget = orderedBodies[nextIndex];
        }

        /// <summary>Chọn trực tiếp một thiên thể làm mục tiêu điều hướng.</summary>
        public void SetTarget(PlanetRuntimeView target)
        {
            if (target == null) return;
            currentTarget = target;
        }

        private void HandleSystemSpawned(SolarSystemManager _)
        {
            RebuildOrderedBodies();
            SelectNextAutoTarget();
            RefreshVisibility();
        }

        private void HandleSystemCleared()
        {
            orderedBodies.Clear();
            currentTarget = null;
            RefreshVisibility();
        }

        private void HandleBodyDiscovered(PlanetData data)
        {
            // Tới được mục tiêu (tự chọn hoặc người dùng chọn) thì quay về chế độ tự động:
            // chỉ tới thiên thể chưa khám phá kế tiếp.
            if (currentTarget != null && currentTarget.Data == data)
            {
                SelectNextAutoTarget();
            }
        }

        private void RebuildOrderedBodies()
        {
            orderedBodies.Clear();
            if (solarSystem == null) return;

            foreach (var body in solarSystem.Bodies)
            {
                if (body != null && body.Data != null)
                {
                    orderedBodies.Add(body);
                }
            }

            orderedBodies.Sort((a, b) => a.Data.DistanceFromSunAu.CompareTo(b.Data.DistanceFromSunAu));
        }

        private void SelectNextAutoTarget()
        {
            if (orderedBodies.Count == 0)
            {
                currentTarget = null;
                return;
            }

            foreach (var body in orderedBodies)
            {
                if (discoveryProgress == null || !discoveryProgress.IsDiscovered(body.Data))
                {
                    currentTarget = body;
                    return;
                }
            }

            // Nếu đã khám phá đủ 9/9 thiên thể, giữ thiên thể đầu tiên để người dùng vẫn đổi mục tiêu được.
            currentTarget = orderedBodies[0];
        }

        private bool ShouldShowIndicator()
        {
            if (orderedBodies.Count == 0 || currentTarget == null)
            {
                return false;
            }

            if (infoPanel != null && infoPanel.gameObject.activeSelf)
            {
                return false;
            }

            return true;
        }

        private void RefreshVisibility()
        {
            if (root != null)
            {
                root.SetActive(ShouldShowIndicator());
            }
        }

#if UNITY_EDITOR
        public void Configure(SolarSystemManager system, DiscoveryProgressController discovery,
            PlanetInfoPanel panel, Camera cam, GameObject rootObject,
            RectTransform arrow, Text label, Button cycleButton)
        {
            solarSystem = system;
            discoveryProgress = discovery;
            infoPanel = panel;
            viewCamera = cam;
            root = rootObject;
            arrowTransform = arrow;
            labelText = label;
            cycleTargetButton = cycleButton;
        }
#endif
    }
}
