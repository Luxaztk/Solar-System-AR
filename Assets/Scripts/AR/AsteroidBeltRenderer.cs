using System.Collections.Generic;
using SolarSystemAR.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace SolarSystemAR.AR
{
    /// <summary>
    /// Vành đai tiểu hành tinh chính (2,2 – 3,2 AU, nằm giữa Sao Hỏa và Sao Mộc).
    /// Gộp toàn bộ 300 viên đá đa diện thấp vào DUY NHẤT 1 <see cref="Mesh"/> (1 draw call)
    /// để giữ 60 FPS ổn định trên Android OpenGLES3.
    /// </summary>
    public sealed class AsteroidBeltRenderer : MonoBehaviour
    {
        private const float InnerAu = 2.2f;
        private const float OuterAu = 3.2f;
        private const int AsteroidCount = 300;
        private const float BaseOrbitDegPerSec = 2.6f;

        private GameObject beltObject;
        private Mesh combinedMesh;
        private Material beltMaterial;
        private float currentOrbitSpeed;
        private bool enableMotion;

        // 12 đỉnh của khối nhị thập diện (icosahedron) làm hình đá đa diện thấp (20 tam giác / viên).
        private static readonly Vector3[] IcoVerts = BuildIcosahedronVertices();
        private static readonly int[] IcoTris =
        {
            0, 11, 5,  0, 5, 1,   0, 1, 7,   0, 7, 10,  0, 10, 11,
            1, 5, 9,   5, 11, 4,  11, 10, 2, 10, 7, 6,  7, 1, 8,
            3, 9, 4,   3, 4, 2,   3, 2, 6,   3, 6, 8,   3, 8, 9,
            4, 9, 5,   2, 4, 11,  6, 2, 10,  8, 6, 7,   9, 8, 1,
        };

        public void BuildBelt(Transform anchorTransform, Vector3 sunLocalPosition, SolarSystemScale scale)
        {
            Clear();
            if (anchorTransform == null || scale == null) return;

            var innerRadius = scale.DistanceMetresForAu(InnerAu);
            var outerRadius = scale.DistanceMetresForAu(OuterAu);
            if (outerRadius <= innerRadius + 0.005f) return;

            var bandWidth = outerRadius - innerRadius;
            var verticalSpread = Mathf.Clamp(bandWidth * 0.14f, 0.006f, 0.10f);
            var minRockRadius = Mathf.Clamp(bandWidth * 0.014f, 0.0018f, 0.007f);
            var maxRockRadius = Mathf.Clamp(bandWidth * 0.042f, 0.0045f, 0.018f);

            combinedMesh = BuildCombinedMesh(innerRadius, outerRadius, verticalSpread, minRockRadius, maxRockRadius);
            beltMaterial = GetOrCreateMaterial();

            beltObject = new GameObject("Asteroid Belt");
            beltObject.transform.SetParent(anchorTransform, false);
            beltObject.transform.localPosition = sunLocalPosition;
            beltObject.transform.localRotation = Quaternion.identity;
            beltObject.transform.localScale = Vector3.one;

            var filter = beltObject.AddComponent<MeshFilter>();
            filter.sharedMesh = combinedMesh;

            var meshRenderer = beltObject.AddComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = beltMaterial;
            meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
            meshRenderer.receiveShadows = false;

            enableMotion = scale.EnableOrbitalMotion;
            currentOrbitSpeed = BaseOrbitDegPerSec * scale.OrbitSpeedMultiplier;
        }

        public void Tick(bool paused)
        {
            if (beltObject == null || !enableMotion || paused) return;
            if (PlanetRuntimeView.IsRotationPaused) return;
            var mult = PlanetRuntimeView.RotationSpeedMultiplier;
            if (mult <= 0f) return;

            // Góc âm quanh trục +Y => quay ngược chiều kim đồng hồ nhìn từ cực Bắc (khớp các hành tinh).
            beltObject.transform.Rotate(Vector3.up, -currentOrbitSpeed * mult * Time.deltaTime, Space.Self);
        }

        public void Clear()
        {
            if (beltObject != null)
            {
                Destroy(beltObject);
                beltObject = null;
            }

            if (combinedMesh != null)
            {
                Destroy(combinedMesh);
                combinedMesh = null;
            }
        }

        private void OnDestroy()
        {
            Clear();
            if (beltMaterial != null)
            {
                Destroy(beltMaterial);
                beltMaterial = null;
            }
        }

        private static Mesh BuildCombinedMesh(float innerRadius, float outerRadius, float verticalSpread,
            float minRockRadius, float maxRockRadius)
        {
            var rng = new System.Random(20261222);
            var vertCount = AsteroidCount * IcoVerts.Length;
            var triCount = AsteroidCount * IcoTris.Length;

            var vertices = new List<Vector3>(vertCount);
            var normals = new List<Vector3>(vertCount);
            var colors = new List<Color32>(vertCount);
            var triangles = new List<int>(triCount);

            var colorA = new Color(0.56f, 0.53f, 0.49f, 1f); // Đá xám ấm
            var colorB = new Color(0.42f, 0.37f, 0.33f, 1f); // Đá nâu tối
            var colorC = new Color(0.68f, 0.66f, 0.62f, 1f); // Silicat sáng

            for (var i = 0; i < AsteroidCount; i++)
            {
                var angle = (float)(rng.NextDouble() * Mathf.PI * 2.0);
                // Phân bố tập trung nhẹ về giữa vành đai
                var radialT = (float)((rng.NextDouble() + rng.NextDouble()) * 0.5);
                var radius = Mathf.Lerp(innerRadius, outerRadius, radialT);
                var y = (float)((rng.NextDouble() * 2.0 - 1.0) * verticalSpread);
                var center = new Vector3(Mathf.Cos(angle) * radius, y, Mathf.Sin(angle) * radius);

                var rockRadius = Mathf.Lerp(minRockRadius, maxRockRadius, (float)(rng.NextDouble() * rng.NextDouble()));
                var squash = new Vector3(
                    rockRadius * Mathf.Lerp(0.75f, 1.35f, (float)rng.NextDouble()),
                    rockRadius * Mathf.Lerp(0.65f, 1.15f, (float)rng.NextDouble()),
                    rockRadius * Mathf.Lerp(0.75f, 1.35f, (float)rng.NextDouble()));
                var rot = Quaternion.Euler(
                    (float)(rng.NextDouble() * 360.0),
                    (float)(rng.NextDouble() * 360.0),
                    (float)(rng.NextDouble() * 360.0));

                var tintT = (float)rng.NextDouble();
                var baseColor = tintT < 0.5f
                    ? Color.Lerp(colorA, colorB, tintT * 2f)
                    : Color.Lerp(colorA, colorC, (tintT - 0.5f) * 2f);
                Color32 c32 = baseColor;

                var baseIndex = vertices.Count;
                for (var v = 0; v < IcoVerts.Length; v++)
                {
                    var jitter = Mathf.Lerp(0.82f, 1.18f, (float)rng.NextDouble());
                    var local = Vector3.Scale(IcoVerts[v], squash) * jitter;
                    var worldPos = center + rot * local;
                    vertices.Add(worldPos);
                    normals.Add((rot * IcoVerts[v]).normalized);
                    colors.Add(c32);
                }

                for (var t = 0; t < IcoTris.Length; t++)
                {
                    triangles.Add(baseIndex + IcoTris[t]);
                }
            }

            var mesh = new Mesh { name = "Procedural Asteroid Belt" };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        private Material GetOrCreateMaterial()
        {
            if (beltMaterial != null) return beltMaterial;
            var shader = Shader.Find("Sprites/Default");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");
            beltMaterial = new Material(shader) { name = "Asteroid Belt Material" };
            return beltMaterial;
        }

        private static Vector3[] BuildIcosahedronVertices()
        {
            var t = (1f + Mathf.Sqrt(5f)) * 0.5f;
            var raw = new[]
            {
                new Vector3(-1, t, 0), new Vector3(1, t, 0), new Vector3(-1, -t, 0), new Vector3(1, -t, 0),
                new Vector3(0, -1, t), new Vector3(0, 1, t), new Vector3(0, -1, -t), new Vector3(0, 1, -t),
                new Vector3(t, 0, -1), new Vector3(t, 0, 1), new Vector3(-t, 0, -1), new Vector3(-t, 0, 1),
            };
            for (var i = 0; i < raw.Length; i++) raw[i] = raw[i].normalized;
            return raw;
        }
    }
}
