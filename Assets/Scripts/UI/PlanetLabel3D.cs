using SolarSystemAR.Core;
using UnityEngine;

namespace SolarSystemAR.UI
{
    /// <summary>
    /// Nhãn tên luôn quay về camera, nằm ngay trên thiên thể và giữ chiều cao chữ
    /// theo tỉ lệ khoảng cách nhìn, nên đọc được cả với Sao Thủy 1 cm lẫn Sao Mộc 30 cm.
    /// </summary>
    public sealed class PlanetLabel3D : MonoBehaviour
    {
        // Chiều cao 1 dòng TextMesh (fontSize 48, characterSize 0,035) ở scale 1.
        private const float LineHeightAtUnitScale = 0.17f;

        [SerializeField] private PlanetData data;
        [SerializeField] private TextMesh label;
        [SerializeField] private Camera targetCamera;
        [Tooltip("Chiều cao chữ so với khoảng cách tới camera (0,022 ≈ 2,2 cm ở 1 m).")]
        [SerializeField, Range(0.005f, 0.08f)] private float heightPerMetre = 0.022f;
        [Tooltip("Ẩn nhãn khi xa hơn khoảng này (mét); 0 = luôn hiện.")]
        [SerializeField, Min(0f)] private float hideBeyondMetres;

        private PlanetRuntimeView view;
        private MeshRenderer labelRenderer;

        private void Awake()
        {
            view = GetComponentInParent<PlanetRuntimeView>();
            labelRenderer = GetComponent<MeshRenderer>();
            if (label != null && data != null)
            {
                label.text = data.DisplayName;
            }
        }

        private void LateUpdate()
        {
            if (targetCamera == null)
            {
                targetCamera = Camera.main;
                if (targetCamera == null) return;
            }

            var camTransform = targetCamera.transform;
            var centre = view != null ? view.transform.position : transform.parent.position;
            var radius = view != null ? view.Radius : 0f;
            var distance = Mathf.Max(0.05f, Vector3.Distance(camTransform.position, centre));

            if (labelRenderer != null)
            {
                labelRenderer.enabled = hideBeyondMetres <= 0f || distance <= hideBeyondMetres;
            }

            var textHeight = distance * heightPerMetre;
            transform.position = centre + camTransform.up * (radius + textHeight * 0.9f);
            transform.rotation = Quaternion.LookRotation(transform.position - camTransform.position, camTransform.up);

            var parentScale = transform.parent != null ? transform.parent.lossyScale.x : 1f;
            transform.localScale = Vector3.one * (textHeight / LineHeightAtUnitScale / Mathf.Max(parentScale, 1e-5f));
        }

#if UNITY_EDITOR
        public void Configure(PlanetData planetData, TextMesh textMesh, float heightFactor)
        {
            data = planetData;
            label = textMesh;
            heightPerMetre = heightFactor;
            if (label != null && data != null)
            {
                label.text = data.DisplayName;
            }
        }
#endif
    }
}
