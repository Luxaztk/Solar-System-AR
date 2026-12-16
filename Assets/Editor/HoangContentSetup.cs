using System.Collections.Generic;
using System.IO;
using SolarSystemAR.Core;
using SolarSystemAR.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;
using static SolarSystemAR.Editor.SolarUiKit;

namespace SolarSystemAR.Editor
{
    /// <summary>
    /// Sinh toàn bộ nội dung thiên thể: PlanetData (nguồn số liệu duy nhất), thang tỉ lệ,
    /// texture/material, 9 prefab theo thang hiển thị khám phá và scene demo UI.
    /// </summary>
    public static class HoangContentSetup
    {
        private const string DataFolder = "Assets/Data/Planets";
        private const string ScaleAssetPath = "Assets/Data/SolarSystemScale.asset";
        private const string TextureFolder = "Assets/Art/Textures/Planets";
        private const string MaterialFolder = "Assets/Art/Materials/Planets";
        private const string MeshFolder = "Assets/Art/Meshes";
        private const string PrefabFolder = "Assets/Prefabs/Planets";
        private const string ScenePath = "Assets/Scenes/HoangFeatureDemo.unity";
        private const string ScreenshotFolder = "docs/hoang/screenshots";
        private const string SourceUrl = "https://nssdc.gsfc.nasa.gov/planetary/factsheet/";

        // Vành đai chính Sao Thổ (C → A): 74 658 km → 136 775 km, theo bán kính Sao Thổ 58 232 km.
        private const float RingInnerRadii = 1.28f;
        private const float RingOuterRadii = 2.35f;

        // Kích thước trong scene demo = kích thước AR × hệ số này (chỉ để xem trên PC).
        private const float DemoMultiplier = 4f;

        private readonly struct Definition
        {
            public Definition(string id, string name, string summary, float au, float radius,
                float orbitDays, float rotationHours, float tilt, int moons, string hex, bool rings)
            {
                Id = id; Name = name; Summary = summary; Au = au; Radius = radius;
                OrbitDays = orbitDays; RotationHours = rotationHours; Tilt = tilt; Moons = moons;
                Color = ColorUtility.TryParseHtmlString(hex, out var color) ? color : Color.white;
                Rings = rings;
            }

            public string Id { get; }
            public string Name { get; }
            public string Summary { get; }
            public float Au { get; }
            public float Radius { get; }
            public float OrbitDays { get; }
            public float RotationHours { get; }
            public float Tilt { get; }
            public int Moons { get; }
            public Color Color { get; }
            public bool Rings { get; }
        }

        /// <summary>
        /// SỐ LIỆU CHÍNH THỨC CỦA DỰ ÁN (NASA NSSDC Planetary Fact Sheet).
        /// AU = bán trục lớn, làm tròn 3 chữ số. Độ nghiêng trục = obliquity to orbit.
        /// </summary>
        private static readonly Definition[] Definitions =
        {
            new("sun", "Mặt Trời", "Ngôi sao ở trung tâm, chứa phần lớn khối lượng của Hệ Mặt Trời.", 0f, 695700f, 0f, 609.1f, 7.25f, 0, "#FDB813", false),
            new("mercury", "Sao Thủy", "Hành tinh nhỏ nhất và gần Mặt Trời nhất, có bề mặt nhiều hố va chạm.", 0.387f, 2439.7f, 88f, 1407.6f, 0.03f, 0, "#A6A6A6", false),
            new("venus", "Sao Kim", "Hành tinh đá với khí quyển dày và hiệu ứng nhà kính rất mạnh.", 0.723f, 6051.8f, 224.7f, 5832.5f, 177.4f, 0, "#E3BB76", false),
            new("earth", "Trái Đất", "Hành tinh quê hương của chúng ta và là nơi duy nhất đã biết có sự sống.", 1f, 6371f, 365.26f, 23.93f, 23.44f, 1, "#2E86DE", false),
            new("mars", "Sao Hỏa", "Một thế giới đá lạnh, màu đỏ do khoáng vật sắt bị oxy hóa.", 1.524f, 3389.5f, 687f, 24.62f, 25.19f, 2, "#C1440E", false),
            new("jupiter", "Sao Mộc", "Hành tinh lớn nhất, một khí khổng lồ với các dải mây và Vết Đỏ Lớn.", 5.203f, 69911f, 4332.6f, 9.93f, 3.13f, 95, "#D8CA9D", true),
            new("saturn", "Sao Thổ", "Khí khổng lồ nổi bật với hệ vành đai băng và đá rộng lớn.", 9.537f, 58232f, 10759.2f, 10.7f, 26.73f, 146, "#EAD6A0", true),
            new("uranus", "Sao Thiên Vương", "Hành tinh băng khổng lồ quay gần như nằm nghiêng trên quỹ đạo.", 19.191f, 25362f, 30688.5f, 17.24f, 97.77f, 27, "#7DE3F4", true),
            new("neptune", "Sao Hải Vương", "Hành tinh xa nhất, một thế giới xanh với gió rất mạnh.", 30.069f, 24622f, 60182f, 16.11f, 28.32f, 14, "#4169E1", true),
        };

