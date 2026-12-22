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
        private const string MobilePipelinePath = "Assets/Settings/Mobile_RPAsset.asset";
        private const string BetaVersionName = "0.9.1";
        private const int BetaVersionCode = 9;
        private const string BetaBuildPath =
            "Builds/Android/Solar-System-AR-v0.9.1.apk";
        private const string ReleaseCandidateVersionName = "1.0.0-rc.1";
        private const int ReleaseCandidateVersionCode = 10;
        private const string ReleaseCandidateBuildPath =
            "Builds/Android/Solar-System-AR-v1.0.0-rc.1.apk";
        private const string FinalVersionName = "1.0.0";
        private const int FinalVersionCode = 11;
        private const string FinalBuildPath =
            "Builds/Android/Solar-System-AR-v1.0.0.apk";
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
            // Chỉ dò mặt phẳng ngang: Mặt Trời luôn đặt trên sàn/mặt bàn; bỏ dò tường giúp quét
            // nhanh hơn, đỡ tốn CPU và không đặt nhầm Mặt Trời lên tường/tủ.
            planeManager.requestedDetectionMode = PlaneDetectionMode.Horizontal;

            // Che khuất theo độ sâu: hành tinh nằm sau vật thật (bàn, ghế, người) sẽ bị che đúng.
            // Máy không hỗ trợ ARCore Depth thì ARCore tự bỏ qua.
            var occlusion = GetOrAddComponent<AROcclusionManager>(xrOrigin.Camera.gameObject);
            occlusion.requestedEnvironmentDepthMode = EnvironmentDepthMode.Fastest;
            occlusion.requestedOcclusionPreferenceMode = OcclusionPreferenceMode.PreferEnvironmentOcclusion;
            occlusion.requestedHumanStencilMode = HumanSegmentationStencilMode.Disabled;
            occlusion.requestedHumanDepthMode = HumanSegmentationDepthMode.Disabled;
            placementManager.OcclusionManager = occlusion;
            EditorUtility.SetDirty(occlusion);
            planeManager.planePrefab = CreateOrLoadPlanePrefab();
            // Mặt Trời thật (texture, đúng thang SolarSystemScale) thay cho placeholder.
            placementManager.SunPrefab = content.Prefabs[0];

            // 8 hành tinh: vị trí tính bằng ScaleCalculator khi Mặt Trời được đặt.
            var planets = new GameObject[content.Prefabs.Length - 1];
            System.Array.Copy(content.Prefabs, 1, planets, 0, planets.Length);
            var solarSystem = GetOrAddComponent<SolarSystemManager>(xrOrigin.gameObject);
            // Mặc định "Mặt bàn"; ScaleModeSelector trên menu đổi qua 3 chế độ (Mặt bàn / Trong phòng / Ngoài trời).
            solarSystem.Configure(placementManager, content.TabletopScale, planets, xrOrigin.Camera, anchorManager);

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
            var ui = SolarUiKit.BuildAppUi(canvas.transform, content.TabletopScale, content.Data.Length, arMode: true);
            ui.MainMenu.AddComponent<ScaleModeSelector>().Configure(solarSystem, ui.InfoPanel,
                content.TabletopScale, content.RoomScale, content.Scale,
                ui.ScaleModeButton, ui.ScaleModeLabel, ui.ScaleModeHint);

            var interaction = new GameObject(InteractionName);
            var selector = interaction.AddComponent<PlanetPreviewSelector>();
            selector.Configure(xrOrigin.Camera, ui.InfoPanel, ui.Discovery);

            var location = new GameObject(LocationName).AddComponent<LocationServiceController>();

            // Khoảng cách theo toạ độ AR + phát hiện khi đi tới thiên thể + đối chiếu GPS (MVP05).
            var tracker = interaction.AddComponent<DistanceTracker>();
            tracker.Configure(solarSystem, selector, ui.Discovery, location, xrOrigin.Camera);

            ui.Hud.AddComponent<ARStatusView>().Configure(
                placementManager, ui.StatusText, ui.ResetButton, applicationManager, tracker);

            ui.Hud.AddComponent<ArrowIndicator>().Configure(
                solarSystem, ui.Discovery, ui.InfoPanel, xrOrigin.Camera,
                ui.NavigationRoot, ui.NavigationArrow, ui.NavigationLabel, ui.NavigationButton);

            ui.Hud.AddComponent<PlanetRotationController>()
                .Configure(ui.RotationButton, ui.RotationButtonLabel, selector, ui.InfoPanel,
                    solarSystem, ui.GuidesButton, ui.GuidesButtonLabel);

            var gpsPanel = SolarUiKit.CreateGpsPanel(ui.Hud.transform, out var gpsBody, out var gpsRetry, out var gpsClose);
            ui.Hud.AddComponent<LocationDiagnosticsView>()
                .Configure(location, gpsPanel, gpsBody, ui.GpsButton, gpsRetry, gpsClose, tracker);

            CaptureArHudPreview(canvas, xrOrigin.Camera, ui, gpsPanel, content);

            ui.MainMenu.SetActive(true);
            ui.Tutorial.SetActive(false);
            ui.Hud.SetActive(false);
            ui.Quiz.SetActive(false);
            ui.InfoPanel.Hide();
            ui.ResetButton.gameObject.SetActive(false);
        }

        /// <summary>Chụp HUD của scene AR (nền đen thay cho camera) để kiểm tra bố cục.</summary>
        private static void CaptureArHudPreview(Canvas canvas, Camera arCamera, SolarUiKit.AppUi ui, GameObject gpsPanel,
            HoangContentSetup.Content content)
        {
            // Build/CI không được ghi đè minh chứng UI. Ảnh preview chỉ sinh khi người dùng
            // chủ động chạy setup trong Editor và xác nhận hộp thoại.
            if (Application.isBatchMode || !EditorUtility.DisplayDialog(
                    "Solar System AR", "Chụp ảnh preview HUD của scene AR vào docs/hoang/screenshots?", "Chụp", "Bỏ qua"))
            {
                return;
            }

            // Camera AR (ARCameraBackground + renderer AR) không vẽ được ở Edit mode nên ảnh v0.4
            // ra xám trơn: dùng một camera thường tạm thời, nền tối thay cho hình camera.
            var captureObject = new GameObject("HUD Capture Camera");
            var camera = captureObject.AddComponent<Camera>();
            camera.transform.SetPositionAndRotation(arCamera.transform.position, arCamera.transform.rotation);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.16f, 0.18f, 0.2f);
            camera.nearClipPlane = 0.01f;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;

            try
            {
                const string dir = "docs/hoang/screenshots/";
                ui.MainMenu.SetActive(false);
                ui.Hud.SetActive(true);
                ui.StatusText.text = "Đã đặt Mặt Trời. Đi dọc theo hướng các hành tinh và chạm để xem thông tin.";
                ui.ResetButton.gameObject.SetActive(true);
                ui.Discovery.PreviewCount(2);
                HoangContentSetup.Capture(camera, dir + "ui-5-ar-hud.png");

                gpsPanel.SetActive(true);
                HoangContentSetup.Capture(camera, dir + "ui-6-ar-gps.png");
                gpsPanel.SetActive(false);

                // Bảng thông tin trong AR có nút DẪN ĐƯỜNG (W6-L2) + kiểm tra nhiều tỉ lệ màn hình (W5-H3).
                var earth = System.Array.Find(content.Data, d => d != null && d.Id == "earth") ?? content.Data[3];
                ui.InfoPanel.Show(earth);
                HoangContentSetup.Capture(camera, dir + "ui-7-ar-info-guide.png");
                HoangContentSetup.Capture(camera, dir + "ui-8-ar-info-20x9.png", 720, 1600);
                HoangContentSetup.Capture(camera, dir + "ui-9-ar-info-tablet.png", 1200, 1600);
                ui.InfoPanel.Hide();
                HoangContentSetup.Capture(camera, dir + "ui-10-ar-hud-20x9.png", 720, 1600);
                HoangContentSetup.Capture(camera, dir + "ui-11-ar-hud-tablet.png", 1200, 1600);

                ui.Hud.SetActive(false);
                ui.Tutorial.SetActive(true);
                HoangContentSetup.Capture(camera, dir + "ui-12-tutorial-safety.png");
                HoangContentSetup.Capture(camera, dir + "ui-13-tutorial-20x9.png", 720, 1600);
                ui.Tutorial.SetActive(false);

                // Menu chính với nút chọn chế độ Trong phòng / Ngoài trời.
                ui.MainMenu.SetActive(true);
                HoangContentSetup.Capture(camera, dir + "ui-1-ar-menu-mode.png");
                ui.MainMenu.SetActive(false);
            }
            finally
            {
                ui.Discovery.PreviewCount(0);
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.worldCamera = null;
                Object.DestroyImmediate(captureObject);
            }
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

        /// <summary>
        /// Chất lượng hình "Nét cao" cho Android: render đủ độ phân giải màn hình (trước đây 0,8),
        /// khử răng cưa MSAA 4×. Texture 2K/ASTC 4×4 do HoangContentSetup đặt.
        /// </summary>
        [MenuItem("Solar System AR/Configure Mobile Quality (High)")]
        public static void ConfigureMobileQuality()
        {
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(MobilePipelinePath);
            if (pipeline == null)
            {
                throw new FileNotFoundException("Mobile URP asset was not found.", MobilePipelinePath);
            }

            pipeline.renderScale = 1f;
            pipeline.msaaSampleCount = 4;
            EditorUtility.SetDirty(pipeline);
            AssetDatabase.SaveAssets();
            Debug.Log("[SolarSystemAR] Mobile quality: render scale 1.0, MSAA 4x.");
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

        [MenuItem("Solar System AR/Build Android Beta v0.9.1")]
        public static void BuildAndroidTestApk()
        {
            BuildAndroid(BetaVersionName, BetaVersionCode, BetaBuildPath);
        }

        [MenuItem("Solar System AR/Build Android Release Candidate v1.0.0-rc.1")]
        public static void BuildAndroidReleaseCandidate()
        {
            BuildAndroid(
                ReleaseCandidateVersionName,
                ReleaseCandidateVersionCode,
                ReleaseCandidateBuildPath);
        }

        /// <summary>
        /// Build final chỉ chạy sau khi QA điền đủ T01–T10 và nhóm ký biên bản đóng băng.
        /// Pipeline được chuẩn bị sẵn để final không phải sửa tay version/path.
        /// </summary>
        [MenuItem("Solar System AR/Build Android Final v1.0.0")]
        public static void BuildAndroidFinal()
        {
            ValidateFinalReleaseGate();
            BuildAndroid(FinalVersionName, FinalVersionCode, FinalBuildPath);
        }

        private static void ValidateFinalReleaseGate()
        {
            if (!PlayerSettings.Android.useCustomKeystore ||
                string.IsNullOrWhiteSpace(PlayerSettings.Android.keystoreName) ||
                string.IsNullOrWhiteSpace(PlayerSettings.Android.keyaliasName))
            {
                throw new BuildFailedException(
                    "Final v1.0 requires a custom Android keystore and key alias. " +
                    "Configure them in Player Settings; never commit passwords.");
            }

            const string approvalVariable = "SOLAR_SYSTEM_AR_FINAL_APPROVED";
            if (Application.isBatchMode)
            {
                if (!string.Equals(
                        System.Environment.GetEnvironmentVariable(approvalVariable),
                        "1",
                        System.StringComparison.Ordinal))
                {
                    throw new BuildFailedException(
                        $"Final release gate is closed. Set {approvalVariable}=1 only after " +
                        "T01-T10 pass and the three-person sign-off is complete.");
                }

                return;
            }

            if (!EditorUtility.DisplayDialog(
                    "Final release gate",
                    "Chỉ tiếp tục khi T01–T10 đã đạt, không còn lỗi S1/S2 mở, " +
                    "ba thành viên đã ký và release keystore đã được sao lưu.\n\nTiếp tục build v1.0.0?",
                    "Đã đủ điều kiện",
                    "Hủy"))
            {
                throw new BuildFailedException("Final build cancelled because release gate was not approved.");
            }
        }

        private static void BuildAndroid(string versionName, int versionCode, string buildPath)
        {
            // Build phải đóng gói đúng scene đã review/test, không tự tái sinh scene và ảnh UI.
            // Khi cần tái sinh asset, dùng menu Regenerate Everything trước rồi review diff riêng.
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(PlacementScenePath) == null)
            {
                throw new BuildFailedException($"Missing release scene: {PlacementScenePath}");
            }

            ConfigureARRenderer();
            ConfigureMobileQuality();
            ConfigureOpenGLES3ForAndroid();
            PlayerSettings.SetApplicationIdentifier(
                NamedBuildTarget.Android,
                AndroidApplicationIdentifier);
            PlayerSettings.bundleVersion = versionName;
            PlayerSettings.Android.bundleVersionCode =
                Mathf.Max(PlayerSettings.Android.bundleVersionCode, versionCode);

            var buildDirectory = Path.GetDirectoryName(buildPath);
            if (!string.IsNullOrEmpty(buildDirectory))
            {
                Directory.CreateDirectory(buildDirectory);
            }

            var enabledScenes = System.Array.FindAll(
                EditorBuildSettings.scenes,
                scene => scene.enabled);
            if (enabledScenes.Length == 0 || enabledScenes[0].path != PlacementScenePath)
            {
                throw new BuildFailedException(
                    $"Release scene must be the first enabled build scene: {PlacementScenePath}");
            }

            var scenePaths = System.Array.ConvertAll(enabledScenes, scene => scene.path);
            var buildOptions = new BuildPlayerOptions
            {
                scenes = scenePaths,
                locationPathName = buildPath,
                target = BuildTarget.Android,
                options = BuildOptions.None,
            };

            var report = BuildPipeline.BuildPlayer(buildOptions);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new BuildFailedException(
                    $"Android build failed with result {report.summary.result}.");
            }

            Debug.Log($"[SolarSystemAR] Android {versionName} APK built: {buildPath}");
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
                if (existingPrefab.GetComponent<ARPlaneVisualOffset>() == null)
                {
                    var prefabRoot = PrefabUtility.LoadPrefabContents(PlanePrefabPath);
                    prefabRoot.AddComponent<ARPlaneVisualOffset>();
                    PrefabUtility.SaveAsPrefabAsset(prefabRoot, PlanePrefabPath);
                    PrefabUtility.UnloadPrefabContents(prefabRoot);
                    existingPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlanePrefabPath);
                }

                return existingPrefab;
            }

            var planeObject = new GameObject(
                "AR Plane Visualizer",
                typeof(ARPlaneMeshVisualizer),
                typeof(ARPlaneVisualOffset),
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
