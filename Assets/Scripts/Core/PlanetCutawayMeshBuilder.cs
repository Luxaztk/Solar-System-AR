using System.Collections.Generic;
using UnityEngine;

namespace SolarSystemAR.Core
{
    /// <summary>
    /// Sinh mesh procedural cho chế độ Mặt cắt lớp hành tinh (Octant Cutaway):
    /// 1) Quả cầu đơn vị (bán kính 0,5) bị cắt góc phần tám (+X, +Y, +Z), giữ nguyên UV bản đồ cầu
    ///    để áp trực tiếp texture 2K hiện có của từng hành tinh.
    /// 2) 3 mặt cắt phẳng hình quạt 90° (XY, YZ, XZ) cho từng lớp đồng tâm + vòm lõi trong cùng 3D.
    /// Không dùng stencil shader nên chạy ổn định trên mọi thiết bị Android OpenGLES3.
    /// </summary>
    public static class PlanetCutawayMeshBuilder
    {
        private const float UnitSphereRadius = 0.5f;
        private static Mesh s_CutawaySphereMesh;

        public static Mesh GetOrCreateCutawaySphereMesh()
        {
            if (s_CutawaySphereMesh != null) return s_CutawaySphereMesh;

            const int lonSegments = 48; // Chia hết cho 4 để mép cắt 0° và 90° sắc nét
            const int latSegments = 24; // Chia hết cho 2 để xích đạo 90° sắc nét
            var vertices = new List<Vector3>((lonSegments + 1) * (latSegments + 1));
            var normals = new List<Vector3>((lonSegments + 1) * (latSegments + 1));
            var uvs = new List<Vector2>((lonSegments + 1) * (latSegments + 1));
            var triangles = new List<int>(lonSegments * latSegments * 6);

            for (var lat = 0; lat <= latSegments; lat++)
            {
                var v = (float)lat / latSegments; // 0 = Bắc (+Y), 1 = Nam (-Y)
                var phi = v * Mathf.PI;
                var sinPhi = Mathf.Sin(phi);
                var cosPhi = Mathf.Cos(phi);

                for (var lon = 0; lon <= lonSegments; lon++)
                {
                    var u = (float)lon / lonSegments;
                    var theta = u * Mathf.PI * 2f;
                    var dir = new Vector3(
                        sinPhi * Mathf.Cos(theta),
                        cosPhi,
                        sinPhi * Mathf.Sin(theta));

                    vertices.Add(dir * UnitSphereRadius);
                    normals.Add(dir);
                    uvs.Add(new Vector2(u, 1f - v));
                }
            }

            var stride = lonSegments + 1;
            var halfLat = latSegments / 2;
            var quarterLon = lonSegments / 4;

            for (var lat = 0; lat < latSegments; lat++)
            {
                for (var lon = 0; lon < lonSegments; lon++)
                {
                    // Cắt bỏ góc phần tám (+X, +Y, +Z): bán cầu Bắc (lat < halfLat) và kinh độ [0°, 90°] (lon < quarterLon)
                    if (lat < halfLat && lon < quarterLon) continue;

                    var a = lat * stride + lon;
                    var b = a + 1;
                    var c = a + stride;
                    var d = c + 1;

                    // Cuộn kim đồng hồ khi nhìn từ ngoài (hệ tọa độ tay trái Unity)
                    triangles.Add(a);
                    triangles.Add(b);
                    triangles.Add(c);

                    triangles.Add(b);
                    triangles.Add(d);
                    triangles.Add(c);
                }
            }

            s_CutawaySphereMesh = new Mesh { name = "Procedural Cutaway Sphere" };
            s_CutawaySphereMesh.SetVertices(vertices);
            s_CutawaySphereMesh.SetNormals(normals);
            s_CutawaySphereMesh.SetUVs(0, uvs);
            s_CutawaySphereMesh.SetTriangles(triangles, 0);
            s_CutawaySphereMesh.RecalculateBounds();
            return s_CutawaySphereMesh;
        }