        public readonly struct Content
        {
            public Content(PlanetData[] data, GameObject[] prefabs, SolarSystemScale scale)
            {
                Data = data; Prefabs = prefabs; Scale = scale;
            }

            /// <summary>9 thiên thể, Mặt Trời ở vị trí 0.</summary>
            public PlanetData[] Data { get; }
            /// <summary>9 prefab, Mặt Trời ở vị trí 0.</summary>
            public GameObject[] Prefabs { get; }
            public SolarSystemScale Scale { get; }
        }

        [MenuItem("Solar System AR/Generate Hoang Content (Data, Prefabs, Demo Scene)")]
        public static void Generate()
        {
            GenerateContent();
            CreateDemoScene();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[SolarSystemAR] Planet data, prefabs and demo scene generated.");
        }

        public static void GenerateFromCommandLine() => Generate();

        /// <summary>Sinh (hoặc cập nhật) dữ liệu, thang tỉ lệ, material và prefab; không đụng scene.</summary>
        public static Content GenerateContent()
        {
            EnsureFolders();
            var scale = CreateScaleAsset();
            var data = CreatePlanetData();
            var prefabs = CreatePrefabs(data, scale);
            AssetDatabase.SaveAssets();
            return new Content(data, prefabs, scale);
        }

        /// <summary>Nạp nội dung có sẵn; nếu thiếu thì sinh mới.</summary>
        public static Content LoadOrGenerateContent()
        {
            var scale = AssetDatabase.LoadAssetAtPath<SolarSystemScale>(ScaleAssetPath);
            var data = new PlanetData[Definitions.Length];
            var prefabs = new GameObject[Definitions.Length];
            for (var i = 0; i < Definitions.Length; i++)
            {
                data[i] = AssetDatabase.LoadAssetAtPath<PlanetData>($"{DataFolder}/{Definitions[i].Id}.asset");
                prefabs[i] = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabFolder}/{Definitions[i].Id}.prefab");
                if (data[i] == null || prefabs[i] == null || prefabs[i].GetComponent<PlanetRuntimeView>() == null)
                {
                    return GenerateContent();
                }
            }

            return scale == null ? GenerateContent() : new Content(data, prefabs, scale);
        }

        private static void EnsureFolders()
        {
            EnsureFolder("Assets", "Data");
            EnsureFolder("Assets/Data", "Planets");
            EnsureFolder("Assets", "Art");
            EnsureFolder("Assets/Art", "Materials");
            EnsureFolder("Assets/Art/Materials", "Planets");
            EnsureFolder("Assets/Art", "Textures");
            EnsureFolder("Assets/Art/Textures", "Planets");
            EnsureFolder("Assets/Art", "Meshes");
            EnsureFolder("Assets", "Prefabs");
            EnsureFolder("Assets/Prefabs", "Planets");
        }

        private static void EnsureFolder(string parent, string child)
        {
            if (!AssetDatabase.IsValidFolder($"{parent}/{child}"))
            {
                AssetDatabase.CreateFolder(parent, child);
            }
        }

        // ───────────────────────── Dữ liệu ─────────────────────────
        private static SolarSystemScale CreateScaleAsset()
        {
            var scale = AssetDatabase.LoadAssetAtPath<SolarSystemScale>(ScaleAssetPath);
            if (scale == null)
            {
                scale = ScriptableObject.CreateInstance<SolarSystemScale>();
                // 1 m/AU · Trái Đất 8 cm · hành tinh tối thiểu 5 cm · Mặt Trời 60 cm.
                scale.Configure(ScaleCalculator.DefaultMetresPerAU, 0.08f, 0.6f, 0.05f, 0.65f);
                AssetDatabase.CreateAsset(scale, ScaleAssetPath);
            }

            return scale;
        }

