// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：PlayFromBoot.cs
// 职责：管理编辑器 Play 起始场景，默认 Boot，也允许测试菜单选择当前场景或白盒。
// 说明：只影响 Editor；打包后的启动场景仍由 Build Settings 的第一个 Boot 决定。
// ============================================================
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Embers.EditorTools
{
    [InitializeOnLoad]
    public static class PlayFromBoot
    {
        private const string BootPath = "Assets/Game/Scenes/Boot.unity";
        public const string StartScenePreferenceKey = "Embers.PlayModeStartScenePath";

        static PlayFromBoot()
        {
            // 等 AssetDatabase 准备好再设置，避免 Unity 启动阶段拿不到 SceneAsset。
            EditorApplication.delayCall += Apply;
        }

        [MenuItem("Embers/0. Play From Title", priority = 0)]
        public static void Play()
        {
            SetStartScene(BootPath);
            EditorApplication.isPlaying = true;
        }

        // 测试菜单通过这里保存启动选择；域重载后 Apply 仍会尊重同一个选择。
        public static void SetStartScene(string scenePath)
        {
            EditorPrefs.SetString(StartScenePreferenceKey, scenePath ?? "");
            Apply();
        }

        public static void Apply()
        {
            var scenePath = EditorPrefs.GetString(StartScenePreferenceKey, BootPath);
            if (string.IsNullOrEmpty(scenePath))
            {
                if (EditorSceneManager.playModeStartScene != null)
                {
                    EditorSceneManager.playModeStartScene = null;
                    Debug.Log("[Embers] Play Mode 起始场景已设为当前打开场景。");
                }
                return;
            }

            var startScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);
            if (startScene == null) return;

            if (EditorSceneManager.playModeStartScene != startScene)
            {
                EditorSceneManager.playModeStartScene = startScene;
                Debug.Log("[Embers] Play Mode 起始场景已设为 " + scenePath + "。");
            }
        }
    }
}
