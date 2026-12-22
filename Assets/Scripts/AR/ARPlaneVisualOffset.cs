using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace SolarSystemAR.AR
{
    /// <summary>
    /// Nâng lưới hiển thị và đường viền của <see cref="ARPlane"/> lên phía trên bề mặt thật
    /// một khoảng nhỏ (<see cref="elevationMetres"/>, mặc định 1 cm = 0,01 m) dọc theo pháp tuyến
    /// mặt phẳng để tránh bị mặt sàn/gạch phẳng đè hoặc z-fighting, trong khi vẫn giữ
    /// <see cref="ARPlane"/> gốc và raycast ở đúng cao độ bề mặt thật.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ARPlane))]
    public sealed class ARPlaneVisualOffset : MonoBehaviour
    {
        private const string ElevatedChildName = "Elevated Plane Visual";

        [SerializeField, Min(0f)]
        [Tooltip("Độ nâng lưới hiển thị lên khỏi mặt phẳng gốc theo trục pháp tuyến +Y (mét).")]
        private float elevationMetres = 0.01f;

        private ARPlane m_Plane;
        private MeshFilter m_RootMeshFilter;
        private MeshRenderer m_RootMeshRenderer;
        private LineRenderer m_RootLineRenderer;

        private Transform m_ElevatedTransform;
        private MeshFilter m_ElevatedMeshFilter;
        private MeshRenderer m_ElevatedMeshRenderer;
        private LineRenderer m_ElevatedLineRenderer;

        private Vector3[] m_LineBuffer = new Vector3[32];
        private bool m_IsVisible = true;
        private bool m_LineDirty = true;

        public float ElevationMetres => elevationMetres;

        private void Awake()
        {
            m_Plane = GetComponent<ARPlane>();
            m_RootMeshFilter = GetComponent<MeshFilter>();
            m_RootMeshRenderer = GetComponent<MeshRenderer>();
            m_RootLineRenderer = GetComponent<LineRenderer>();
            EnsureElevatedVisual();
            HideRootRenderers();
        }

        private void OnEnable()
        {
            if (m_Plane != null)
            {
                m_Plane.boundaryChanged += HandleBoundaryChanged;
            }

            m_LineDirty = true;
            SyncVisuals();
        }

        private void OnDisable()
        {
            if (m_Plane != null)
            {
                m_Plane.boundaryChanged -= HandleBoundaryChanged;
            }
        }

        private void LateUpdate()
        {
            SyncVisuals();
        }

        public void SetVisible(bool visible)
        {
            m_IsVisible = visible;
            SyncVisuals();
        }

        private void HandleBoundaryChanged(ARPlaneBoundaryChangedEventArgs _)
        {
            m_LineDirty = true;
        }

        private void EnsureElevatedVisual()
        {
            if (m_ElevatedTransform != null)
            {
                return;
            }

            var existing = transform.Find(ElevatedChildName);
            GameObject visualObject;
            if (existing != null)
            {
                visualObject = existing.gameObject;
            }
            else
            {
                visualObject = new GameObject(ElevatedChildName);
                visualObject.transform.SetParent(transform, false);
            }

            m_ElevatedTransform = visualObject.transform;
            m_ElevatedTransform.localPosition = Vector3.up * elevationMetres;
            m_ElevatedTransform.localRotation = Quaternion.identity;
            m_ElevatedTransform.localScale = Vector3.one;

            if (m_RootMeshFilter != null && m_RootMeshRenderer != null)
            {
                m_ElevatedMeshFilter = GetOrAdd<MeshFilter>(visualObject);
                m_ElevatedMeshRenderer = GetOrAdd<MeshRenderer>(visualObject);
                m_ElevatedMeshRenderer.sharedMaterials = m_RootMeshRenderer.sharedMaterials;
                m_ElevatedMeshRenderer.shadowCastingMode = m_RootMeshRenderer.shadowCastingMode;
                m_ElevatedMeshRenderer.receiveShadows = m_RootMeshRenderer.receiveShadows;
                m_ElevatedMeshRenderer.lightProbeUsage = m_RootMeshRenderer.lightProbeUsage;
                m_ElevatedMeshRenderer.reflectionProbeUsage = m_RootMeshRenderer.reflectionProbeUsage;
            }

            if (m_RootLineRenderer != null)
            {
                m_ElevatedLineRenderer = GetOrAdd<LineRenderer>(visualObject);
                m_ElevatedLineRenderer.sharedMaterials = m_RootLineRenderer.sharedMaterials;
                m_ElevatedLineRenderer.loop = m_RootLineRenderer.loop;
                m_ElevatedLineRenderer.widthCurve = m_RootLineRenderer.widthCurve;
                m_ElevatedLineRenderer.widthMultiplier = m_RootLineRenderer.widthMultiplier;
                m_ElevatedLineRenderer.startColor = m_RootLineRenderer.startColor;
                m_ElevatedLineRenderer.endColor = m_RootLineRenderer.endColor;
                m_ElevatedLineRenderer.colorGradient = m_RootLineRenderer.colorGradient;
                m_ElevatedLineRenderer.numCornerVertices = m_RootLineRenderer.numCornerVertices;
                m_ElevatedLineRenderer.numCapVertices = m_RootLineRenderer.numCapVertices;
                m_ElevatedLineRenderer.shadowCastingMode = m_RootLineRenderer.shadowCastingMode;
                m_ElevatedLineRenderer.receiveShadows = m_RootLineRenderer.receiveShadows;
                m_ElevatedLineRenderer.useWorldSpace = false;
            }
        }

        private void SyncVisuals()
        {
            EnsureElevatedVisual();
            HideRootRenderers();

            if (m_ElevatedTransform != null)
            {
                m_ElevatedTransform.localPosition = Vector3.up * elevationMetres;
            }

            var shouldShow = m_IsVisible &&
                             m_Plane != null &&
                             m_Plane.trackingState != TrackingState.None &&
                             m_Plane.subsumedBy == null;

            if (m_ElevatedMeshFilter != null && m_RootMeshFilter != null)
            {
                m_ElevatedMeshFilter.sharedMesh = m_RootMeshFilter.sharedMesh;
            }

            if (m_ElevatedMeshRenderer != null)
            {
                m_ElevatedMeshRenderer.enabled = shouldShow && m_ElevatedMeshFilter != null &&
                                                 m_ElevatedMeshFilter.sharedMesh != null;
            }

            if (m_ElevatedLineRenderer != null && m_RootLineRenderer != null)
            {
                if (m_LineDirty)
                {
                    CopyLinePositions();
                    m_LineDirty = false;
                }

                m_ElevatedLineRenderer.enabled = shouldShow && m_ElevatedLineRenderer.positionCount > 0;
            }
        }

        private void CopyLinePositions()
        {
            var count = m_RootLineRenderer.positionCount;
            m_ElevatedLineRenderer.positionCount = count;
            if (count <= 0)
            {
                return;
            }

            if (m_LineBuffer.Length < count)
            {
                m_LineBuffer = new Vector3[count];
            }

            var copied = m_RootLineRenderer.GetPositions(m_LineBuffer);
            for (var i = 0; i < copied; i++)
            {
                m_ElevatedLineRenderer.SetPosition(i, m_LineBuffer[i]);
            }
        }

        private void HideRootRenderers()
        {
            if (m_RootMeshRenderer != null && m_RootMeshRenderer.enabled)
            {
                m_RootMeshRenderer.enabled = false;
            }

            if (m_RootLineRenderer != null && m_RootLineRenderer.enabled)
            {
                m_RootLineRenderer.enabled = false;
            }
        }

        private static T GetOrAdd<T>(GameObject target) where T : Component
        {
            var existing = target.GetComponent<T>();
            return existing != null ? existing : target.AddComponent<T>();
        }
    }
}
