using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using Unity.XR.CoreUtils;
using SolarSystemAR.AR;
using SolarSystemAR.Core;
using SolarSystemAR.UI;

namespace SolarSystemAR.Editor
{
    /// <summary>
    /// Creates the plane-detection scene and its visualization prefab from the
    /// validated AR camera scene. The setup is idempotent and can also be run
    /// manually from the Solar System AR menu.
    /// </summary>
    internal static class ARPlacementSceneSetup
    {
        private const string CameraScenePath = "Assets/Scenes/ARCameraTest.unity";
        private const string PlacementScenePath = "Assets/Scenes/ARPlacement.unity";
        private const string PlanePrefabPath = "Assets/Prefabs/ARPlaneVisualizer.prefab";
        private const string MobileRendererPath = "Assets/Settings/Mobile_Renderer.asset";
        private const string AndroidVersionName = "0.4.0";
        private const int AndroidVersionCode = 7;
        private const string AndroidBuildPath =
            "Builds/Android/Solar-System-AR-v0.4.apk";
        private const string UiRootName = "Solar UI";
        private const string InteractionName = "Planet Interaction";
        private const string LocationName = "Location Service";
        private const string AndroidApplicationIdentifier = "com.solarsystemar.app";
        private const string DebugPlaneMaterialPath =
            "Packages/com.unity.xr.arfoundation/Assets/Materials/DebugPlane.mat";

        [InitializeOnLoadMethod]
        private static void ScheduleFirstRun()
        {
            EditorApplication.delayCall += SetupWhenReady;
        }

