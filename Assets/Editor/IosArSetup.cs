using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.XR.Management;

namespace SolarSystemAR.Editor
{
    /// <summary>Creates the iOS XR settings and assigns the ARKit provider without switching build target.</summary>
    public static class IosArSetup
    {
        private const string ArKitLoaderType = "UnityEngine.XR.ARKit.ARKitLoader";

        [MenuItem("Solar System AR/Configure iOS ARKit")]
        public static void Configure()
        {
            if (!EditorBuildSettings.TryGetConfigObject(
                    XRGeneralSettings.settingsKey, out XRGeneralSettingsPerBuildTarget perBuildTarget))
            {
                throw new InvalidOperationException("Không tìm thấy XRGeneralSettingsPerBuildTarget.");
            }

            if (!perBuildTarget.HasManagerSettingsForBuildTarget(BuildTargetGroup.iOS))
            {
                perBuildTarget.CreateDefaultManagerSettingsForBuildTarget(BuildTargetGroup.iOS);
            }

            var manager = perBuildTarget.ManagerSettingsForBuildTarget(BuildTargetGroup.iOS);
            if (manager == null || !XRPackageMetadataStore.AssignLoader(manager, ArKitLoaderType, BuildTargetGroup.iOS))
            {
                throw new InvalidOperationException("Không thể gán ARKit loader. Hãy kiểm tra package com.unity.xr.arkit.");
            }

            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.solarsystemar.app");
            PlayerSettings.iOS.targetOSVersionString = "15.0";
            PlayerSettings.iOS.cameraUsageDescription =
                "Camera is used to place and explore the Solar System in augmented reality.";
            PlayerSettings.iOS.locationUsageDescription =
                "Location is used only to compare GPS travel with AR tracking and detect drift.";
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);

            EditorUtility.SetDirty(perBuildTarget);
            EditorUtility.SetDirty(manager);
            AssetDatabase.SaveAssets();
            Debug.Log("[iOS] ARKit loader and iOS privacy settings configured.");
        }
    }
}
