using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SolarSystemAR.Core
{
    /// <summary>
    /// Quản lý chế độ Mặt cắt lớp cấu trúc bên trong của một thiên thể.
    /// Gắn làm con của <c>Body</c> để tự xoay cùng hành tinh và giữ nguyên góc nghiêng <c>Tilt</c>.
    /// </summary>
    public sealed class PlanetCutawayView : MonoBehaviour
    {
        private readonly List<Mesh> runtimeMeshes = new();
        private readonly List<Material> runtimeMaterials = new();

        private MeshRenderer bodyRenderer;
        private GameObject cutawayRoot;
        private bool isCutawayActive;

        public bool IsCutawayActive => isCutawayActive;

        public void SetCutaway(bool active, PlanetData data, Transform bodyTransform)
        {
            if (bodyTransform == null) return;
            if (bodyRenderer == null)
            {
                bodyRenderer = bodyTransform.GetComponent<MeshRenderer>();
            }

            if (active && cutawayRoot == null)
            {
                BuildCutawayHierarchy(data, bodyTransform);
            }

            isCutawayActive = active;
            if (bodyRenderer != null)
            {
                bodyRenderer.enabled = !active;
            }

            if (cutawayRoot != null)
            {
                cutawayRoot.SetActive(active);
            }
        }

        private void BuildCutawayHierarchy(PlanetData data, Transform bodyTransform)
        {
            cutawayRoot = new GameObject("Cutaway View");
            cutawayRoot.transform.SetParent(bodyTransform, false);
            cutawayRoot.transform.localPosition = Vector3.zero;
            cutawayRoot.transform.localRotation = Quaternion.identity;
            cutawayRoot.transform.localScale = Vector3.one;

            // 1. Vỏ cầu ngoài bị cắt 1/8, dùng lại chính material texture 2K của hành tinh
            var shellObj = new GameObject("Cutaway Shell", typeof(MeshFilter), typeof(MeshRenderer));
            shellObj.transform.SetParent(cutawayRoot.transform, false);
            shellObj.GetComponent<MeshFilter>().sharedMesh = PlanetCutawayMeshBuilder.GetOrCreateCutawaySphereMesh();
            var shellRenderer = shellObj.GetComponent<MeshRenderer>();
            if (bodyRenderer != null)
            {
                shellRenderer.sharedMaterial = bodyRenderer.sharedMaterial;
            }
            shellRenderer.shadowCastingMode = ShadowCastingMode.Off;
            shellRenderer.receiveShadows = false;

            // 2. Các lớp cắt đồng tâm từ ngoài vào trong
            var layers = GetSortedLayers(data);
            for (var i = 0; i < layers.Count; i++)
            {
                var layer = layers[i];
                var outerRatio = Mathf.Clamp(layer.outerRadiusRatio, 0.05f, 0.995f);
                var isInnermost = i == layers.Count - 1;
                var innerRatio = isInnermost ? 0f : Mathf.Clamp(layers[i + 1].outerRadiusRatio, 0.02f, outerRatio - 0.01f);

                var mesh = PlanetCutawayMeshBuilder.BuildLayerCrossSectionMesh(innerRatio, outerRatio, isInnermost);
                runtimeMeshes.Add(mesh);

                var mat = CreateLayerMaterial(layer.color, layer.name);
                runtimeMaterials.Add(mat);

                var layerObj = new GameObject($"Layer_{i}_{layer.name}", typeof(MeshFilter), typeof(MeshRenderer));
                layerObj.transform.SetParent(cutawayRoot.transform, false);
                layerObj.GetComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = layerObj.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = mat;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }
        }

        private static List<PlanetLayerData> GetSortedLayers(PlanetData data)
        {
            var result = new List<PlanetLayerData>();
            if (data != null && data.InternalLayers != null && data.InternalLayers.Count > 0)
            {
                for (var i = 0; i < data.InternalLayers.Count; i++)
                {
                    result.Add(data.InternalLayers[i]);
                }

                result.Sort((a, b) => b.outerRadiusRatio.CompareTo(a.outerRadiusRatio));
                return result;
            }

            // Fallback nếu PlanetData chưa cấu hình lớp
            result.Add(new PlanetLayerData { name = "Vỏ", outerRadiusRatio = 0.99f, color = new Color(0.45f, 0.45f, 0.5f) });
            result.Add(new PlanetLayerData { name = "Manti", outerRadiusRatio = 0.92f, color = new Color(0.85f, 0.25f, 0.12f) });
            result.Add(new PlanetLayerData { name = "Lõi", outerRadiusRatio = 0.45f, color = new Color(0.99f, 0.78f, 0.2f) });
            return result;
        }

        private static Material CreateLayerMaterial(Color color, string layerName)
        {
            var shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) shader = Shader.Find("Unlit/Color");
            if (shader == null) shader = Shader.Find("Sprites/Default");

            var mat = new Material(shader)
            {
                name = $"Cutaway_{layerName}",
                color = color,
            };
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Cull")) mat.SetFloat("_Cull", 0f); // Double-sided để nhìn rõ từ mọi góc
            return mat;
        }

        private void OnDestroy()
        {
            foreach (var mesh in runtimeMeshes)
            {
                if (mesh != null) Destroy(mesh);
            }
            runtimeMeshes.Clear();

            foreach (var mat in runtimeMaterials)
            {
                if (mat != null) Destroy(mat);
            }
            runtimeMaterials.Clear();
        }
    }
}
