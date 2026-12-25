using System.Collections.Generic;
using Embers.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Embers.EditorTools
{
    public static class SceneTextPolish
    {
        private static readonly Dictionary<string, string> Map = new Dictionary<string, string>
        {
            { "按 E 拿起收条", "按 E 收好收条" },
            { "按 E 和鬼哥说话", "按 E 跟鬼哥聊聊" },
            { "按 E 和梁警官说话", "按 E 跟梁警官聊聊" },
            { "按 E 查看储物箱", "按 E 打开储物箱" },
            { "按 E 用证据追问鬼哥", "按 E 拿证据问鬼哥" },
            { "按 E 进入赌场后台", "按 E 进赌场后台" },
            { "按 E 回到停车场", "按 E 回停车场" },
            { "按 E 继续", "按 E 继续走" },
            { "按 E 把证据交给梁警官", "按 E 把证据交给梁警官" },
            { "按 E 向梁警官出示证据", "按 E 把证据亮给梁警官" },
            { "按 E 入席", "按 E 坐下来" },
            { "按 E 向周伯出示证据", "按 E 把证据亮给周伯" },
            { "按 E 出示证据", "按 E 亮出证据" },
            { "先和鬼哥谈谈。", "先去找鬼哥聊聊。" },
            { "先打开储物箱，再和梁警官说话。", "先打开储物箱，再去找梁警官。" },
            { "先用证据追问鬼哥，再回来查看储物箱。", "先拿证据问问鬼哥，再回来开箱子。" },
            { "先和阿七谈谈。", "先跟阿七聊聊。" },
            { "找到鬼哥的储物箱。", "找到鬼哥说的储物箱。" },
            { "和梁警官说话。", "去跟梁警官聊聊。" },
            { "与梁警官谈谈，决定证据的去向。", "跟梁警官聊聊，决定证据怎么办。" },
            { "穿过去医院。", "穿过货仓，去医院。" },
            { "现在还进不去。", "现在进不去。" },
            { "现在是进不去的。", "现在进不去。" },
        };

        public static void Run()
        {
            int changed = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:SceneAsset", new[] { "Assets/Game/Scenes" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.Contains("Confrontation") || path.Contains("Whitebox") || path.Contains("MCP")) continue;
                var scene = EditorSceneManager.OpenScene(path);
                foreach (var inter in Object.FindObjectsOfType<Interactable>(true))
                {
                    changed += Replace(ref inter.prompt);
                    changed += Replace(ref inter.requiredFlagHint);
                    changed += Replace(ref inter.confrontationPrompt);
                }
                foreach (var room in Object.FindObjectsOfType<RoomZone>(true))
                {
                    changed += Replace(ref room.objective);
                    changed += Replace(ref room.location);
                }
                foreach (var door in Object.FindObjectsOfType<SceneDoor>(true))
                {
                    changed += Replace(ref door.prompt);
                    changed += Replace(ref door.requiredFlagHint);
                }
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();
            Debug.Log("[SceneTextPolish] replaced " + changed + " fields");
        }

        private static int Replace(ref string value)
        {
            if (string.IsNullOrEmpty(value)) return 0;
            if (!Map.TryGetValue(value, out var replacement)) return 0;
            if (value == replacement) return 0;
            value = replacement;
            return 1;
        }
    }
}
