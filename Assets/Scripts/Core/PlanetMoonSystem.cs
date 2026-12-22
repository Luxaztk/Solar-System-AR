using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SolarSystemAR.Core
{
    /// <summary>
    /// Quản lý các vệ tinh tự nhiên tiêu biểu quay quanh từng hành tinh:
    /// - Trái Đất: Mặt Trăng (nghiêng 5,1°, khóa thủy triều, kèm vòng quỹ đạo mảnh).
    /// - Sao Hỏa: Phobos, Deimos.
    /// - Sao Mộc: 4 vệ tinh Galilean (Io, Europa, Ganymede, Callisto).
    /// - Sao Thổ: Titan (nằm bên ngoài vành đai chính).
    /// - Sao Hải Vương: Triton (quay ngược chiều).
    /// </summary>
    public sealed class PlanetMoonSystem : MonoBehaviour
    {
        private readonly struct MoonSpec
        {
            public readonly string Name;
            public readonly float DiameterRatioToPlanet;
            public readonly float OrbitRadiusInPlanetRadii;
            public readonly float OrbitDegreesPerSecond;
            public readonly float InclinationDegrees;
            public readonly bool Retrograde;
            public readonly Color Color;

            public MoonSpec(string name, float diameterRatio, float orbitRadii, float degPerSec,
                float inclination, bool retrograde, string hex)
            {
                Name = name;
                DiameterRatioToPlanet = diameterRatio;
                OrbitRadiusInPlanetRadii = orbitRadii;
                OrbitDegreesPerSecond = degPerSec;
                InclinationDegrees = inclination;
                Retrograde = retrograde;
                Color = ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.gray;
            }
        }

        private sealed class MoonRuntime
        {
            public Transform Pivot;
            public Transform Body;
            public LineRenderer OrbitLine;
            public float OrbitRadiusLocal;
            public float AngleRadians;
            public float AngularSpeedDegPerSec;
            public bool Retrograde;
        }

        private const int OrbitSegments = 48;
        private static Mesh s_SharedSphereMesh;
        private static Material s_SharedOrbitMaterial;
        private static readonly Dictionary<Color32, Material> s_MoonMaterials = new();

        private static readonly Dictionary<string, MoonSpec[]> MoonsByPlanetId = new()
        {
            ["earth"] = new[]
            {
                new MoonSpec("Mặt Trăng", 0.27f, 2.05f, 18f, 5.14f, false, "#D1D5DB"),
            },
            ["mars"] = new[]
            {
                new MoonSpec("Phobos", 0.13f, 1.55f, 34f, 1.1f, false, "#A89F91"),
                new MoonSpec("Deimos", 0.09f, 2.15f, 20f, 1.8f, false, "#B8AFA3"),
            },
            ["jupiter"] = new[]
            {
                new MoonSpec("Io", 0.11f, 1.50f, 32f, 0.05f, false, "#FACC15"),
                new MoonSpec("Europa", 0.10f, 1.85f, 24f, 0.47f, false, "#E2E8F0"),
                new MoonSpec("Ganymede", 0.14f, 2.25f, 17f, 0.20f, false, "#94A3B8"),
                new MoonSpec("Callisto", 0.13f, 2.70f, 12f, 0.28f, false, "#64748B"),
            },
            ["saturn"] = new[]
            {
                // Vành đai Sao Thổ vươn tới 2,35× bán kính Sao Thổ → đặt Titan ở 2,85× để nằm ngoài vành.
                new MoonSpec("Titan", 0.14f, 2.85f, 14f, 0.35f, false, "#F59E0B"),
            },
            ["neptune"] = new[]
            {
                new MoonSpec("Triton", 0.14f, 2.10f, 16f, 23f, true, "#CBD5E1"),
            },
        };

        private readonly List<MoonRuntime> moons = new();
        private GameObject moonsRoot;
        private float lastScale = -1f;

        public void Initialize(PlanetData planetData)
        {
            if (planetData == null || moonsRoot != null) return;
            if (!MoonsByPlanetId.TryGetValue(planetData.Id, out var specs) || specs.Length == 0) return;

            moonsRoot = new GameObject("Moons");
            moonsRoot.transform.SetParent(transform, false);
            moonsRoot.transform.localPosition = Vector3.zero;
            moonsRoot.transform.localRotation = Quaternion.identity;
            moonsRoot.transform.localScale = Vector3.one;

            var sphereMesh = GetOrCreateSphereMesh();
            var orbitMat = GetOrCreateOrbitMaterial();

            for (var i = 0; i < specs.Length; i++)
            {
                var spec = specs[i];
                var pivot = new GameObject($"MoonOrbit_{spec.Name}").transform;
                pivot.SetParent(moonsRoot.transform, false);
                pivot.localRotation = Quaternion.Euler(spec.InclinationDegrees, 0f, 0f);

                // Trong local space của Root, quả cầu hành tinh có đường kính 1 (bán kính 0,5).
                var orbitRadiusLocal = spec.OrbitRadiusInPlanetRadii * 0.5f;
                var startAngle = i * (110f * Mathf.Deg2Rad);

                var moonObj = new GameObject(spec.Name, typeof(MeshFilter), typeof(MeshRenderer));
                moonObj.transform.SetParent(pivot, false);
                moonObj.transform.localScale = Vector3.one * spec.DiameterRatioToPlanet;
                moonObj.GetComponent<MeshFilter>().sharedMesh = sphereMesh;
                var moonRenderer = moonObj.GetComponent<MeshRenderer>();
                moonRenderer.sharedMaterial = GetOrCreateMoonMaterial(spec.Color);
                moonRenderer.shadowCastingMode = ShadowCastingMode.Off;
                moonRenderer.receiveShadows = false;

                var orbitLine = BuildMoonOrbitLine(pivot, orbitMat, orbitRadiusLocal, spec.Color);

                var runtime = new MoonRuntime
                {
                    Pivot = pivot,
                    Body = moonObj.transform,
                    OrbitLine = orbitLine,
                    OrbitRadiusLocal = orbitRadiusLocal,
                    AngleRadians = startAngle,
                    AngularSpeedDegPerSec = spec.OrbitDegreesPerSecond,
                    Retrograde = spec.Retrograde,
                };
                UpdateMoonPose(runtime);
                moons.Add(runtime);
            }

            UpdateOrbitLineWidths();
            SetOrbitLinesVisible(PlanetRuntimeView.ShowAxisGuides);
        }

        private void Update()
        {
            if (moons.Count == 0 || PlanetRuntimeView.IsRotationPaused) return;
            var mult = PlanetRuntimeView.RotationSpeedMultiplier;
            if (mult <= 0f) return;

            var dt = Time.deltaTime;
            for (var i = 0; i < moons.Count; i++)
            {
                var m = moons[i];
                var direction = m.Retrograde ? -1f : 1f;
                m.AngleRadians += direction * m.AngularSpeedDegPerSec * mult * Mathf.Deg2Rad * dt;
                if (m.AngleRadians > Mathf.PI * 2f) m.AngleRadians -= Mathf.PI * 2f;
                else if (m.AngleRadians < 0f) m.AngleRadians += Mathf.PI * 2f;
                UpdateMoonPose(m);
            }
        }

        private void LateUpdate()
        {
            if (moons.Count == 0) return;
            var scale = transform.lossyScale.x;
            if (!Mathf.Approximately(scale, lastScale))
            {
                UpdateOrbitLineWidths();
            }
        }

        public void SetOrbitLinesVisible(bool visible)
        {
            for (var i = 0; i < moons.Count; i++)
            {
                if (moons[i].OrbitLine != null)
                {
                    moons[i].OrbitLine.enabled = visible;
                }
            }
        }

        private static void UpdateMoonPose(MoonRuntime m)
        {
            var localPos = new Vector3(
                Mathf.Cos(m.AngleRadians) * m.OrbitRadiusLocal,
                0f,
                Mathf.Sin(m.AngleRadians) * m.OrbitRadiusLocal);
            m.Body.localPosition = localPos;
            // Khóa thủy triều: luôn hướng mặt về phía tâm hành tinh.
            if (localPos.sqrMagnitude > 1e-6f)
            {
                m.Body.localRotation = Quaternion.LookRotation(-localPos.normalized, Vector3.up);
            }
        }

        private void UpdateOrbitLineWidths()
        {
            lastScale = transform.lossyScale.x;
            var width = Mathf.Clamp(Mathf.Max(lastScale, 0.01f) * 0.012f, 0.0008f, 0.004f);
            for (var i = 0; i < moons.Count; i++)
            {
                if (moons[i].OrbitLine != null)
                {
                    moons[i].OrbitLine.widthMultiplier = width;
                }
            }
        }

        private static LineRenderer BuildMoonOrbitLine(Transform parent, Material mat, float radiusLocal, Color tint)
        {
            var lineObj = new GameObject("Moon Orbit Line");
            lineObj.transform.SetParent(parent, false);
            var line = lineObj.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = OrbitSegments;
            line.startWidth = 1f;
            line.endWidth = 1f;
            var c = Color.Lerp(Color.white, tint, 0.4f);
            c.a = 0.35f;
            line.startColor = c;
            line.endColor = c;
            line.numCornerVertices = 2;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.sharedMaterial = mat;

            var step = Mathf.PI * 2f / OrbitSegments;
            for (var i = 0; i < OrbitSegments; i++)
            {
                var a = i * step;
                line.SetPosition(i, new Vector3(Mathf.Cos(a) * radiusLocal, 0f, Mathf.Sin(a) * radiusLocal));
            }

            return line;
        }

        private static Mesh GetOrCreateSphereMesh()
        {
            if (s_SharedSphereMesh != null) return s_SharedSphereMesh;
            var temp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            s_SharedSphereMesh = temp.GetComponent<MeshFilter>().sharedMesh;
            Destroy(temp);
            return s_SharedSphereMesh;
        }

        private static Material GetOrCreateOrbitMaterial()
        {
            if (s_SharedOrbitMaterial != null) return s_SharedOrbitMaterial;
            var shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");
            s_SharedOrbitMaterial = new Material(shader) { name = "Moon Orbit Material" };
            return s_SharedOrbitMaterial;
        }

        private static Material GetOrCreateMoonMaterial(Color color)
        {
            Color32 key = color;
            if (s_MoonMaterials.TryGetValue(key, out var existing) && existing != null)
            {
                return existing;
            }

            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");

            var mat = new Material(shader)
            {
                name = $"Moon_{ColorUtility.ToHtmlStringRGB(color)}",
                color = color,
            };
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.08f);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0f);
            s_MoonMaterials[key] = mat;
            return mat;
        }
    }
}
