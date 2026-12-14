using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HumanTouch.EditorTools
{
    /// <summary>
    /// One-click generator for The Human Touch. Builds the full facility, saves all procedural
    /// materials/textures/meshes as assets, saves the scene, registers it in Build Settings and
    /// enables Unity's built-in audio (the project had it disabled for FMOD).
    /// Safe to run repeatedly: it regenerates the scene and its generated assets from scratch.
    /// </summary>
    [InitializeOnLoad]
    public static class HumanTouchSceneBuilder
    {
        public const string Root = "Assets/HumanTouch";
        public const string ScenePath = Root + "/Scenes/HumanTouch.unity";
        public const string GeneratedPath = Root + "/Generated";

        static HumanTouchSceneBuilder()
        {
            EditorApplication.delayCall += OfferFirstBuild;
        }

        private static void OfferFirstBuild()
        {
            if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
            if (File.Exists(ScenePath) || SessionState.GetBool("HT_OfferedBuild", false)) return;
            SessionState.SetBool("HT_OfferedBuild", true);
            if (EditorUtility.DisplayDialog("The Human Touch",
                    "The Human Touch scene hasn't been generated yet.\n\nBuild the Blackwall facility scene now? (Takes a few seconds.)",
                    "Build scene", "Later"))
                BuildScene();
        }

        [MenuItem("Human Touch/Build Game Scene", priority = 0)]
        public static void BuildScene()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("The Human Touch", "Exit Play Mode before building the scene.", "OK");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!EnsureTmpEssentials()) return; // imports TextMeshPro resources, then re-runs this build

            try
            {
                EditorUtility.DisplayProgressBar("The Human Touch", "Preparing...", 0.05f);
                EnsureFolder(Root + "/Scenes");
                if (AssetDatabase.IsValidFolder(GeneratedPath)) AssetDatabase.DeleteAsset(GeneratedPath);
                EnsureFolder(GeneratedPath + "/Textures");
                EnsureFolder(GeneratedPath + "/Materials");

                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

                EditorUtility.DisplayProgressBar("The Human Touch", "Building Blackwall Research Complex...", 0.25f);
                var lib = new MaterialLibrary();
                var facility = FacilityBuilder.Build(lib);

                var gm = new GameObject("HT_GameManager");
                gm.AddComponent<GameManager>();

                EditorUtility.DisplayProgressBar("The Human Touch", "Saving generated assets...", 0.55f);
                PersistAssets(lib);

                EditorUtility.DisplayProgressBar("The Human Touch", "Lighting and static flags...", 0.75f);
                GameManager.ApplyAtmosphere();
                ConfigureLighting();
                MarkStatic(facility.transform);

                EditorUtility.DisplayProgressBar("The Human Touch", "Saving scene...", 0.9f);
                EditorSceneManager.SaveScene(scene, ScenePath);
                RegisterInBuildSettings();
                EnableUnityAudio();
                KeepAllFogModes();
                PlayerSettings.productName = "The Human Touch";
                PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
                PlayerSettings.defaultScreenWidth = 1920;
                PlayerSettings.defaultScreenHeight = 1080;
                AssetDatabase.SaveAssets();
                Debug.Log("[HumanTouch] Scene built: " + ScenePath + "  -  press Play to start.");
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        [MenuItem("Human Touch/Open Game Scene", priority = 1)]
        public static void OpenScene()
        {
            if (!File.Exists(ScenePath)) { BuildScene(); return; }
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(ScenePath);
        }

        [MenuItem("Human Touch/Delete Save Data", priority = 20)]
        public static void DeleteSave()
        {
            SaveSystem.Delete();
            Debug.Log("[HumanTouch] Save data deleted.");
        }

        [MenuItem("Human Touch/Build Windows Player", priority = 40)]
        public static void BuildWindows()
        {
            if (!File.Exists(ScenePath)) BuildScene();
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64))
            {
                EditorUtility.DisplayDialog("The Human Touch",
                    "Windows Build Support is not installed for this Unity version.\n\nInstall it from Unity Hub (Installs > ... > Add modules > Windows Build Support), then try again.",
                    "OK");
                return;
            }
            RegisterInBuildSettings();
            EnableUnityAudio();
            var opts = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = "Builds/Windows/TheHumanTouch.exe",
                target = BuildTarget.StandaloneWindows64,
                targetGroup = BuildTargetGroup.Standalone,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(opts);
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log("[HumanTouch] Windows build succeeded: " + Path.GetFullPath("Builds/Windows"));
                EditorUtility.RevealInFinder("Builds/Windows/TheHumanTouch.exe");
            }
            else Debug.LogError("[HumanTouch] Windows build failed: " + report.summary.result);
        }

        // ---------------------------------------------------------------------

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        private static string Safe(string s)
        {
            foreach (char c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_');
            return s.Replace(' ', '_');
        }

        private static void PersistAssets(MaterialLibrary lib)
        {
            foreach (var kv in lib.Textures)
                if (kv.Value != null && !AssetDatabase.Contains(kv.Value))
                    AssetDatabase.CreateAsset(kv.Value, GeneratedPath + "/Textures/" + Safe(kv.Key) + ".asset");

            foreach (var kv in lib.Materials)
                if (kv.Value != null && !AssetDatabase.Contains(kv.Value))
                    AssetDatabase.CreateAsset(kv.Value, GeneratedPath + "/Materials/" + Safe(kv.Key) + ".mat");

            var meshes = lib.Meshes.Values.Where(m => m != null && !AssetDatabase.Contains(m)).ToList();
            if (meshes.Count > 0)
            {
                string path = GeneratedPath + "/HT_Meshes.asset";
                AssetDatabase.CreateAsset(meshes[0], path);
                for (int i = 1; i < meshes.Count; i++) AssetDatabase.AddObjectToAsset(meshes[i], path);
            }
            AssetDatabase.SaveAssets();
        }

        private static void ConfigureLighting()
        {
            // Realtime lights only: no surprise multi-minute bakes when opening the project.
            var ls = new LightingSettings
            {
                name = "HT_LightingSettings",
                bakedGI = false,
                realtimeGI = false,
                autoGenerate = false
            };
            AssetDatabase.CreateAsset(ls, GeneratedPath + "/HT_LightingSettings.lighting");
            Lightmapping.lightingSettings = ls;
            RenderSettings.defaultReflectionMode = UnityEngine.Rendering.DefaultReflectionMode.Custom;
            RenderSettings.reflectionIntensity = 0.4f;
        }

        private static void MarkStatic(Transform facility)
        {
            const StaticEditorFlags flags = StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic;
            foreach (Transform child in facility)
            {
                if (!(child.name.StartsWith("Room_") || child.name == "Frames" || child.name == "Glass")) continue;
                foreach (var t in child.GetComponentsInChildren<Transform>(true))
                    GameObjectUtility.SetStaticEditorFlags(t.gameObject, flags);
            }
        }

        private static void RegisterInBuildSettings()
        {
            var list = new List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(ScenePath, true) };
            foreach (var s in EditorBuildSettings.scenes)
                if (s.path != ScenePath) list.Add(new EditorBuildSettingsScene(s.path, false));
            EditorBuildSettings.scenes = list.ToArray();
        }

        /// <summary>
        /// TextMeshPro needs its Essential Resources (default font + settings) in the project.
        /// If they are missing, import them silently from the uGUI package and build afterwards.
        /// </summary>
        private static bool EnsureTmpEssentials()
        {
            if (Resources.Load<TMPro.TMP_Settings>("TMP Settings") != null) return true;
            var info = UnityEditor.PackageManager.PackageInfo.FindForAssetPath("Packages/com.unity.ugui");
            string file = info != null ? Path.Combine(info.resolvedPath, "Package Resources", "TMP Essential Resources.unitypackage") : null;
            if (file == null || !File.Exists(file))
            {
                EditorUtility.DisplayDialog("The Human Touch",
                    "TextMeshPro Essential Resources are missing.\n\nUse Window > TextMeshPro > Import TMP Essential Resources, then run Human Touch > Build Game Scene again.",
                    "OK");
                return false;
            }
            Debug.Log("[HumanTouch] Importing TextMeshPro Essential Resources, the scene will build right after...");
            AssetDatabase.importPackageCompleted += OnTmpImported;
            AssetDatabase.importPackageFailed += OnTmpFailed;
            AssetDatabase.ImportPackage(file, false);
            return false;
        }

        private static void OnTmpImported(string packageName)
        {
            AssetDatabase.importPackageCompleted -= OnTmpImported;
            AssetDatabase.importPackageFailed -= OnTmpFailed;
            AssetDatabase.Refresh();
            EditorApplication.delayCall += BuildScene;
        }

        private static void OnTmpFailed(string packageName, string error)
        {
            AssetDatabase.importPackageCompleted -= OnTmpImported;
            AssetDatabase.importPackageFailed -= OnTmpFailed;
            Debug.LogError("[HumanTouch] TMP Essential Resources import failed: " + error + "  -  import them via Window > TextMeshPro.");
        }

        /// <summary>The good ending switches fog mode at runtime; keep every fog shader variant in builds.</summary>
        private static void KeepAllFogModes()
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset");
            if (assets == null || assets.Length == 0) return;
            var so = new SerializedObject(assets[0]);
            var strip = so.FindProperty("m_FogStripping");
            if (strip == null) return;
            strip.intValue = 1;
            foreach (var n in new[] { "m_FogKeepLinear", "m_FogKeepExp", "m_FogKeepExp2" })
            {
                var p = so.FindProperty(n);
                if (p != null) p.boolValue = true;
            }
            so.ApplyModifiedProperties();
        }

        /// <summary>The project disabled Unity audio for FMOD; the game's procedural audio needs it.</summary>
        private static void EnableUnityAudio()
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/AudioManager.asset");
            if (assets == null || assets.Length == 0) return;
            var so = new SerializedObject(assets[0]);
            var prop = so.FindProperty("m_DisableAudio");
            if (prop != null && prop.boolValue)
            {
                prop.boolValue = false;
                so.ApplyModifiedProperties();
                AssetDatabase.SaveAssets();
                Debug.Log("[HumanTouch] Enabled Unity built-in audio (Project Settings > Audio > Disable Unity Audio is now off). FMOD keeps working alongside it.");
            }
        }
    }
}
