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
        private const string RoomScaleAssetPath = "Assets/Data/SolarSystemScale_Room.asset";
        private const string TabletopScaleAssetPath = "Assets/Data/SolarSystemScale_Tabletop.asset";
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

        /// <summary>
        /// Thông tin bổ sung cho bảng thông tin (NASA NSSDC Planetary/Sun Fact Sheet):
        /// nhiệt độ trung bình (°C; Mặt Trời: quang quyển 5.772 K), trọng lực bề mặt (m/s²) và một sự thật thú vị.
        /// </summary>
        private static readonly System.Collections.Generic.Dictionary<string, (float TempC, float Gravity, string Fact)> ExtraFacts = new()
        {
            ["sun"] = (5500f, 274f, "Chiếm khoảng 99,86% khối lượng của cả Hệ Mặt Trời. Ánh sáng của nó mất khoảng 8 phút 20 giây để tới Trái Đất."),
            ["mercury"] = (167f, 3.7f, "Gần như không có khí quyển giữ nhiệt: ban ngày khoảng 430 °C, ban đêm xuống khoảng −180 °C."),
            ["venus"] = (464f, 8.9f, "Nóng nhất Hệ Mặt Trời dù không gần Mặt Trời nhất, vì hiệu ứng nhà kính. Nó tự quay ngược chiều các hành tinh khác."),
            ["earth"] = (15f, 9.8f, "Hành tinh duy nhất đã biết có nước lỏng trên bề mặt; khoảng 71% bề mặt là đại dương."),
            ["mars"] = (-65f, 3.7f, "Có núi lửa Olympus Mons cao khoảng 22 km, gấp khoảng 2,5 lần đỉnh Everest."),
            ["jupiter"] = (-110f, 23.1f, "Vết Đỏ Lớn là một cơn bão rộng hơn cả Trái Đất, đã tồn tại ít nhất vài trăm năm."),
            ["saturn"] = (-140f, 9.0f, "Khối lượng riêng trung bình chỉ khoảng 0,69 g/cm³, nhỏ hơn cả nước."),
            ["uranus"] = (-195f, 8.7f, "Trục nghiêng khoảng 98°: mỗi cực lần lượt có khoảng 42 năm ban ngày rồi 42 năm ban đêm."),
            ["neptune"] = (-200f, 11.0f, "Có gió mạnh nhất Hệ Mặt Trời, có thể vượt 2.000 km/h."),
        };

        /// <summary>Cấu trúc lớp bên trong cho chế độ Mặt cắt 3D của đủ 9 thiên thể.</summary>
        private static PlanetLayerData Layer(string name, string desc, float ratio, string hex) => new()
        {
            name = name,
            description = desc,
            outerRadiusRatio = ratio,
            color = ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.white,
        };

        private static readonly Dictionary<string, PlanetLayerData[]> InternalLayersMap = new()
        {
            ["sun"] = new[]
            {
                Layer("Quang cầu", "Lớp bề mặt phát sáng (~5.500 °C)", 0.99f, "#FDB813"),
                Layer("Vùng đối lưu", "Plasma nóng dâng lên và chìm xuống", 0.94f, "#F97316"),
                Layer("Vùng bức xạ", "Truyền năng lượng bằng photon", 0.70f, "#FACC15"),
                Layer("Lõi nhiệt hạch", "Phản ứng tổng hợp Hydro thành Heli (~15 triệu °C)", 0.25f, "#FEF9C3"),
            },
            ["mercury"] = new[]
            {
                Layer("Vỏ đá", "Vỏ silicat mỏng, nhiều hố va chạm", 0.99f, "#9CA3AF"),
                Layer("Manti silicat", "Lớp đá mỏng bao quanh lõi lớn", 0.94f, "#B45309"),
                Layer("Lõi sắt – niken", "Chiếm tới ~82% bán kính Sao Thủy", 0.82f, "#FDE047"),
            },
            ["venus"] = new[]
            {
                Layer("Vỏ bazan", "Bề mặt núi lửa và đồng bằng dung nham", 0.99f, "#D97706"),
                Layer("Manti đá", "Lớp đá silicat nóng dày", 0.95f, "#C2410C"),
                Layer("Lõi sắt – niken", "Lõi kim loại đặc ở trung tâm", 0.52f, "#FBBF24"),
            },
            ["earth"] = new[]
            {
                Layer("Vỏ Trái Đất", "Lục địa và đáy đại dương rắn", 0.99f, "#6B7280"),
                Layer("Manti", "Đá silicat nóng, kiến tạo mảng", 0.95f, "#DC2626"),
                Layer("Lõi ngoài lỏng", "Sắt – niken lỏng tạo từ trường", 0.55f, "#F59E0B"),
                Layer("Lõi trong rắn", "Sắt – niken rắn dưới áp suất cực lớn", 0.20f, "#FEF08A"),
            },
            ["mars"] = new[]
            {
                Layer("Vỏ oxit sắt", "Bụi và đá giàu sắt tạo màu đỏ", 0.99f, "#B91C1C"),
                Layer("Manti silicat", "Lớp đá dày không hoạt động kiến tạo", 0.94f, "#EA580C"),
                Layer("Lõi sắt – lưu huỳnh", "Lõi kim loại một phần lỏng", 0.50f, "#FCD34D"),
            },
            ["jupiter"] = new[]
            {
                Layer("Khí quyển H₂/He", "Các dải mây amoniac và bão lớn", 0.99f, "#D8CA9D"),
                Layer("Hydro lỏng", "Khí bị nén thành chất lỏng dày đặc", 0.92f, "#C08457"),
                Layer("Hydro kim loại", "Dẫn điện, sinh ra từ trường cực mạnh", 0.78f, "#60A5FA"),
                Layer("Lõi đặc", "Đá, kim loại và băng áp suất siêu cao", 0.18f, "#E5E7EB"),
            },
            ["saturn"] = new[]
            {
                Layer("Khí quyển H₂/He", "Tầng mây vàng nhạt và gió siêu thanh", 0.99f, "#EAD6A0"),
                Layer("Hydro lỏng", "Tầng hydro và heli hóa lỏng", 0.90f, "#D4A373"),
                Layer("Hydro kim loại", "Bao quanh lõi và sinh từ trường", 0.60f, "#93C5FD"),
                Layer("Lõi đá – băng", "Lõi đặc nóng ở trung tâm", 0.22f, "#E5E7EB"),
            },
            ["uranus"] = new[]
            {
                Layer("Khí quyển CH₄/H₂", "Khí metan tạo sắc xanh ngọc", 0.99f, "#7DE3F4"),
                Layer("Manti băng", "Hỗn hợp đặc nước, amoniac và metan", 0.80f, "#0284C7"),
                Layer("Lõi đá", "Lõi đá silicat – sắt nhỏ", 0.22f, "#94A3B8"),
            },
            ["neptune"] = new[]
            {
                Layer("Khí quyển CH₄/H₂", "Tầng mây xanh thẫm, gió > 2.000 km/h", 0.99f, "#4169E1"),
                Layer("Manti băng dày", "Nước, amoniac và metan nóng áp suất cao", 0.82f, "#1D4ED8"),
                Layer("Lõi đá – silicat", "Lõi đá đặc tương đương cỡ Trái Đất", 0.25f, "#94A3B8"),
            },
        };

        public readonly struct Content
        {
            public Content(PlanetData[] data, GameObject[] prefabs, SolarSystemScale scale,
                SolarSystemScale roomScale, SolarSystemScale tabletopScale)
            {
                Data = data; Prefabs = prefabs; Scale = scale; RoomScale = roomScale; TabletopScale = tabletopScale;
            }

            /// <summary>9 thiên thể, Mặt Trời ở vị trí 0.</summary>
            public PlanetData[] Data { get; }
            /// <summary>9 prefab, Mặt Trời ở vị trí 0.</summary>
            public GameObject[] Prefabs { get; }
            /// <summary>Thang "Đi bộ ngoài trời" 1 m/AU (đúng tỉ lệ khoảng cách).</summary>
            public SolarSystemScale Scale { get; }
            /// <summary>Thang "Trong phòng" nén √AU (~5,5 m, nâng 1 m, quỹ đạo chậm).</summary>
            public SolarSystemScale RoomScale { get; }
            /// <summary>Thang "Mặt bàn" Tabletop AR (~0,93 m, nâng 20 cm, 8 quỹ đạo quay).</summary>
            public SolarSystemScale TabletopScale { get; }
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
            var roomScale = CreateRoomScaleAsset();
            var tabletopScale = CreateTabletopScaleAsset();
            var data = CreatePlanetData();
            var prefabs = CreatePrefabs(data, scale);
            AssetDatabase.SaveAssets();
            return new Content(data, prefabs, scale, roomScale, tabletopScale);
        }

        /// <summary>Nạp nội dung có sẵn; nếu thiếu thì sinh mới.</summary>
        public static Content LoadOrGenerateContent()
        {
            var scale = AssetDatabase.LoadAssetAtPath<SolarSystemScale>(ScaleAssetPath);
            var roomScale = AssetDatabase.LoadAssetAtPath<SolarSystemScale>(RoomScaleAssetPath);
            var tabletopScale = AssetDatabase.LoadAssetAtPath<SolarSystemScale>(TabletopScaleAssetPath);
            var data = new PlanetData[Definitions.Length];
            var prefabs = new GameObject[Definitions.Length];
            for (var i = 0; i < Definitions.Length; i++)
            {
                data[i] = AssetDatabase.LoadAssetAtPath<PlanetData>($"{DataFolder}/{Definitions[i].Id}.asset");
                prefabs[i] = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabFolder}/{Definitions[i].Id}.prefab");
                if (data[i] == null || prefabs[i] == null || prefabs[i].GetComponent<PlanetRuntimeView>() == null ||
                    data[i].InternalLayers == null || data[i].InternalLayers.Count == 0)
                {
                    return GenerateContent();
                }
            }

            return scale == null || roomScale == null || tabletopScale == null
                ? GenerateContent()
                : new Content(data, prefabs, scale, roomScale, tabletopScale);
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

            // Đúng tỉ lệ khoảng cách: Sao Hải Vương 30 m; nâng 1 m; hành tinh từ 4 m (Sao Mộc) có anchor riêng.
            scale.ConfigureMode("Ngoài trời · đúng tỉ lệ (~30 m)", SolarDistanceMode.Linear, 0.15f, 0.6f, 4f,
                elevationMetres: 1f, orbitalMotion: false, orbitSpeed: 0f);
            EditorUtility.SetDirty(scale);
            return scale;
        }

        /// <summary>
        /// Thang "Trong phòng" (bán kính 5,5 m, phóng đại đồng bộ 5,5/3,0 ≈ 1,833× từ bản 3 m):
        /// - Kích thước hành tinh: D_i = 5,5 cm × √(D_i_real / D_Mercury_real) (Trái Đất ≈ 8,89 cm; Mặt Trời = 55 cm).
        /// - Quỹ đạo: R_i = 0,458 + 5,042 × (√r_i − √r_Mercury) / (√r_Neptune − √r_Mercury) → Sao Thủy 0,458 m, Sao Hải Vương 5,50 m.
        /// Nâng 1 m so với mặt phẳng, hành tinh chuyển động quỹ đạo rất chậm (0,6×) để dễ chạm.
        /// </summary>
        private static SolarSystemScale CreateRoomScaleAsset()
        {
            var scale = AssetDatabase.LoadAssetAtPath<SolarSystemScale>(RoomScaleAssetPath);
            if (scale == null)
            {
                scale = ScriptableObject.CreateInstance<SolarSystemScale>();
                AssetDatabase.CreateAsset(scale, RoomScaleAssetPath);
            }

            const float scaleFactor = 5.5f / 3f;
            const float mercuryRadiusKm = 2439.7f;
            var mercuryDiameter = 0.03f * scaleFactor;
            var earthDiameter = mercuryDiameter * Mathf.Sqrt(PlanetData.EarthMeanRadiusKm / mercuryRadiusKm);
            var sunDiameter = 0.30f * scaleFactor;
            scale.ConfigureNormalizedOrbitRange(0.25f * scaleFactor, 5.5f);
            scale.ConfigureMode("Trong phòng · quỹ đạo 5,5 m", SolarDistanceMode.NormalizedSqrt, 0.08f, 0.35f, 1000f,
                elevationMetres: 1f, orbitalMotion: true, orbitSpeed: 0.6f);
            scale.Configure(1f, earthDiameter, sunDiameter, mercuryDiameter, 0.5f);
            EditorUtility.SetDirty(scale);
            return scale;
        }

        /// <summary>
        /// Thang "Mặt bàn" (Tabletop AR kiểu SolAR System): khoảng cách = √AU × 0,085 m →
        /// Sao Thủy 5,3 cm, Trái Đất 8,5 cm, Sao Hải Vương 46,6 cm (Ø ~0,93 m, đặt gọn trên bàn học),
        /// nâng 20 cm phía trên mặt bàn, 8 hành tinh quay chậm quanh Mặt Trời.
        /// </summary>
        private static SolarSystemScale CreateTabletopScaleAsset()
        {
            var scale = AssetDatabase.LoadAssetAtPath<SolarSystemScale>(TabletopScaleAssetPath);
            if (scale == null)
            {
                scale = ScriptableObject.CreateInstance<SolarSystemScale>();
                AssetDatabase.CreateAsset(scale, TabletopScaleAssetPath);
            }

            scale.ConfigureMode("Mặt bàn · Tabletop AR (~1 m)", SolarDistanceMode.SqrtCompressed, 0.03f, 0.12f, 1000f,
                elevationMetres: 0.20f, orbitalMotion: true, orbitSpeed: 1f);
            scale.Configure(0.085f, 0.022f, 0.08f, 0.015f, 0.45f);
            EditorUtility.SetDirty(scale);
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
                if (ExtraFacts.TryGetValue(d.Id, out var extra))
                {
                    asset.ConfigureExtraFacts(extra.TempC, extra.Gravity, extra.Fact);
                }

                if (InternalLayersMap.TryGetValue(d.Id, out var layers))
                {
                    asset.ConfigureInternalLayers(layers);
                }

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
            importer.anisoLevel = 8;
            importer.filterMode = FilterMode.Trilinear;
            importer.maxTextureSize = 2048;
            importer.alphaIsTransparency = fileName.EndsWith(".png");
            // Android "Nét cao": giữ đủ 2K và nén ASTC 4×4 (8 bit/pixel, gần như không mất chi tiết).
            // Bản 1K / ASTC 6×6 trước đây làm hành tinh bị mờ khi đứng gần.
            importer.SetPlatformTextureSettings(new TextureImporterPlatformSettings
            {
                name = "Android",
                overridden = true,
                maxTextureSize = 2048,
                format = TextureImporterFormat.ASTC_4x4,
                compressionQuality = 100,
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

        /// <summary>
        /// Cầu UV đường kính 1, U theo kinh độ (khớp texture equirectangular), V từ cực Nam (0) tới cực Bắc (1).
        /// </summary>
        private static Mesh CreateSphereMesh(int longitudeSegments, int latitudeSegments)
        {
            const string path = MeshFolder + "/planet_sphere.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (mesh == null)
            {
                mesh = new Mesh { name = "Planet Sphere" };
                AssetDatabase.CreateAsset(mesh, path);
            }

            var columns = longitudeSegments + 1;
            var vertices = new Vector3[columns * (latitudeSegments + 1)];
            var normals = new Vector3[vertices.Length];
            var uvs = new Vector2[vertices.Length];
            for (var lat = 0; lat <= latitudeSegments; lat++)
            {
                var theta = Mathf.PI * lat / latitudeSegments; // 0 = cực Nam, π = cực Bắc
                var ringRadius = Mathf.Sin(theta);
                var y = -Mathf.Cos(theta);
                for (var lon = 0; lon <= longitudeSegments; lon++)
                {
                    var phi = 2f * Mathf.PI * lon / longitudeSegments;
                    var normal = new Vector3(Mathf.Cos(phi) * ringRadius, y, Mathf.Sin(phi) * ringRadius);
                    var index = lat * columns + lon;
                    normals[index] = normal;
                    vertices[index] = normal * 0.5f;
                    uvs[index] = new Vector2((float)lon / longitudeSegments, (float)lat / latitudeSegments);
                }
            }

            var triangles = new int[longitudeSegments * latitudeSegments * 6];
            var t = 0;
            for (var lat = 0; lat < latitudeSegments; lat++)
            {
                for (var lon = 0; lon < longitudeSegments; lon++)
                {
                    var a = lat * columns + lon;
                    var b = a + 1;
                    var c = a + columns;
                    var d = c + 1;
                    // Mặt hướng ra ngoài (Unity: chiều kim đồng hồ khi nhìn từ ngoài).
                    triangles[t++] = a; triangles[t++] = c; triangles[t++] = d;
                    triangles[t++] = a; triangles[t++] = d; triangles[t++] = b;
                }
            }

            mesh.Clear();
            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            EditorUtility.SetDirty(mesh);
            return mesh;
        }

        // ───────────────────────── Prefab ─────────────────────────
        private static GameObject[] CreatePrefabs(IReadOnlyList<PlanetData> data, SolarSystemScale scale)
        {
            var result = new GameObject[Definitions.Length];
            // Cầu UV mịn 96×48 (đường kính 1): nhìn gần không còn gãy cạnh như sphere mặc định.
            var sphereMesh = CreateSphereMesh(96, 48);
            Debug.Log($"[SolarSystemAR] Sphere mesh '{sphereMesh.name}' size = {sphereMesh.bounds.size.x:0.###}, " +
                      $"{sphereMesh.vertexCount} vertices");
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
                // Cỡ font gấp đôi + characterSize giảm một nửa: cùng kích thước, chữ nét gấp đôi.
                label.fontSize = 96;
                label.characterSize = 0.0175f;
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
