// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：PlayFromBoot.cs
// 职责：让编辑器里按 Play 时总是从 Boot/标题界面开始，而不是从当前打开的场景开始。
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

        static PlayFromBoot()
        {
            // 等 AssetDatabase 准备好再设置，避免 Unity 启动阶段拿不到 SceneAsset。
            EditorApplication.delayCall += Apply;
        }

        [MenuItem("Embers/0. Play From Title", priority = 0)]
        public static void Play()
        {
            Apply();
            EditorApplication.isPlaying = true;
        }

        public static void Apply()
        {
            var boot = AssetDatabase.LoadAssetAtPath<SceneAsset>(BootPath);
            if (boot == null) return;

            if (EditorSceneManager.playModeStartScene != boot)
            {
                EditorSceneManager.playModeStartScene = boot;
                Debug.Log("[Embers] Play Mode 起始场景已设为 Boot（标题）。");
            }
        }
    }
}