        private static PlanetData[] CreatePlanetData()
        {
            var result = new PlanetData[Definitions.Length];
            for (var i = 0; i < Definitions.Length; i++)
            {
                var d = Definitions[i];
                var path = $"{DataFolder}/{d.Id}.asset";
                var asset = AssetDatabase.LoadAssetAtPath<PlanetData>(path);
                if (asset == null)
                {
                    asset = ScriptableObject.CreateInstance<PlanetData>();
                    AssetDatabase.CreateAsset(asset, path);
                }

                asset.Configure(d.Id, d.Name, d.Summary, d.Au, d.Radius, d.OrbitDays, d.RotationHours,
                    d.Tilt, d.Moons, d.Color, d.Rings, SourceUrl);
                EditorUtility.SetDirty(asset);
                result[i] = asset;
            }

            return result;
        }

        // ───────────────────────── Texture, material, mesh ─────────────────────────
        private static Texture2D ImportTexture(string fileName, bool clampU)
        {
            var path = $"{TextureFolder}/{fileName}";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                Debug.LogWarning($"[SolarSystemAR] Thiếu texture {path}; dùng màu trơn.");
                return null;
            }

            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = true;
            importer.mipmapEnabled = true;
            importer.wrapModeU = clampU ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
            importer.wrapModeV = TextureWrapMode.Clamp;
            importer.anisoLevel = 2;
            importer.maxTextureSize = 2048;
            importer.alphaIsTransparency = fileName.EndsWith(".png");
            // Android: 1K đủ cho hành tinh vài chục cm và nhẹ RAM.
            importer.SetPlatformTextureSettings(new TextureImporterPlatformSettings
            {
                name = "Android",
                overridden = true,
                maxTextureSize = 1024,
                format = TextureImporterFormat.ASTC_6x6,
            });
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Material CreateBodyMaterial(Definition d)
        {
            var path = $"{MaterialFolder}/{d.Id}.mat";
            var isSun = d.Id == "sun";
            var shader = Shader.Find(isSun ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit");
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader) { name = d.Name };
                AssetDatabase.CreateAsset(material, path);
            }