        /// <summary>
        /// Tạo mesh 3 mặt cắt phẳng trên các mặt phẳng XY, YZ, XZ trong góc phần tám bị cắt
        /// cho một lớp có bán kính chuẩn hóa từ <paramref name="innerRatio"/> đến <paramref name="outerRatio"/>.
        /// </summary>
        public static Mesh BuildLayerCrossSectionMesh(float innerRatio, float outerRatio, bool includeInnerCoreDome)
        {
            const int arcSegments = 20;
            var r0 = Mathf.Clamp01(innerRatio) * UnitSphereRadius;
            var r1 = Mathf.Clamp01(outerRatio) * UnitSphereRadius;

            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var triangles = new List<int>();

            // Mặt cắt 1: mặt phẳng XY (z = 0, x >= 0, y >= 0), pháp tuyến +Z
            AddQuarterRing(vertices, normals, triangles, r0, r1, arcSegments,
                (r, a) => new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f), Vector3.forward);

            // Mặt cắt 2: mặt phẳng YZ (x = 0, y >= 0, z >= 0), pháp tuyến +X
            AddQuarterRing(vertices, normals, triangles, r0, r1, arcSegments,
                (r, a) => new Vector3(0f, Mathf.Cos(a) * r, Mathf.Sin(a) * r), Vector3.right);

            // Mặt cắt 3: mặt phẳng XZ (y = 0, x >= 0, z >= 0), pháp tuyến +Y
            AddQuarterRing(vertices, normals, triangles, r0, r1, arcSegments,
                (r, a) => new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r), Vector3.up);

            // Vòm cầu 3D cho lõi trong cùng để nổi khối rõ ở tâm góc cắt
            if (includeInnerCoreDome && r1 > 0.001f)
            {
                AddOctantDome(vertices, normals, triangles, r1, 12, 12);
            }

            var mesh = new Mesh { name = $"Layer_{innerRatio:0.00}_{outerRatio:0.00}" };
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void AddQuarterRing(
            List<Vector3> vertices,
            List<Vector3> normals,
            List<int> triangles,
            float innerRadius,
            float outerRadius,
            int segments,
            System.Func<float, float, Vector3> pointOnPlane,
            Vector3 normal)
        {
            var startIndex = vertices.Count;
            var step = Mathf.PI * 0.5f / segments;

            for (var i = 0; i <= segments; i++)
            {
                var angle = i * step;
                vertices.Add(pointOnPlane(innerRadius, angle));
                normals.Add(normal);
                vertices.Add(pointOnPlane(outerRadius, angle));
                normals.Add(normal);
            }

            for (var i = 0; i < segments; i++)
            {
                var i0 = startIndex + i * 2;
                var i1 = i0 + 1;
                var i2 = i0 + 2;
                var i3 = i0 + 3;

                triangles.Add(i0);
                triangles.Add(i1);
                triangles.Add(i3);

                triangles.Add(i0);
                triangles.Add(i3);
                triangles.Add(i2);
            }
        }

        private static void AddOctantDome(
            List<Vector3> vertices,
            List<Vector3> normals,
            List<int> triangles,
            float radius,
            int latSegments,
            int lonSegments)
        {
            var startIndex = vertices.Count;
            var stride = lonSegments + 1;

            for (var lat = 0; lat <= latSegments; lat++)
            {
                var phi = (float)lat / latSegments * (Mathf.PI * 0.5f);
                var sinPhi = Mathf.Sin(phi);
                var cosPhi = Mathf.Cos(phi);

                for (var lon = 0; lon <= lonSegments; lon++)
                {
                    var theta = (float)lon / lonSegments * (Mathf.PI * 0.5f);
                    var dir = new Vector3(
                        sinPhi * Mathf.Cos(theta),
                        cosPhi,
                        sinPhi * Mathf.Sin(theta));
                    vertices.Add(dir * radius);
                    normals.Add(dir);
                }
            }

            for (var lat = 0; lat < latSegments; lat++)
            {
                for (var lon = 0; lon < lonSegments; lon++)
                {
                    var a = startIndex + lat * stride + lon;
                    var b = a + 1;
                    var c = a + stride;
                    var d = c + 1;

                    triangles.Add(a);
                    triangles.Add(b);
                    triangles.Add(c);

                    triangles.Add(b);
                    triangles.Add(d);
                    triangles.Add(c);
                }
            }
        }
    }
}
