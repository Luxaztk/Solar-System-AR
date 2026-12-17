using UnityEditor;
using UnityEngine;

namespace SolarSystemAR.Editor
{
    /// <summary>Chạy lại toàn bộ bước sinh nội dung theo đúng thứ tự phụ thuộc.</summary>
    public static class SolarBuildAll
    {
        [MenuItem("Solar System AR/Regenerate Everything (Content → AR Scene → ScaleTest)")]
        public static void Run()
        {
            HoangContentSetup.Generate();
            ARPlacementSceneSetup.CreateOrUpdatePlacementScene();
            ARPlacementSceneSetup.ConfigureMobileQuality();
            ScaleTestSceneBuilder.BuildSceneAndRunChecks();
            Debug.Log("[SolarSystemAR] Regenerate everything: done.");
        }

        /// <summary>Sinh lại toàn bộ rồi build APK Android (dùng cho batchmode/CI).</summary>
        public static void RunAndBuildAndroid()
        {
            Run();
            ARPlacementSceneSetup.BuildAndroidTestApk();
        }
    }
}
