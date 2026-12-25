using System.Collections.Generic;
using Embers.Data;
using Embers.Story;
using Embers.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Embers.Editor
{
    /// <summary>把三场正式证据对峙接入现有 NPC、剧情资产和可编辑场景。</summary>
    public static class StoryConfrontationInstaller
    {
        private const string StoryRoot = "Assets/Game/Resources/Story/";
        private const string SceneRoot = "Assets/Game/Scenes/";

        [MenuItem("Embers/Confrontation/Install Story Entrances")]
        public static void Install()
        {
            ConfigureParkingStory();
            ConfigureStrongholdStory();
            ConfigureWarehouseStory();
            AssetDatabase.SaveAssets();

            ConfigureParkingScene();
            ConfigureStrongholdScene();
            ConfigureWarehouseScene();

            EditorSceneManager.OpenScene(SceneRoot + "Chapter02_Hospital.unity", OpenSceneMode.Single);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Confrontation] 鬼哥、梁警官、周伯三场正式剧情入口已安装。");
        }

        private static void ConfigureParkingStory()
        {
            var chapter = LoadStory("Chapter01_Parking");
            var source = chapter.GetNode("npc_ghost");
            var success = ResetNode(chapter, "ghost_after_success");
            success.returnToExploration = true;
            AddLine(success, "鬼哥", "收条上的印做不了假。你要找的东西，还在老地方。", source.lines[0]);
            AddLine(success, "沈烬", "这次别替我挡。把你知道的说完就够了。", source.lines[1]);
            var failure = ResetNode(chapter, "ghost_after_failure");
            failure.returnToExploration = true;
            AddLine(failure, "鬼哥", "这些碎片说服不了我。但储物箱的位置已经告诉你了，去不去随你。", source.lines[0]);
            AddLine(failure, "旁白", "鬼哥退进雨里。证据不足，不代表路已经断了。", null);
            EditorUtility.SetDirty(chapter);
        }

        private static void ConfigureStrongholdStory()
        {
            var chapter = LoadStory("Chapter02_Stronghold");
            var source = chapter.GetNode("liang_pre");
            var success = ResetNode(chapter, "liang_case_success");
            AddLine(success, "梁警官", "证据链成立。我们会提前布场，最后一步交给法律。", source.lines[0]);
            AddLine(success, "沈烬", "我会把最后一步留给你。", source.lines[1]);
            AddLine(success, "旁白", "警方支援已就位。旧唐楼的门在雨里慢慢打开。", null);
            var failure = ResetNode(chapter, "liang_case_failure");
            AddLine(failure, "梁警官", "这些还不足以让我拿整队人的安全下注。", source.lines[0]);
            AddLine(failure, "梁警官", "你仍然可以进去，但警方无法按原计划支援你。", source.lines[2]);
            AddLine(failure, "旁白", "证据链仍然缺口。接下来的选择，只能由沈烬自己承担。", null);
            EditorUtility.SetDirty(chapter);
        }

        private static void ConfigureWarehouseStory()
        {
            var chapter = LoadStory("Chapter03_Warehouse");
            var start = chapter.GetNode("start");
            start.enterSetFlag = "warehouse_intro_done";
            start.nextNodeId = "";
            start.returnToExploration = true;
            EditorUtility.SetDirty(chapter);
        }

        private static void ConfigureParkingScene()
        {
            var scene = EditorSceneManager.OpenScene(SceneRoot + "Chapter01_Parking.unity", OpenSceneMode.Single);
            var ghost = FindInteractable("GhostNPC");
            Configure(ghost, false, true, "ghost_talked", "按 E 用证据追问鬼哥", "ghost",
                "Confrontation_01_Ghost", "Chapter01_Parking", "ghost_after", "ghost_confrontation_pending");
            var crate = FindInteractable("StorageBox");
            crate.requiredFlag = "ghost_confrontation_complete";
            crate.requiredFlagHint = "先用证据追问鬼哥，再回来查看储物箱。";
            Record(crate);
            AddReturn("ghost", "ghost_confrontation_pending", "ghost_after_success",
                "ghost_after_success", "ghost_after_failure", "去仓库外打开储物箱。");
            EditorSceneManager.SaveScene(scene);
        }

        private static void ConfigureStrongholdScene()
        {
            var scene = EditorSceneManager.OpenScene(SceneRoot + "Chapter02_Stronghold.unity", OpenSceneMode.Single);
            var liang = FindInteractable("NPC_梁警官");
            Configure(liang, true, false, "", "按 E 向梁警官出示证据", "liang",
                "Confrontation_02_Liang", "Chapter02_Stronghold", "liang_case", "liang_confrontation_pending");
            AddReturn("liang", "liang_confrontation_pending", "liang_case_success",
                "liang_case_success", "liang_case_failure");
            EditorSceneManager.SaveScene(scene);
        }

        private static void ConfigureWarehouseScene()
        {
            var scene = EditorSceneManager.OpenScene(SceneRoot + "Chapter03_Warehouse.unity", OpenSceneMode.Single);
            var zhou = FindInteractable("NPC_周伯");
            Configure(zhou, false, true, "warehouse_intro_done", "按 E 向周伯出示证据", "zhou",
                "Confrontation_03_Zhou", "Chapter03_Warehouse", "final", "zhou_confrontation_pending");
            EditorSceneManager.SaveScene(scene);
        }

        private static void Configure(Interactable item, bool skipDialogue, bool afterDialogue,
            string completedFlag, string prompt, string opponent, string confrontationScene,
            string returnScene, string returnNode, string pending)
        {
            item.skipDialogueAndLaunchConfrontation = skipDialogue;
            item.confrontationAfterUse = afterDialogue;
            item.dialogueCompletedFlag = completedFlag;
            item.confrontationPrompt = prompt;
            item.opponentId = opponent;
            item.confrontationScene = confrontationScene;
            item.returnSceneName = returnScene;
            item.returnNodeId = returnNode;
            item.pendingFlag = pending;
            item.disableAfterUse = true;
            Record(item);
        }

        private static void AddReturn(string opponent, string pending, string fallback, string success, string failure,
            string objective = "")
        {
            var story = Object.FindObjectOfType<StoryPlayer>();
            var go = GameObject.Find("ConfrontationStoryReturn");
            if (go == null) go = new GameObject("ConfrontationStoryReturn");
            var component = go.GetComponent<ConfrontationStoryReturn>();
            if (component == null) component = go.AddComponent<ConfrontationStoryReturn>();
            component.story = story;
            component.opponentId = opponent;
            component.pendingFlag = pending;
            component.fallbackNodeId = fallback;
            component.successNodeId = success;
            component.failureNodeId = failure;
            component.returnObjective = objective;
            EditorUtility.SetDirty(component);
        }

        private static StoryChapter LoadStory(string id)
        {
            var chapter = AssetDatabase.LoadAssetAtPath<StoryChapter>(StoryRoot + id + ".asset");
            if (chapter == null) throw new System.Exception("Missing story asset: " + id);
            return chapter;
        }

        private static StoryNode ResetNode(StoryChapter chapter, string id)
        {
            var node = chapter.GetNode(id);
            if (node == null)
            {
                node = new StoryNode { id = id };
                chapter.nodes.Add(node);
            }
            node.lines = new List<StoryLine>();
            node.choices = new List<StoryChoice>();
            node.enterGrantEvidenceIds = new List<string>();
            node.enterSetFlag = "";
            node.enterTrustDelta = 0;
            node.nextNodeId = "";
            node.returnToExploration = false;
            return node;
        }

        private static void AddLine(StoryNode node, string speaker, string text, StoryLine portraitSource)
        {
            node.lines.Add(new StoryLine
            {
                speaker = speaker,
                text = text,
                portrait = portraitSource == null ? null : portraitSource.portrait,
                portraitRight = portraitSource == null || portraitSource.portraitRight
            });
        }

        private static Interactable FindInteractable(string name)
        {
            foreach (var item in Object.FindObjectsOfType<Interactable>(true))
                if (item.name == name) return item;
            throw new System.Exception("Missing Interactable: " + name);
        }

        private static void Record(Object target)
        {
            EditorUtility.SetDirty(target);
            PrefabUtility.RecordPrefabInstancePropertyModifications(target);
        }
    }
}

