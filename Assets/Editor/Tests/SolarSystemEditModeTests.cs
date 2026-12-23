using System;
using System.Collections.Generic;
using NUnit.Framework;
using SolarSystemAR.AR;
using SolarSystemAR.Core;
using SolarSystemAR.UI;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Management;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace SolarSystemAR.Editor.Tests
{
    /// <summary>
    /// Kiểm thử tự động (EditMode) cho phần tính toán và cấu hình scene.
    /// Không thay thế test trên thiết bị (T01–T10): các mục cần camera, GPS, đi bộ ngoài trời
    /// vẫn phải đo thật và ghi vào docs/qa.
    /// </summary>
    public sealed class ScaleCalculatorTests
    {
        [Test]
        public void AuToMeters_OneMetrePerAu_IsIdentity()
        {
            Assert.AreEqual(1f, ScaleCalculator.AuToMeters(1f), 1e-6f);
            Assert.AreEqual(30.069f, ScaleCalculator.AuToMeters(30.069f, 1f), 1e-4f);
        }

        [TestCase(0.5f)]
        [TestCase(2f)]
        public void AuToMeters_ScalesLinearly(float metresPerAu)
        {
            Assert.AreEqual(5.203f * metresPerAu, ScaleCalculator.AuToMeters(5.203f, metresPerAu), 1e-4f);
        }

        [Test]
        public void AuToMeters_RejectsInvalidInput()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => ScaleCalculator.AuToMeters(-1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => ScaleCalculator.AuToMeters(1f, 0f));
            Assert.Throws<ArgumentOutOfRangeException>(() => ScaleCalculator.AuToMeters(float.NaN));
        }

        [Test]
        public void CalculatePosition_IgnoresVerticalAndNormalizes()
        {
            var origin = new Vector3(1f, 0.5f, -2f);
            var position = ScaleCalculator.CalculatePosition(origin, new Vector3(0f, 3f, 10f), 5.203f);
            Assert.AreEqual(origin.y, position.y, 1e-6f, "Hành tinh phải cùng độ cao với Mặt Trời.");
            Assert.AreEqual(5.203f, Vector3.Distance(origin, position), 1e-4f);
        }

        [Test]
        public void CompressedAuToMeters_UsesSquareRoot()
        {
            Assert.AreEqual(0.5f, ScaleCalculator.CompressedAuToMeters(1f, 0.5f), 1e-6f);
            Assert.AreEqual(2.742f, ScaleCalculator.CompressedAuToMeters(30.069f, 0.5f), 1e-3f);
            Assert.AreEqual(0f, ScaleCalculator.CompressedAuToMeters(0f, 0.5f), 1e-6f);
            Assert.Throws<ArgumentOutOfRangeException>(() => ScaleCalculator.CompressedAuToMeters(-1f, 0.5f));
        }

        [Test]
        public void CalculatePosition_RejectsVerticalDirection()
        {
            Assert.Throws<ArgumentException>(() => ScaleCalculator.CalculatePosition(Vector3.zero, Vector3.up, 1f));
        }
    }

    public sealed class PlanetDataAndScaleTests
    {
        private static readonly string[] Order =
            { "sun", "mercury", "venus", "earth", "mars", "jupiter", "saturn", "uranus", "neptune" };

        // NASA Planetary Fact Sheet (bán trục lớn, AU) — cùng nguồn với docs/hoang/planet-data.md.
        private static readonly float[] ExpectedAu =
            { 0f, 0.387f, 0.723f, 1f, 1.524f, 5.203f, 9.537f, 19.191f, 30.069f };

        private static PlanetData Load(string id) =>
            AssetDatabase.LoadAssetAtPath<PlanetData>($"Assets/Data/Planets/{id}.asset");

        [Test]
        public void NineBodies_ExistWithCorrectAuInOrder()
        {
            var previous = -1f;
            for (var i = 0; i < Order.Length; i++)
            {
                var data = Load(Order[i]);
                Assert.IsNotNull(data, $"Thiếu PlanetData: {Order[i]}");
                Assert.AreEqual(ExpectedAu[i], data.DistanceFromSunAu, 0.002f, Order[i]);
                Assert.Greater(data.DistanceFromSunAu, previous, $"Sai thứ tự: {Order[i]}");
                previous = data.DistanceFromSunAu;
            }
        }

        [Test]
        public void Scale_DistancesUseMetresPerAu()
        {
            var scale = AssetDatabase.LoadAssetAtPath<SolarSystemScale>("Assets/Data/SolarSystemScale.asset");
            Assert.IsNotNull(scale);
            Assert.AreEqual(1f, scale.MetresPerAU, 1e-6f, "Thống nhất v0.4: 1 m = 1 AU.");
            Assert.AreEqual(1f, scale.DistanceMetres(Load("earth")), 1e-3f);
            Assert.AreEqual(5.203f, scale.DistanceMetres(Load("jupiter")), 1e-3f);
            Assert.AreEqual(30.069f, scale.DistanceMetres(Load("neptune")), 1e-3f);
        }

        [Test]
        public void Scale_SizesKeepRelativeOrderAndMinimum()
        {
            var scale = AssetDatabase.LoadAssetAtPath<SolarSystemScale>("Assets/Data/SolarSystemScale.asset");
            Assert.AreEqual(0.08f, scale.DiameterMetres(Load("earth")), 1e-4f);
            Assert.Greater(scale.DiameterMetres(Load("jupiter")), scale.DiameterMetres(Load("saturn")));
            Assert.Greater(scale.DiameterMetres(Load("saturn")), scale.DiameterMetres(Load("uranus")));
            Assert.Greater(scale.DiameterMetres(Load("earth")), scale.DiameterMetres(Load("mars")));
            for (var i = 1; i < Order.Length; i++)
            {
                Assert.GreaterOrEqual(scale.DiameterMetres(Load(Order[i])), scale.MinimumPlanetDiameterMetres - 1e-6f);
            }
        }

        [Test]
        public void Scale_SunAndMercuryFitInsideMercuryOrbit()
        {
            var scale = AssetDatabase.LoadAssetAtPath<SolarSystemScale>("Assets/Data/SolarSystemScale.asset");
            var mercury = Load("mercury");
            var sunRadius = scale.DiameterMetres(Load("sun")) * 0.5f;
            var mercuryRadius = scale.DiameterMetres(mercury) * 0.5f;
            Assert.Less(sunRadius + mercuryRadius, scale.DistanceMetres(mercury),
                "Mặt Trời và Sao Thủy không được chạm nhau.");
        }
    }

    public sealed class RoomScaleTests
    {
        private static readonly string[] Planets =
            { "mercury", "venus", "earth", "mars", "jupiter", "saturn", "uranus", "neptune" };

        private static PlanetData Load(string id) =>
            AssetDatabase.LoadAssetAtPath<PlanetData>($"Assets/Data/Planets/{id}.asset");

        private static SolarSystemScale Room =>
            AssetDatabase.LoadAssetAtPath<SolarSystemScale>("Assets/Data/SolarSystemScale_Room.asset");

        private static SolarSystemScale Walk =>
            AssetDatabase.LoadAssetAtPath<SolarSystemScale>("Assets/Data/SolarSystemScale.asset");

        [Test]
        public void Modes_AreConfigured()
        {
            Assert.IsNotNull(Room, "Thiếu thang Trong phòng.");
            Assert.IsFalse(Room.IsTrueToScale);
            Assert.AreEqual(SolarDistanceMode.NormalizedSqrt, Room.DistanceMode);
            Assert.IsTrue(Walk.IsTrueToScale);
            Assert.AreEqual(SolarDistanceMode.Linear, Walk.DistanceMode);
        }

        [Test]
        public void Room_UsesConfiguredFivePointFiveMetreOrbit()
        {
            Assert.AreEqual(5.5f, Room.DistanceMetres(Load("neptune")), 1e-4f);
            Assert.That(Room.DistanceMetres(Load("earth")), Is.InRange(0.8f, 0.9f));
            var previous = 0f;
            foreach (var id in Planets)
            {
                var distance = Room.DistanceMetres(Load(id));
                Assert.Greater(distance, previous, $"Sai thứ tự: {id}");
                previous = distance;
            }
        }

        [Test]
        public void Room_BodiesDoNotTouch()
        {
            var sunRadius = Room.DiameterMetres(Load("sun")) * 0.5f;
            Assert.Less(sunRadius + Room.DiameterMetres(Load("mercury")) * 0.5f, Room.DistanceMetres(Load("mercury")),
                "Mặt Trời chạm Sao Thủy.");
            for (var i = 0; i + 1 < Planets.Length; i++)
            {
                var a = Load(Planets[i]);
                var b = Load(Planets[i + 1]);
                // Vành Sao Thổ rộng 2,35 lần bán kính hành tinh.
                var extentA = Room.DiameterMetres(a) * 0.5f * (a.Id == "saturn" ? 2.35f : 1f);
                var extentB = Room.DiameterMetres(b) * 0.5f * (b.Id == "saturn" ? 2.35f : 1f);
                var gap = Room.DistanceMetres(b) - Room.DistanceMetres(a);
                Assert.Less(extentA + extentB, gap, $"{a.Id} chạm {b.Id}");
            }
        }

        [Test]
        public void Room_PositionMatchesDistance()
        {
            var earth = Load("earth");
            var position = Room.CalculatePosition(Vector3.zero, new Vector3(1f, 0f, 1f), earth);
            Assert.AreEqual(Room.DistanceMetres(earth), position.magnitude, 1e-4f);
            Assert.AreEqual(0f, position.y, 1e-6f);
        }

        [Test]
        public void Room_UsesSmallerArrivalRadiiAndNoSeparateAnchors()
        {
            Assert.Less(Room.ArrivalRadiusMinMetres, Walk.ArrivalRadiusMinMetres);
            Assert.Greater(Room.IndividualAnchorMinMetres, Room.DistanceMetres(Load("neptune")),
                "Chế độ trong phòng không tạo anchor riêng (để quay quỹ đạo được).");
            Assert.LessOrEqual(Walk.IndividualAnchorMinMetres, Walk.DistanceMetres(Load("jupiter")));
        }

        [Test]
        public void PlanetData_HasExtraFacts()
        {
            foreach (var id in new[] { "sun", "mercury", "venus", "earth", "mars", "jupiter", "saturn", "uranus", "neptune" })
            {
                var data = Load(id);
                Assert.Greater(data.SurfaceGravity, 0f, id);
                Assert.IsFalse(string.IsNullOrWhiteSpace(data.FunFact), id);
            }

            Assert.AreEqual(9.8f, Load("earth").SurfaceGravity, 0.05f);
            Assert.AreEqual(464f, Load("venus").MeanTemperatureC, 1f);
        }
    }

    public sealed class QualitySettingsTests
    {
        [Test]
        public void MobilePipeline_RendersAtFullResolutionWithMsaa()
        {
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
            Assert.IsNotNull(pipeline);
            Assert.AreEqual(1f, pipeline.renderScale, 1e-4f);
            Assert.AreEqual(4, pipeline.msaaSampleCount);
        }

        [Test]
        public void PlanetTextures_Use2kAstc4x4OnAndroid()
        {
            foreach (var file in new[] { "earth.jpg", "jupiter.jpg", "sun.jpg" })
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath($"Assets/Art/Textures/Planets/{file}");
                Assert.IsNotNull(importer, file);
                var android = importer.GetPlatformTextureSettings("Android");
                Assert.IsTrue(android.overridden, file);
                Assert.AreEqual(2048, android.maxTextureSize, file);
                Assert.AreEqual(TextureImporterFormat.ASTC_4x4, android.format, file);
            }
        }

        [Test]
        public void PlanetPrefabs_UseFineSphereMesh()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Planets/earth.prefab");
            var mesh = prefab.transform.Find("Tilt/Body").GetComponent<MeshFilter>().sharedMesh;
            Assert.GreaterOrEqual(mesh.vertexCount, 4000, "Cầu phải mịn hơn sphere mặc định (515 đỉnh).");
            Assert.AreEqual(1f, mesh.bounds.size.x, 1e-3f);
        }
    }

    public sealed class GeoMathTests
    {
        [Test]
        public void Haversine_OneThousandthDegreeLatitude_IsAbout111Metres()
        {
            Assert.AreEqual(111.19, GeoMath.HaversineMetres(21.0, 105.8, 21.001, 105.8), 0.1);
        }

        [Test]
        public void Haversine_LongitudeShrinksWithLatitude()
        {
            var atEquator = GeoMath.HaversineMetres(0, 0, 0, 0.001);
            var atHanoi = GeoMath.HaversineMetres(21.0, 105.8, 21.0, 105.801);
            Assert.AreEqual(atEquator * Math.Cos(21.0 * Math.PI / 180.0), atHanoi, 0.05);
        }

        [Test]
        public void Haversine_SamePoint_IsZero()
        {
            Assert.AreEqual(0.0, GeoMath.HaversineMetres(10.77, 106.7, 10.77, 106.7), 1e-9);
        }

        [Test]
        public void HorizontalDistance_IgnoresHeight()
        {
            Assert.AreEqual(5f, GeoMath.HorizontalDistance(new Vector3(0, 1.4f, 0), new Vector3(3, 0, 4)), 1e-5f);
        }

        [Test]
        public void DriftThreshold_UsesFloorOrTwiceAccuracy()
        {
            Assert.AreEqual(8f, GeoMath.DriftThresholdMetres(3f), 1e-6f);
            Assert.AreEqual(20f, GeoMath.DriftThresholdMetres(10f), 1e-6f);
            Assert.AreEqual(8f, GeoMath.DriftThresholdMetres(float.NaN), 1e-6f);
            Assert.AreEqual(8f, GeoMath.DriftThresholdMetres(-1f), 1e-6f);
        }
    }

    public sealed class RuntimeStateRegressionTests
    {
        [Test]
        public void LocationFix_IsValidOnlyWhileServiceIsRunning()
        {
            Assert.IsTrue(LocationServiceController.HasUsableFix(
                LocationServiceStatus.Running, true, 123d));
            Assert.IsFalse(LocationServiceController.HasUsableFix(
                LocationServiceStatus.Stopped, true, 123d));
            Assert.IsFalse(LocationServiceController.HasUsableFix(
                LocationServiceStatus.Initializing, true, 123d));
            Assert.IsFalse(LocationServiceController.HasUsableFix(
                LocationServiceStatus.Running, false, 123d));
            Assert.IsFalse(LocationServiceController.HasUsableFix(
                LocationServiceStatus.Running, true, 0d));
        }

        [Test]
        public void CameraConfiguration_PrefersTargetFpsBeforeResolution()
        {
            var exact60At1080p = ApplicationManager.CameraConfigurationScore(1920, 1080, 60, 60);
            var high120At720p = ApplicationManager.CameraConfigurationScore(1280, 720, 120, 60);
            Assert.Less(exact60At1080p, high120At720p,
                "Camera 60 fps phải được ưu tiên hơn 120 fps khi target của app là 60 fps.");
        }
    }

    public sealed class PlaneDetectionGuidanceTests
    {
        [Test]
        public void HorizontalSurfaceFilter_AcceptsFloorAndRejectsWallOrCeiling()
        {
            Assert.IsTrue(ARPlacementManager.IsHorizontalSurface(Vector3.up));
            Assert.IsTrue(ARPlacementManager.IsHorizontalSurface(new Vector3(0.2f, 1f, 0.1f)));
            Assert.IsFalse(ARPlacementManager.IsHorizontalSurface(Vector3.forward));
            Assert.IsFalse(ARPlacementManager.IsHorizontalSurface(Vector3.down));
            Assert.IsFalse(ARPlacementManager.IsHorizontalSurface(Vector3.zero));
        }

        [Test]
        public void ScanGuidance_ProgressesFromMotionToEnvironmentHints()
        {
            StringAssert.Contains("Hướng camera xuống", ARPlacementManager.GetScanGuidance(0f));
            StringAssert.Contains("0,5–1,5 m", ARPlacementManager.GetScanGuidance(6f));
            StringAssert.Contains("bề mặt có hoa văn", ARPlacementManager.GetScanGuidance(15f));
            StringAssert.Contains(
                "Chạm vào giữa màn hình",
                ARPlacementManager.GetScanGuidance(15f, estimatedSurfaceReady: true));
        }
    }

    public sealed class DistanceTrackerTests
    {
        private static List<Vector3> PlanetPositions(float metresPerAu = 1f)
        {
            float[] au = { 0.387f, 0.723f, 1f, 1.524f, 5.203f, 9.537f, 19.191f, 30.069f };
            var list = new List<Vector3>();
            foreach (var a in au) list.Add(new Vector3(0f, 0f, a * metresPerAu));
            return list;
        }

        [Test]
        public void ArrivalRadii_AreHalfGapClamped()
        {
            var radii = new List<float>();
            DistanceTracker.ComputeArrivalRadii(PlanetPositions(), 0.15f, 0.6f, radii);
            Assert.AreEqual(8, radii.Count);
            Assert.AreEqual(0.168f, radii[0], 1e-3f, "Sao Thủy: nửa khoảng cách tới Sao Kim.");
            Assert.AreEqual(0.15f, radii[2], 1e-6f, "Trái Đất: nửa khe 0,139 m bị nâng lên min.");
            Assert.AreEqual(0.262f, radii[3], 1e-3f, "Sao Hỏa: nửa khoảng cách tới Trái Đất.");
            Assert.AreEqual(0.6f, radii[7], 1e-6f, "Hành tinh ngoài bị kẹp ở max.");
            for (var i = 0; i < radii.Count; i++)
            {
                Assert.That(radii[i], Is.InRange(0.15f, 0.6f));
            }
        }

        [Test]
        public void ArrivalRadii_DoNotOverlap()
        {
            var positions = PlanetPositions();
            var radii = new List<float>();
            DistanceTracker.ComputeArrivalRadii(positions, 0.15f, 0.6f, radii);
            for (var i = 0; i + 1 < positions.Count; i++)
            {
                var gap = GeoMath.HorizontalDistance(positions[i], positions[i + 1]);
                // Chỉ được chồng nhau khi cả hai bị nâng lên bán kính tối thiểu (Sao Kim – Trái Đất).
                Assert.LessOrEqual(radii[i] + radii[i + 1], Mathf.Max(gap, 2f * 0.15f) + 1e-4f,
                    $"Vùng tới của thiên thể {i} và {i + 1} chồng nhau.");
            }
        }

        [Test]
        public void FindReachedBody_PicksBodyUnderCamera()
        {
            var positions = PlanetPositions();
            var radii = new List<float>();
            DistanceTracker.ComputeArrivalRadii(positions, 0.15f, 0.6f, radii);

            // Đứng cầm máy cao 1,4 m ngay trên Sao Mộc: chiều cao không ảnh hưởng.
            Assert.AreEqual(4, DistanceTracker.FindReachedBody(positions, radii, new Vector3(0.2f, 1.4f, 5.2f)));
            Assert.AreEqual(2, DistanceTracker.FindReachedBody(positions, radii, new Vector3(0f, 1.3f, 1.02f)));
            Assert.AreEqual(-1, DistanceTracker.FindReachedBody(positions, radii, new Vector3(0f, 1.3f, 3f)));
            Assert.AreEqual(-1, DistanceTracker.FindReachedBody(positions, radii, new Vector3(2f, 1.3f, 30f)));
        }

        [Test]
        public void IsDrifted_ComparesAgainstThreshold()
        {
            Assert.IsFalse(DistanceTracker.IsDrifted(20f, 24f, 8f));
            Assert.IsTrue(DistanceTracker.IsDrifted(20f, 30f, 8f));
            Assert.IsTrue(DistanceTracker.IsDrifted(30f, 5f, 8f));
        }
    }

    public sealed class SafeAreaTests
    {
        [Test]
        public void MapIntoSafeArea_FullScreenMapsToSafeRect()
        {
            var safeMin = new Vector2(0f, 0.05f);
            var safeMax = new Vector2(1f, 0.95f);
            Assert.AreEqual(safeMin, SafeAreaFitter.MapIntoSafeArea(Vector2.zero, safeMin, safeMax));
            Assert.AreEqual(safeMax, SafeAreaFitter.MapIntoSafeArea(Vector2.one, safeMin, safeMax));
            var mid = SafeAreaFitter.MapIntoSafeArea(new Vector2(0.5f, 0.5f), safeMin, safeMax);
            Assert.AreEqual(0.5f, mid.y, 1e-6f);
        }
    }

    public sealed class QuizDataTests
    {
        [Serializable] private sealed class Collection { public Question[] questions; }

        [Serializable]
        private sealed class Question
        {
            public string prompt;
            public string[] options;
            public int correctIndex;
            public string explanation;
        }

        [Test]
        public void Quiz_HasFiveToEightValidQuestions()
        {
            var asset = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Data/quiz.vi.json");
            Assert.IsNotNull(asset, "Thiếu Assets/Data/quiz.vi.json");
            var data = JsonUtility.FromJson<Collection>(asset.text);
            Assert.IsNotNull(data?.questions);
            Assert.That(data.questions.Length, Is.InRange(5, 8), "Đặc tả tính năng tùy chọn: quiz 5–8 câu.");
            foreach (var q in data.questions)
            {
                Assert.IsFalse(string.IsNullOrWhiteSpace(q.prompt));
                Assert.IsNotNull(q.options);
                Assert.That(q.options.Length, Is.InRange(2, 3), q.prompt);
                Assert.That(q.correctIndex, Is.InRange(0, q.options.Length - 1), q.prompt);
                Assert.IsFalse(string.IsNullOrWhiteSpace(q.explanation), q.prompt);
            }
        }

        [Test]
        public void Quiz_AfterLastQuestion_RestartsFromBeginning()
        {
            var asset = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Data/quiz.vi.json");
            var data = JsonUtility.FromJson<Collection>(asset.text);
            var root = new GameObject("Quiz restart test");
            root.SetActive(false);

            try
            {
                var controller = root.AddComponent<QuizController>();
                var question = CreateText("Question", root.transform);
                var feedback = CreateText("Feedback", root.transform);
                var counter = CreateText("Counter", root.transform);
                var buttons = new[]
                {
                    CreateButton("Option 1", root.transform),
                    CreateButton("Option 2", root.transform),
                    CreateButton("Option 3", root.transform),
                };
                var next = CreateButton("Next", root.transform);

                controller.Configure(asset, question, feedback, counter, buttons, next, null, Color.gray);
                root.SetActive(true);
                controller.RestartQuiz();

                var nextMethod = typeof(QuizController).GetMethod(
                    "Next", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                Assert.IsNotNull(nextMethod);

                for (var i = 0; i < data.questions.Length; i++)
                {
                    controller.Choose(data.questions[i].correctIndex);
                    if (i < data.questions.Length - 1)
                    {
                        nextMethod.Invoke(controller, null);
                    }
                }

                Assert.AreEqual("LÀM LẠI TỪ ĐẦU", next.GetComponentInChildren<Text>().text);
                StringAssert.Contains("PHẢN TƯ VỀ TỈ LỆ", feedback.text);
                nextMethod.Invoke(controller, null);

                Assert.AreEqual(data.questions[0].prompt, question.text);
                Assert.AreEqual($"Câu 1/{data.questions.Length}  ·  Đúng 0", counter.text);
                Assert.AreEqual(string.Empty, feedback.text);
                Assert.IsFalse(next.gameObject.activeSelf);
                foreach (var button in buttons)
                {
                    Assert.IsTrue(button.interactable);
                    Assert.AreEqual(Color.gray, ((Image)button.targetGraphic).color);
                }
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        private static Text CreateText(string name, Transform parent)
        {
            var gameObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            gameObject.transform.SetParent(parent, false);
            return gameObject.GetComponent<Text>();
        }

        private static Button CreateButton(string name, Transform parent)
        {
            var gameObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            gameObject.transform.SetParent(parent, false);
            var button = gameObject.GetComponent<Button>();
            button.targetGraphic = gameObject.GetComponent<Image>();
            CreateText("Label", gameObject.transform);
            return button;
        }
    }

    public sealed class PlatformConfigurationTests
    {
        [Test]
        public void Ios_HasArKitLoaderAndRequiredPrivacySettings()
        {
            var settings = XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.iOS);
            Assert.IsNotNull(settings, "Thiếu XR settings cho iOS.");
            Assert.IsNotNull(settings.Manager, "Thiếu XR manager cho iOS.");
            Assert.IsTrue(System.Linq.Enumerable.Any(settings.Manager.activeLoaders,
                loader => loader != null && loader.GetType().FullName == "UnityEngine.XR.ARKit.ARKitLoader"),
                "ARKit loader chưa được bật cho iOS.");
            Assert.AreEqual("com.solarsystemar.app", PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.iOS));
            Assert.AreEqual("Solar System at Scale", PlayerSettings.productName);
            Assert.IsFalse(string.IsNullOrWhiteSpace(PlayerSettings.iOS.cameraUsageDescription));
            Assert.IsFalse(string.IsNullOrWhiteSpace(PlayerSettings.iOS.locationUsageDescription));
            StringAssert.Contains("iOSRequireARKit: 1",
                System.IO.File.ReadAllText("ProjectSettings/ProjectSettings.asset"));
        }
    }

    public sealed class ArPlacementSceneTests
    {
        private const string ScenePath = "Assets/Scenes/ARPlacement.unity";
        private Scene scene;

        [OneTimeSetUp]
        public void Open()
        {
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
        }

        [OneTimeTearDown]
        public void Close()
        {
            if (scene.IsValid()) EditorSceneManager.CloseScene(scene, true);
        }

        private T Find<T>() where T : Component
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                var found = root.GetComponentInChildren<T>(true);
                if (found != null) return found;
            }

            return null;
        }

        private static void AssertReference(Component component, string field)
        {
            var property = new SerializedObject(component).FindProperty(field);
            Assert.IsNotNull(property, $"{component.GetType().Name} không có trường {field}");
            Assert.IsNotNull(property.objectReferenceValue, $"{component.GetType().Name}.{field} chưa được gán");
        }

        [Test]
        public void Scene_IsFirstEnabledBuildScene()
        {
            Assert.IsTrue(scene.IsValid());
            Assert.Greater(EditorBuildSettings.scenes.Length, 0);
            Assert.AreEqual(ScenePath, EditorBuildSettings.scenes[0].path);
        }

        [Test]
        public void DistanceTracker_IsWired()
        {
            var tracker = Find<DistanceTracker>();
            Assert.IsNotNull(tracker, "Scene AR chưa có DistanceTracker.");
            foreach (var field in new[] { "solarSystem", "selector", "discovery", "location", "viewCamera" })
            {
                AssertReference(tracker, field);
            }

            AssertReference(Find<ARStatusView>(), "distanceTracker");
            AssertReference(Find<LocationDiagnosticsView>(), "distanceTracker");
        }

        [Test]
        public void InfoPanel_HasGuideButtonAndArrowIndicator()
        {
            AssertReference(Find<PlanetInfoPanel>(), "guideButton");
            Assert.IsNotNull(Find<ArrowIndicator>());
            Assert.IsNotNull(Find<PlanetRotationController>());
        }

        [Test]
        public void UiBlocks_UseSafeArea()
        {
            var count = 0;
            foreach (var root in scene.GetRootGameObjects())
            {
                count += root.GetComponentsInChildren<SafeAreaFitter>(true).Length;
            }

            Assert.GreaterOrEqual(count, 3, "HUD, bảng thông tin và thẻ quiz cần SafeAreaFitter.");
        }

        [Test]
        public void ScaleModeSelector_IsWired()
        {
            var selector = Find<ScaleModeSelector>();
            Assert.IsNotNull(selector, "Menu chưa có nút chọn chế độ.");
            foreach (var field in new[] { "solarSystem", "infoPanel", "roomScale", "walkScale", "toggleButton", "label" })
            {
                AssertReference(selector, field);
            }
        }

        [Test]
        public void Tracking_HorizontalPlanesAndDepthOcclusion()
        {
            var planes = Find<ARPlaneManager>();
            Assert.IsNotNull(planes);
            Assert.AreEqual(PlaneDetectionMode.Horizontal, planes.requestedDetectionMode);
            var occlusion = Find<AROcclusionManager>();
            Assert.IsNotNull(occlusion, "Thiếu AROcclusionManager trên camera.");
            Assert.AreEqual(EnvironmentDepthMode.Fastest, occlusion.requestedEnvironmentDepthMode);
            var placement = Find<ARPlacementManager>();
            AssertReference(placement, "m_OcclusionManager");
            var depthMode = new SerializedObject(placement).FindProperty("m_DepthModeAfterPlacement");
            Assert.IsNotNull(depthMode);
            Assert.AreEqual((int)EnvironmentDepthMode.Fastest, depthMode.intValue);
        }

        [Test]
        public void LocationService_DoesNotRequestOnStart()
        {
            var location = Find<LocationServiceController>();
            Assert.IsNotNull(location);
            var property = new SerializedObject(location).FindProperty("m_RequestOnStart");
            Assert.IsNotNull(property);
            Assert.IsFalse(property.boolValue, "Chỉ xin quyền vị trí khi đặt Mặt Trời hoặc mở bảng GPS.");
        }
    }
}
