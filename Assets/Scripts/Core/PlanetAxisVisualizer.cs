using UnityEngine;
using UnityEngine.Rendering;

namespace SolarSystemAR.Core
{
    /// <summary>
    /// Hiển thị trực quan trục tự quay (cực Bắc – cực Nam) và cung mũi tên chỉ hướng tự quay
    /// gắn trực tiếp dưới node <c>Tilt</c> của từng thiên thể.
    /// Nhờ gắn dưới <c>Tilt</c>, độ nghiêng trục thật (Trái Đất 23,44°, Sao Thiên Vương 97,77°,
    /// Sao Kim 177,4° lộn ngược) và chiều tự quay thuận/nghịch đều hiển thị đúng thiên văn.
    /// </summary>
    public sealed class PlanetAxisVisualizer : MonoBehaviour
    {
        private const int ArcSegments = 24;
        private const float AxisHalfLength = 0.78f;
        private const float ArcRadius = 0.32f;
        private const float ArcHeightY = 0.60f;

        private static Material s_SharedMaterial;

        private GameObject guidesRoot;
        private LineRenderer axisLine;
        private LineRenderer spinArc;
        private LineRenderer arrowHead;
        private Transform northCap;
        private float lastScale = -1f;

        public void Initialize(Transform tiltTransform, Color accentColor)
        {
            if (tiltTransform == null || guidesRoot != null) return;

            guidesRoot = new GameObject("Axis Guides");
            guidesRoot.transform.SetParent(tiltTransform, false);
            guidesRoot.transform.localPosition = Vector3.zero;
            guidesRoot.transform.localRotation = Quaternion.identity;
            guidesRoot.transform.localScale = Vector3.one;

            var mat = GetOrCreateMaterial();
            var axisColor = new Color(0.133f, 0.765f, 0.941f, 0.92f); // Cyan nổi bật (#22C3F0)
            var arrowColor = Color.Lerp(new Color(0.992f, 0.722f, 0.075f, 0.95f), accentColor, 0.25f);

            // 1. Trục cực Bắc – Nam
            axisLine = CreateLine("Spin Axis", guidesRoot.transform, mat, axisColor, 2);
            axisLine.SetPosition(0, new Vector3(0f, -AxisHalfLength, 0f));
            axisLine.SetPosition(1, new Vector3(0f, AxisHalfLength, 0f));

            // 2. Chấm cực Bắc (+Y cục bộ)
            var capObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            capObj.name = "North Pole Marker";
            capObj.transform.SetParent(guidesRoot.transform, false);
            capObj.transform.localPosition = new Vector3(0f, AxisHalfLength, 0f);
            capObj.transform.localScale = Vector3.one * 0.075f;
            var capCollider = capObj.GetComponent<Collider>();
            if (capCollider != null) Destroy(capCollider);
            var capRenderer = capObj.GetComponent<MeshRenderer>();
            capRenderer.sharedMaterial = mat;
            capRenderer.shadowCastingMode = ShadowCastingMode.Off;
            capRenderer.receiveShadows = false;
            var capPropBlock = new MaterialPropertyBlock();
            capPropBlock.SetColor("_Color", axisColor);
            capRenderer.SetPropertyBlock(capPropBlock);
            northCap = capObj.transform;

            // 3. Cung tròn chỉ hướng tự quay (ngược chiều kim đồng hồ nhìn từ cực Bắc +Y = Tây → Đông)
            spinArc = CreateLine("Spin Direction Arc", guidesRoot.transform, mat, arrowColor, ArcSegments + 1);
            const float startDeg = 15f;
            const float endDeg = 225f;
            for (var i = 0; i <= ArcSegments; i++)
            {
                var rad = Mathf.Lerp(startDeg, endDeg, (float)i / ArcSegments) * Mathf.Deg2Rad;
                spinArc.SetPosition(i, new Vector3(Mathf.Cos(rad) * ArcRadius, ArcHeightY, Mathf.Sin(rad) * ArcRadius));
            }

            // 4. Đầu mũi tên ở cuối cung (225°), chỉ theo tiếp tuyến hướng tăng góc (-sin, 0, cos)
            var endRad = endDeg * Mathf.Deg2Rad;
            var tip = new Vector3(Mathf.Cos(endRad) * ArcRadius, ArcHeightY, Mathf.Sin(endRad) * ArcRadius);
            var tangent = new Vector3(-Mathf.Sin(endRad), 0f, Mathf.Cos(endRad)).normalized;
            var radialOut = new Vector3(Mathf.Cos(endRad), 0f, Mathf.Sin(endRad)).normalized;
            const float headLen = 0.095f;
            const float headHalfWidth = 0.055f;

            arrowHead = CreateLine("Spin Arrow Head", guidesRoot.transform, mat, arrowColor, 3);
            arrowHead.SetPosition(0, tip - tangent * headLen + radialOut * headHalfWidth);
            arrowHead.SetPosition(1, tip);
            arrowHead.SetPosition(2, tip - tangent * headLen - radialOut * headHalfWidth);

            UpdateLineWidths();
            SetVisible(PlanetRuntimeView.ShowAxisGuides);
        }

        private void LateUpdate()
        {
            if (guidesRoot == null || !guidesRoot.activeSelf) return;
            var scale = transform.lossyScale.x;
            if (!Mathf.Approximately(scale, lastScale))
            {
                UpdateLineWidths();
            }
        }

        public void SetVisible(bool visible)
        {
            if (guidesRoot != null && guidesRoot.activeSelf != visible)
            {
                guidesRoot.SetActive(visible);
            }
        }

        private void UpdateLineWidths()
        {
            lastScale = transform.lossyScale.x;
            var worldDiameter = Mathf.Max(lastScale, 0.01f);
            var axisWidth = Mathf.Clamp(worldDiameter * 0.025f, 0.0012f, 0.01f);
            var arcWidth = Mathf.Clamp(worldDiameter * 0.032f, 0.0015f, 0.012f);

            if (axisLine != null) axisLine.widthMultiplier = axisWidth;
            if (spinArc != null) spinArc.widthMultiplier = arcWidth;
            if (arrowHead != null) arrowHead.widthMultiplier = arcWidth;
        }

        private static LineRenderer CreateLine(string name, Transform parent, Material mat, Color color, int count)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            var line = obj.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = false;
            line.positionCount = count;
            line.startWidth = 1f;
            line.endWidth = 1f;
            line.startColor = color;
            line.endColor = color;
            line.numCornerVertices = 2;
            line.numCapVertices = 2;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.sharedMaterial = mat;
            return line;
        }

        private static Material GetOrCreateMaterial()
        {
            if (s_SharedMaterial != null) return s_SharedMaterial;
            var shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");
            s_SharedMaterial = new Material(shader) { name = "Planet Axis Guide Material" };
            return s_SharedMaterial;
        }
    }
}
