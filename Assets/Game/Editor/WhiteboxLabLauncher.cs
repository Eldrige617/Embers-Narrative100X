using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Embers.EditorTools
{
    /// <summary>
    /// Explicit test entry points. The original Play From Title menu remains untouched.
    /// These menu actions only affect Editor play mode and never alter Build Settings.
    /// </summary>
    public static class WhiteboxLabLauncher
    {
        public const string LabScenePath = "Assets/Game/Scenes/Whitebox_NarrativeLab.unity";
        private const string BootScenePath = "Assets/Game/Scenes/Boot.unity";

        [MenuItem("Embers/Tests/1. Play Narrative Whitebox", priority = 100)]
        public static void PlayWhitebox()
        {
            if (EditorApplication.isPlaying) return;
            var lab = AssetDatabase.LoadAssetAtPath<SceneAsset>(LabScenePath);
            if (lab == null)
            {
                Debug.LogError("[Embers Tests] Missing scene: " + LabScenePath);
                return;
            }
            PlayFromBoot.SetStartScene(LabScenePath);
            Debug.Log("[Embers Tests] Starting directly in Whitebox_NarrativeLab. Original story and save are not loaded.");
            EditorApplication.isPlaying = true;
        }

        [MenuItem("Embers/Tests/2. Play Current Scene Only", priority = 101)]
        public static void PlayCurrentScene()
        {
            if (EditorApplication.isPlaying) return;
            PlayFromBoot.SetStartScene("");
            Debug.Log("[Embers Tests] Play Mode start scene cleared. Running the currently open scene only.");
            EditorApplication.isPlaying = true;
        }

        [MenuItem("Embers/Tests/3. Restore Title Startup", priority = 102)]
        public static void RestoreTitleStartup()
        {
            var boot = AssetDatabase.LoadAssetAtPath<SceneAsset>(BootScenePath);
            if (boot == null)
            {
                Debug.LogError("[Embers Tests] Missing scene: " + BootScenePath);
                return;
            }
            PlayFromBoot.SetStartScene(BootScenePath);
            Debug.Log("[Embers Tests] Play Mode start scene restored to Boot / title.");
        }
    }
}