            material.shader = shader;
            material.shaderKeywords = System.Array.Empty<string>();
            var texture = ImportTexture($"{d.Id}.jpg", false);
            material.SetTexture("_BaseMap", texture);
            material.SetColor("_BaseColor", texture != null ? Color.white : d.Color);
            if (!isSun)
            {
                material.SetFloat("_Smoothness", d.Id == "earth" ? 0.35f : 0.12f);
                material.SetFloat("_Metallic", 0f);
            }

            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material CreateRingMaterial()
        {
            const string path = MaterialFolder + "/saturn_ring.mat";
            var shader = Shader.Find("Universal Render Pipeline/Unlit");
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader) { name = "Vành đai Sao Thổ" };
                AssetDatabase.CreateAsset(material, path);
            }

            material.shader = shader;
            material.SetTexture("_BaseMap", ImportTexture("saturn_ring.png", true));
            material.SetColor("_BaseColor", new Color(0.92f, 0.88f, 0.8f, 1f));
            // URP Unlit trong suốt, hai mặt.
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_Cull", 0f);
            material.SetFloat("_ZWrite", 0f);
            material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
            material.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.SetOverrideTag("RenderType", "Transparent");
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            material.doubleSidedGI = true;
            EditorUtility.SetDirty(material);
            return material;
        }

        /// <summary>Vành khuyên phẳng; U chạy từ mép trong ra mép ngoài khớp texture vành đai.</summary>
        private static Mesh CreateRingMesh()
        {
            const string path = MeshFolder + "/saturn_ring.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh == null)
            {
                mesh = new Mesh { name = "Saturn Ring" };
                AssetDatabase.CreateAsset(mesh, path);
            }

            const int segments = 128;
            var inner = RingInnerRadii * 0.5f; // sphere đường kính 1 → bán kính 0,5
            var outer = RingOuterRadii * 0.5f;
            var vertices = new Vector3[(segments + 1) * 2];
            var uvs = new Vector2[vertices.Length];
            var normals = new Vector3[vertices.Length];
            var triangles = new int[segments * 6];
            for (var i = 0; i <= segments; i++)
            {
                var angle = i / (float)segments * Mathf.PI * 2f;
                var dir = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                vertices[i * 2] = dir * inner;
                vertices[i * 2 + 1] = dir * outer;
                uvs[i * 2] = new Vector2(0f, 0.5f);
                uvs[i * 2 + 1] = new Vector2(1f, 0.5f);
                normals[i * 2] = normals[i * 2 + 1] = Vector3.up;
                if (i == segments) continue;
                var t = i * 6;
                var v = i * 2;
                triangles[t] = v; triangles[t + 1] = v + 1; triangles[t + 2] = v + 3;
                triangles[t + 3] = v; triangles[t + 4] = v + 3; triangles[t + 5] = v + 2;
            }

            mesh.Clear();
            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.normals = normals;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            EditorUtility.SetDirty(mesh);
            return mesh;
        }

        // ───────────────────────── Prefab ─────────────────────────
        private static GameObject[] CreatePrefabs(IReadOnlyList<PlanetData> data, SolarSystemScale scale)
        {
            var result = new GameObject[Definitions.Length];
            // Mesh của primitive Sphere chuẩn: đường kính đúng 1 đơn vị.
            var temp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            var sphereMesh = temp.GetComponent<MeshFilter>().sharedMesh;
            Object.DestroyImmediate(temp);
            Debug.Log($"[SolarSystemAR] Sphere mesh '{sphereMesh.name}' size = {sphereMesh.bounds.size.x:0.###}");
            for (var i = 0; i < Definitions.Length; i++)
            {
                var d = Definitions[i];
                var root = new GameObject(d.Name);

                var tilt = new GameObject("Tilt").transform;
                tilt.SetParent(root.transform, false);
                // Nghiêng quanh trục X để vành đai Sao Thổ mở ra phía người xem thay vì nằm cạnh.
                tilt.localRotation = Quaternion.Euler(d.Tilt, 0f, 0f);

                var body = new GameObject("Body", typeof(MeshFilter), typeof(MeshRenderer));
                body.transform.SetParent(tilt, false);
                body.GetComponent<MeshFilter>().sharedMesh = sphereMesh;
                var bodyRenderer = body.GetComponent<MeshRenderer>();
                bodyRenderer.sharedMaterial = CreateBodyMaterial(d);
                bodyRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

                if (d.Id == "saturn")
                {
                    var ring = new GameObject("Ring", typeof(MeshFilter), typeof(MeshRenderer));
                    ring.transform.SetParent(tilt, false);
                    ring.GetComponent<MeshFilter>().sharedMesh = CreateRingMesh();
                    var ringRenderer = ring.GetComponent<MeshRenderer>();
                    ringRenderer.sharedMaterial = CreateRingMaterial();
                    ringRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                }

                var labelObject = new GameObject("Nhãn 3D", typeof(TextMesh), typeof(PlanetLabel3D));
                labelObject.transform.SetParent(root.transform, false);
                var label = labelObject.GetComponent<TextMesh>();
                label.text = d.Name;
                label.fontSize = 48;
                label.characterSize = 0.035f;
                label.anchor = TextAnchor.LowerCenter;
                label.alignment = TextAlignment.Center;
                label.color = Color.white;
                labelObject.GetComponent<PlanetLabel3D>().Configure(data[i], label, 0.022f);

                root.AddComponent<PlanetRuntimeView>().Configure(data[i], body.transform, scale);

                result[i] = PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabFolder}/{d.Id}.prefab");
                Object.DestroyImmediate(root);
            }

            return result;
        }

        // ───────────────────────── Scene demo (PC) ─────────────────────────
        private static readonly Vector3[] DemoPositions =
        {
            new(0f, 2.95f, 0f),                                              // Mặt Trời
            new(-2.4f, 1.15f, 0f), new(-0.8f, 1.15f, 0f), new(0.8f, 1.15f, 0f), new(2.4f, 1.15f, 0f),
            new(-1.75f, -0.55f, 0f), new(1.55f, -0.55f, 0f),                 // Mộc, Thổ
            new(-1.2f, -2.2f, 0f), new(1.2f, -2.2f, 0f),                    // Thiên Vương, Hải Vương
        };

        private static void CreateDemoScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "HoangFeatureDemo";
            // NewScene giải phóng asset không được tham chiếu → nạp lại để tránh tham chiếu "null giả".
            var content = LoadOrGenerateContent();

            var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Hex("#050D1A");
            camera.transform.SetPositionAndRotation(new Vector3(0f, 1.4f, -10.8f), Quaternion.Euler(5f, 0f, 0f));

            var lightObject = new GameObject("Sun Light", typeof(Light));
            var light = lightObject.GetComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 2.2f;
            lightObject.transform.rotation = Quaternion.Euler(20f, -55f, 0f);

            for (var i = 0; i < content.Prefabs.Length; i++)
            {
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(content.Prefabs[i], scene);
                instance.transform.position = DemoPositions[i];
                instance.GetComponent<PlanetRuntimeView>().Configure(content.Data[i],
                    instance.transform.Find("Tilt/Body"), content.Scale, DemoMultiplier);
            }

            EnsureEventSystem();
            var canvas = CreateCanvas("Solar UI", camera);
            var ui = BuildAppUi(canvas.transform, content.Scale, Definitions.Length, arMode: false);
            cameraObject.AddComponent<PlanetPreviewSelector>().Configure(camera, ui.InfoPanel, ui.Discovery);

            RenderPreviews(camera, ui, content.Data);

            ui.MainMenu.SetActive(true);
            ui.Tutorial.SetActive(false);
            ui.Hud.SetActive(false);
            ui.Quiz.SetActive(false);
            ui.InfoPanel.Hide();
            ui.Discovery.PreviewCount(0);

            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        // ───────────────────────── Ảnh preview cho docs ─────────────────────────
        private static void RenderPreviews(Camera camera, AppUi ui, IReadOnlyList<PlanetData> data)
        {
            Directory.CreateDirectory(ScreenshotFolder);

            SetScreen(ui, menu: true);
            Capture(camera, $"{ScreenshotFolder}/hoang-ui-preview.png");

            SetScreen(ui, tutorial: true);
            Capture(camera, $"{ScreenshotFolder}/ui-2-tutorial.png");

            SetScreen(ui, hud: true);
            ui.Discovery.PreviewCount(3);
            ui.InfoPanel.Show(data[6]); // Sao Thổ: có vành đai và dòng tỉ lệ AR
            Capture(camera, $"{ScreenshotFolder}/ui-3-explore.png");
            ui.InfoPanel.Hide();

            SetScreen(ui, hud: true);
            Capture(camera, $"{ScreenshotFolder}/ui-3b-planets.png");

            SetScreen(ui, hud: true, quiz: true);
            ui.QuizController.PreviewAnswer(0);
            Capture(camera, $"{ScreenshotFolder}/ui-4-quiz.png");

            AssetDatabase.Refresh();
        }

        private static void SetScreen(AppUi ui, bool menu = false, bool tutorial = false, bool hud = false, bool quiz = false)
        {
            ui.MainMenu.SetActive(menu);
            ui.Tutorial.SetActive(tutorial);
            ui.Hud.SetActive(hud);
            ui.Quiz.SetActive(quiz);
        }

        public static void Capture(Camera camera, string path) => Capture(camera, path, 720, 1280);

        /// <summary>Chụp camera ra PNG với độ phân giải tuỳ chọn (kiểm tra nhiều tỉ lệ màn hình).</summary>
        public static void Capture(Camera camera, string path, int width, int height)
        {
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
            var target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            var previousTarget = camera.targetTexture;
            var previousActive = RenderTexture.active;
            camera.targetTexture = target;
            // Nhãn 3D tự canh theo camera trong LateUpdate; ở Edit mode gọi tay một lần.
            foreach (var label in Object.FindObjectsByType<PlanetLabel3D>())
            {
                typeof(PlanetLabel3D).GetMethod("Awake", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.Invoke(label, null);
                typeof(PlanetLabel3D).GetMethod("LateUpdate", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.Invoke(label, null);
            }

            Canvas.ForceUpdateCanvases();
            camera.Render();
            RenderTexture.active = target;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            camera.targetTexture = previousTarget;
            RenderTexture.active = previousActive;
            Object.DestroyImmediate(texture);
            Object.DestroyImmediate(target);
        }
    }
}
