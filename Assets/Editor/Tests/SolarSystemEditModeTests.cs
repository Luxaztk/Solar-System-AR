using System;
using System.Collections.Generic;
using NUnit.Framework;
using SolarSystemAR.AR;
using SolarSystemAR.Core;
using SolarSystemAR.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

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
