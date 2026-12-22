using System.Collections.Generic;
using SolarSystemAR.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace SolarSystemAR.AR
{
    /// <summary>
    /// Vẽ 8 vòng quỹ đạo đồng tâm quanh Mặt Trời bằng <see cref="LineRenderer"/> (local space
    /// gắn vào anchor Mặt Trời để tự đi theo ARAnchor mà không cần cập nhật mỗi frame).
    /// </summary>
    public sealed class OrbitRingRenderer : MonoBehaviour
    {
        private const int DefaultSegments = 72;

        private readonly List<LineRenderer> rings = new();
        private GameObject container;
        private Material sharedMaterial;
        private bool isVisible = true;

        public bool IsVisible => isVisible;

        public void BuildRings(Transform anchorTransform, Vector3 sunLocalPosition,
            IReadOnlyList<PlanetRuntimeView> bodies, SolarSystemScale scale)
        {
            Clear();
            if (anchorTransform == null || bodies == null || scale == null) return;

            container = new GameObject("Orbit Rings");
            container.transform.SetParent(anchorTransform, false);
            container.transform.localPosition = sunLocalPosition;
            container.transform.localRotation = Quaternion.identity;
            container.transform.localScale = Vector3.one;

            var lineMaterial = GetOrCreateMaterial();
            var lineWidth = scale.MetresPerAU <= 0.15f
                ? 0.002f
                : scale.IsTrueToScale ? 0.008f : 0.004f;
            var alpha = scale.IsTrueToScale ? 0.25f : 0.38f;

            foreach (var body in bodies)
            {
                if (body == null || body.Data == null || body.Data.IsStar) continue;
                var radius = scale.DistanceMetres(body.Data);
                if (radius <= 0.001f) continue;

                var ringObject = new GameObject($"Orbit_{body.Data.Id}");
                ringObject.transform.SetParent(container.transform, false);

                var line = ringObject.AddComponent<LineRenderer>();
                line.useWorldSpace = false;
                line.loop = true;
                line.positionCount = DefaultSegments;
                line.startWidth = lineWidth;
                line.endWidth = lineWidth;
                line.numCornerVertices = 2;
                line.numCapVertices = 0;
                line.shadowCastingMode = ShadowCastingMode.Off;
                line.receiveShadows = false;
                line.sharedMaterial = lineMaterial;

                var tint = Color.Lerp(Color.white, body.Data.DisplayColor, 0.45f);
                tint.a = alpha;
                line.startColor = tint;
                line.endColor = tint;

                var step = Mathf.PI * 2f / DefaultSegments;
                for (var i = 0; i < DefaultSegments; i++)
                {
                    var angle = i * step;
                    line.SetPosition(i, new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius));
                }

                line.enabled = isVisible;
                rings.Add(line);
            }
        }

        public void SetVisible(bool visible)
        {
            isVisible = visible;
            foreach (var line in rings)
            {
                if (line != null) line.enabled = visible;
            }
        }

        public void Clear()
        {
            rings.Clear();
            if (container != null)
            {
                Destroy(container);
                container = null;
            }
        }

        private void OnDestroy()
        {
            Clear();
            if (sharedMaterial != null)
            {
                Destroy(sharedMaterial);
                sharedMaterial = null;
            }
        }

        private Material GetOrCreateMaterial()
        {
            if (sharedMaterial != null) return sharedMaterial;
            var shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");
            sharedMaterial = new Material(shader) { name = "Orbit Ring Material" };
            return sharedMaterial;
        }
    }
}