        private static void SetupWhenReady()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += SetupWhenReady;
                return;
            }

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(PlacementScenePath) == null)
            {
                CreateOrUpdatePlacementScene();
            }
        }

        [MenuItem("Solar System AR/Setup AR Placement Scene")]
        public static void CreateOrUpdatePlacementScene()
        {
            var cameraScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(CameraScenePath);
            if (cameraScene == null)
            {
                Debug.LogError($"[SolarSystemAR] Missing source scene: {CameraScenePath}");
                return;
            }

            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(PlacementScenePath) == null &&
                !AssetDatabase.CopyAsset(CameraScenePath, PlacementScenePath))
            {
                Debug.LogError($"[SolarSystemAR] Could not create scene: {PlacementScenePath}");
                return;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.OpenScene(PlacementScenePath, OpenSceneMode.Single);
            var xrOrigin = Object.FindAnyObjectByType<XROrigin>();
            if (xrOrigin == null)
            {
                Debug.LogError("[SolarSystemAR] ARPlacement scene has no XR Origin.");
                return;
            }

            var content = HoangContentSetup.LoadOrGenerateContent();

            var planeManager = GetOrAddComponent<ARPlaneManager>(xrOrigin.gameObject);
            GetOrAddComponent<ARRaycastManager>(xrOrigin.gameObject);
            var anchorManager = GetOrAddComponent<ARAnchorManager>(xrOrigin.gameObject);
            var placementManager = GetOrAddComponent<ARPlacementManager>(xrOrigin.gameObject);
            var applicationManager = GetOrAddComponent<ApplicationManager>(xrOrigin.gameObject);
            planeManager.requestedDetectionMode =
                PlaneDetectionMode.Horizontal | PlaneDetectionMode.Vertical;
            planeManager.planePrefab = CreateOrLoadPlanePrefab();
            // Mặt Trời thật (texture, đúng thang SolarSystemScale) thay cho placeholder.
            placementManager.SunPrefab = content.Prefabs[0];

            // 8 hành tinh: vị trí tính bằng ScaleCalculator khi Mặt Trời được đặt.
            var planets = new GameObject[content.Prefabs.Length - 1];
            System.Array.Copy(content.Prefabs, 1, planets, 0, planets.Length);
            var solarSystem = GetOrAddComponent<SolarSystemManager>(xrOrigin.gameObject);
            solarSystem.Configure(placementManager, content.Scale, planets, xrOrigin.Camera, anchorManager);

            BuildSceneUi(xrOrigin, placementManager, applicationManager, solarSystem, content);

            EditorUtility.SetDirty(xrOrigin.gameObject);
            EditorUtility.SetDirty(planeManager);
            EditorUtility.SetDirty(placementManager);
            EditorUtility.SetDirty(applicationManager);
            EditorUtility.SetDirty(solarSystem);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            UpdateBuildScenes();
            AssetDatabase.SaveAssets();
            Debug.Log("[SolarSystemAR] AR placement scene configured successfully.");
        }

        /// <summary>
        /// Dựng lại toàn bộ UI Canvas của scene AR (idempotent): menu, hướng dẫn, HUD,
        /// trạng thái AR + nút Đặt lại, bảng thông tin, quiz và bảng GPS.
        /// </summary>
        private static void BuildSceneUi(XROrigin xrOrigin, ARPlacementManager placementManager,
            ApplicationManager applicationManager, SolarSystemManager solarSystem,
            HoangContentSetup.Content content)
        {
            foreach (var name in new[] { UiRootName, InteractionName, LocationName })
            {
                var old = GameObject.Find(name);
                if (old != null) Object.DestroyImmediate(old);
            }

            SolarUiKit.EnsureEventSystem();
            var canvas = SolarUiKit.CreateCanvas(UiRootName, null);
            var ui = SolarUiKit.BuildAppUi(canvas.transform, content.Scale, content.Data.Length, arMode: true);

            ui.Hud.AddComponent<ARStatusView>().Configure(
                placementManager, ui.StatusText, ui.ResetButton, applicationManager);

            ui.Hud.AddComponent<ArrowIndicator>().Configure(
                solarSystem, ui.Discovery, ui.InfoPanel, xrOrigin.Camera,
                ui.NavigationRoot, ui.NavigationArrow, ui.NavigationLabel, ui.NavigationButton);

            var interaction = new GameObject(InteractionName);
            var selector = interaction.AddComponent<PlanetPreviewSelector>();
            selector.Configure(xrOrigin.Camera, ui.InfoPanel, ui.Discovery);

            ui.Hud.AddComponent<PlanetRotationController>()
                .Configure(ui.RotationButton, ui.RotationButtonLabel, selector, ui.InfoPanel);

            var location = new GameObject(LocationName).AddComponent<LocationServiceController>();
            var gpsPanel = SolarUiKit.CreateGpsPanel(ui.Hud.transform, out var gpsBody, out var gpsRetry, out var gpsClose);
            ui.Hud.AddComponent<LocationDiagnosticsView>()
                .Configure(location, gpsPanel, gpsBody, ui.GpsButton, gpsRetry, gpsClose);

            CaptureArHudPreview(canvas, xrOrigin.Camera, ui, gpsPanel);

            ui.MainMenu.SetActive(true);
            ui.Tutorial.SetActive(false);
            ui.Hud.SetActive(false);
            ui.Quiz.SetActive(false);
            ui.InfoPanel.Hide();
            ui.ResetButton.gameObject.SetActive(false);
        }

        /// <summary>Chụp HUD của scene AR (nền đen thay cho camera) để kiểm tra bố cục.</summary>
        private static void CaptureArHudPreview(Canvas canvas, Camera camera, SolarUiKit.AppUi ui, GameObject gpsPanel)
        {
            if (Application.isBatchMode == false && !EditorUtility.DisplayDialog(
                    "Solar System AR", "Chụp ảnh preview HUD của scene AR vào docs/hoang/screenshots?", "Chụp", "Bỏ qua"))
            {
                return;
            }

            var previousFlags = camera.clearFlags;
            var previousColor = camera.backgroundColor;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.16f, 0.18f, 0.2f);
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;

            ui.MainMenu.SetActive(false);
            ui.Hud.SetActive(true);
            ui.StatusText.text = "Đã đặt Mặt Trời. Đi dọc theo hướng các hành tinh và chạm để xem thông tin.";
            ui.ResetButton.gameObject.SetActive(true);
            ui.Discovery.PreviewCount(2);
            HoangContentSetup.Capture(camera, "docs/hoang/screenshots/ui-5-ar-hud.png");
            gpsPanel.SetActive(true);
            HoangContentSetup.Capture(camera, "docs/hoang/screenshots/ui-6-ar-gps.png");
            gpsPanel.SetActive(false);
            ui.Discovery.PreviewCount(0);

            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.worldCamera = null;
            camera.clearFlags = previousFlags;
            camera.backgroundColor = previousColor;
        }

        [MenuItem("Solar System AR/Configure AR Renderer")]
        public static void ConfigureARRenderer()
        {
            var rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(MobileRendererPath);
            if (rendererData == null)
            {
                throw new FileNotFoundException("Mobile renderer asset was not found.", MobileRendererPath);
            }

            EnsureRendererFeature<ARBackgroundRendererFeature>(rendererData);
            EnsureRendererFeature<ARCommandBufferSupportRendererFeature>(rendererData);
            EditorUtility.SetDirty(rendererData);
            AssetDatabase.SaveAssets();
            Debug.Log("[SolarSystemAR] AR background renderer features configured on Mobile_Renderer.");
        }

        [MenuItem("Solar System AR/Use OpenGLES3 for Android")]
        public static void ConfigureOpenGLES3ForAndroid()
        {
            PlayerSettings.SetGraphicsAPIs(
                BuildTarget.Android,
                new[] { GraphicsDeviceType.OpenGLES3 });
            AssetDatabase.SaveAssets();
            Debug.Log("[SolarSystemAR] Android Graphics API set to OpenGLES3 only.");
        }

        [MenuItem("Solar System AR/Build Android MVP v0.4")]
        public static void BuildAndroidTestApk()
        {
            CreateOrUpdatePlacementScene();
            ConfigureARRenderer();
            ConfigureOpenGLES3ForAndroid();
            PlayerSettings.SetApplicationIdentifier(
                NamedBuildTarget.Android,
                AndroidApplicationIdentifier);
            PlayerSettings.bundleVersion = AndroidVersionName;
            PlayerSettings.Android.bundleVersionCode =
                Mathf.Max(PlayerSettings.Android.bundleVersionCode, AndroidVersionCode);

            var buildDirectory = Path.GetDirectoryName(AndroidBuildPath);
            if (!string.IsNullOrEmpty(buildDirectory))
            {
                Directory.CreateDirectory(buildDirectory);
            }

            var enabledScenes = System.Array.FindAll(
                EditorBuildSettings.scenes,
                scene => scene.enabled);
            var scenePaths = System.Array.ConvertAll(enabledScenes, scene => scene.path);
            var buildOptions = new BuildPlayerOptions
            {
                scenes = scenePaths,
                locationPathName = AndroidBuildPath,
                target = BuildTarget.Android,
                options = BuildOptions.None,
            };

            var report = BuildPipeline.BuildPlayer(buildOptions);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new BuildFailedException(
                    $"Android build failed with result {report.summary.result}.");
            }

            Debug.Log($"[SolarSystemAR] Android test APK built: {AndroidBuildPath}");
        }

        private static void EnsureRendererFeature<T>(UniversalRendererData rendererData)
            where T : ScriptableRendererFeature
        {
            foreach (var rendererFeature in rendererData.rendererFeatures)
            {
                if (rendererFeature is T)
                {
                    rendererFeature.SetActive(true);
                    EditorUtility.SetDirty(rendererFeature);
                    return;
                }
            }

            var feature = ScriptableObject.CreateInstance<T>();
            feature.name = typeof(T).Name;
            feature.SetActive(true);
            AssetDatabase.AddObjectToAsset(feature, rendererData);
            rendererData.rendererFeatures.Add(feature);
            EditorUtility.SetDirty(feature);
        }

        private static GameObject CreateOrLoadPlanePrefab()
        {
            var existingPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlanePrefabPath);
            if (existingPrefab != null)
            {
                return existingPrefab;
            }

            var planeObject = new GameObject(
                "AR Plane Visualizer",
                typeof(ARPlaneMeshVisualizer),
                typeof(MeshFilter),
                typeof(MeshRenderer),
                typeof(LineRenderer));

            var meshRenderer = planeObject.GetComponent<MeshRenderer>();
            meshRenderer.sharedMaterial =
                AssetDatabase.LoadAssetAtPath<Material>(DebugPlaneMaterialPath);

            var lineRenderer = planeObject.GetComponent<LineRenderer>();
            lineRenderer.sharedMaterial =
                AssetDatabase.GetBuiltinExtraResource<Material>("Default-Line.mat");
            lineRenderer.loop = true;
            lineRenderer.widthCurve = AnimationCurve.Constant(0f, 1f, 0.005f);
            lineRenderer.startColor = Color.black;
            lineRenderer.endColor = Color.black;
            lineRenderer.numCornerVertices = 4;
            lineRenderer.numCapVertices = 4;
            lineRenderer.shadowCastingMode = ShadowCastingMode.Off;
            lineRenderer.receiveShadows = false;
            lineRenderer.useWorldSpace = false;

            var prefab = PrefabUtility.SaveAsPrefabAsset(planeObject, PlanePrefabPath);
            Object.DestroyImmediate(planeObject);
            return prefab;
        }

        private static T GetOrAddComponent<T>(GameObject gameObject) where T : Component
        {
            var component = gameObject.GetComponent<T>();
            return component != null ? component : gameObject.AddComponent<T>();
        }

        private static void UpdateBuildScenes()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(PlacementScenePath, true),
                new EditorBuildSettingsScene(CameraScenePath, true),
            };
        }
    }
}
