using System;
using System.IO;
using System.Reflection;
using Embers.Confrontation;
using Embers.Core;
using Embers.Data;
using Embers.Story;
using Embers.UI;
using Embers.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Embers.EditorTools
{
    /// <summary>真实主线验收：鬼哥两次 E、周伯两次 E、真实手牌、返回与结局。</summary>
    [InitializeOnLoad]
    public static class StoryConfrontationPlaytest
    {
        private const string RunningKey = "Embers.StoryConfrontationPlaytest.Running";
        private const string ModeKey = "Embers.StoryConfrontationPlaytest.Mode";
        private const string StepKey = "Embers.StoryConfrontationPlaytest.Step";
        private const string HadSaveKey = "Embers.StoryConfrontationPlaytest.HadSave";
        private const string SaveDataKey = "Embers.StoryConfrontationPlaytest.SaveData";
        private const string BackgroundKey = "Embers.StoryConfrontationPlaytest.Background";
        private const string Folder = "D:/KimiData/kimi/tasks/2026-12-22/22-04-23-6668421b/analysis/story_confrontation_test";

        private static double nextTime;
        private static int ticks;
        private static int actions;
        private static string finalMessage;

        static StoryConfrontationPlaytest()
        {
            EditorApplication.update += Tick;
        }

        [MenuItem("Embers/Tests/Run Ghost Story Confrontation")]
        public static void RunGhost() { Run("ghost"); }

        [MenuItem("Embers/Tests/Run Zhou Story Confrontation")]
        public static void RunZhou() { Run("zhou"); }

        private static void Run(string mode)
        {
            if (EditorApplication.isPlaying) throw new Exception("请先停止播放，再运行主线对峙验收。");
            Directory.CreateDirectory(Folder);
            File.WriteAllText(Folder + "/" + mode + "_result.txt", "RUNNING");
            SessionState.SetBool(HadSaveKey, File.Exists(SaveSystem.Path));
            SessionState.SetString(SaveDataKey, File.Exists(SaveSystem.Path) ? File.ReadAllText(SaveSystem.Path) : "");
            var state = new GameState();
            if (mode == "ghost")
            {
                state.currentChapter = SceneNames.Chapter01;
                state.AddEvidence("revolver");
            }
            else
            {
                state.currentChapter = SceneNames.Chapter03;
                state.trust = 60;
                state.AddEvidence("letter");
                state.AddEvidence("ledger");
                state.AddEvidence("tape");
                state.AddEvidence("roster");
                state.AddEvidence("revolver");
                state.revolverHandedIn = true;
                state.SetFlag("police_support");
            }
            SaveSystem.Save(state);
            SessionState.SetString(ModeKey, mode);
            SessionState.SetBool(RunningKey, true);
            SessionState.SetInt(StepKey, 0);
            SessionState.SetBool(BackgroundKey, PlayerSettings.runInBackground);
            PlayerSettings.runInBackground = true;
            string scene = mode == "ghost" ? "Chapter01_Parking" : "Chapter03_Warehouse";
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Game/Scenes/" + scene + ".unity");
            nextTime = 0;
            ticks = 0;
            actions = 0;
            finalMessage = "";
            EditorApplication.isPlaying = true;
        }

        private static void Tick()
        {
            if (!SessionState.GetBool(RunningKey, false) || !EditorApplication.isPlaying) return;
            if (EditorApplication.timeSinceStartup < nextTime) return;
            if (++ticks > 1400) { Finish("FAIL: story confrontation timed out"); return; }
            try
            {
                string mode = SessionState.GetString(ModeKey, "ghost");
                if (mode == "ghost")
                {
                    switch (SessionState.GetInt(StepKey, 0))
                    {
                        case 0: DriveGhostDialogueAndInteraction(); break;
                        case 1: VerifyAndResolveGhost(); break;
                        case 2: ReturnGhost(); break;
                        case 3: VerifyGhostReturn(); break;
                        case 4: VerifyCrateDialogue(); break;
                    }
                }
                else
                {
                    switch (SessionState.GetInt(StepKey, 0))
                    {
                        case 0: DriveZhouDialogueAndInteraction(); break;
                        case 1: VerifyAndResolveZhou(); break;
                        case 2: ChoosePoliceEnding(); break;
                    }
                }
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Finish("FAIL: " + exception.Message);
            }
        }

        private static void DriveGhostDialogueAndInteraction()
        {
            if (SceneManager.GetActiveScene().name != SceneNames.Chapter01 || SceneFlow.IsTransitioning) { Next(0, 0.15); return; }
            var story = UnityEngine.Object.FindObjectOfType<StoryPlayer>();
            if (story == null) { Next(0, 0.1); return; }
            if (story.IsPlaying) { AdvanceStory(story); Next(0, 0.06); return; }
            var ghost = FindInteraction("GhostNPC");
            if (!GameManager.Instance.State.HasFlag("ghost_talked"))
            {
                if (ghost.CanLaunchConfrontation()) throw new Exception("Ghost confrontation opened before his initial dialogue.");
                Interact(ghost);
                Next(0, 0.1);
                return;
            }
            if (!GameManager.Instance.State.HasEvidence("receipt")) throw new Exception("Initial ghost dialogue did not grant the receipt.");
            if (!ghost.CanLaunchConfrontation()) throw new Exception("Second E is not ready after ghost dialogue.");
            Capture("Ghost_01_Before_Second_E.png");
            Interact(ghost);
            Next(1, 0.25);
        }

        private static void VerifyAndResolveGhost()
        {
            if (SceneManager.GetActiveScene().name != "Confrontation_01_Ghost" || SceneFlow.IsTransitioning) { Next(1, 0.2); return; }
            var controller = UnityEngine.Object.FindObjectOfType<ConfrontationController>();
            if (controller == null || controller.ui == null) { Next(1, 0.1); return; }
            if (controller.TestMode || controller.returnSceneName != SceneNames.Chapter01)
                throw new Exception("Ghost confrontation did not launch from the real parking story.");
            string visible = VisibleOwnedCards(controller);
            if (visible != "receipt,revolver") throw new Exception("Unexpected real ghost hand: " + visible);
            if (controller.CanUseEvidenceShortcut(0)) throw new Exception("Unowned letter is available in ghost confrontation.");
            PlayCard(controller, "receipt");
            if (!controller.IsResolved || !controller.IsSuccess || controller.Score != 50)
                throw new Exception("Ghost receipt did not resolve the encounter.");
            if (!GameManager.Instance.State.HasFlag("ghost_confrontation_complete") ||
                !GameManager.Instance.State.HasFlag("ghost_confrontation_success"))
                throw new Exception("Ghost completion flags were not saved.");
            Capture("Ghost_02_Real_Receipt_Success.png");
            Next(2, 0.25);
        }

        private static void ReturnGhost()
        {
            if (SceneFlow.IsTransitioning) { Next(2, 0.15); return; }
            UnityEngine.Object.FindObjectOfType<ConfrontationController>().ui.nextButton.onClick.Invoke();
            Next(3, 0.4);
        }

        private static void VerifyGhostReturn()
        {
            if (SceneManager.GetActiveScene().name != SceneNames.Chapter01 || SceneFlow.IsTransitioning) { Next(3, 0.2); return; }
            var story = UnityEngine.Object.FindObjectOfType<StoryPlayer>();
            if (story != null && story.IsPlaying)
            {
                var node = GetCurrentNode(story);
                if (node == null || node.id != "ghost_after_success") throw new Exception("Ghost returned to the wrong story node.");
                if (GameManager.Instance.State.HasFlag("ghost_confrontation_pending")) throw new Exception("Ghost pending flag was not cleared.");
                AdvanceStory(story);
                Next(3, 0.08);
                return;
            }
            var crate = FindInteraction("StorageBox");
            if (crate.requiredFlag != "ghost_confrontation_complete" || !GameManager.Instance.State.HasFlag(crate.requiredFlag))
                throw new Exception("Storage box did not consume the completed ghost confrontation.");
            string objective = ObjectiveText();
            if (!objective.Contains("打开储物箱") || objective.Contains("先和鬼哥谈谈"))
                throw new Exception("Parking objective was not updated after confrontation: " + objective);
            Capture("Ghost_03_Returned_Parking.png");
            Interact(crate);
            Next(4, 0.15);
        }

        private static void VerifyCrateDialogue()
        {
            if (SceneManager.GetActiveScene().name != SceneNames.Chapter01) throw new Exception("Crate interaction left the parking scene.");
            var story = UnityEngine.Object.FindObjectOfType<StoryPlayer>();
            if (story == null) throw new Exception("Parking StoryPlayer missing during crate interaction.");
            if (GameManager.Instance.State.HasEvidence("letter"))
            {
                var node = GetCurrentNode(story);
                if (node == null || node.id != "open") throw new Exception("Crate did not reach its open node.");
                Capture("Ghost_04_Crate_Opened.png");
                Finish("PASS: ghost E dialogue, real confrontation, updated parking objective, crate E interaction and letter reward verified.");
                return;
            }
            if (!story.IsPlaying) throw new Exception("Storage box did not start its dialogue after E interaction.");
            AdvanceStory(story);
            Next(4, 0.06);
        }

        private static string ObjectiveText()
        {
            foreach (var text in UnityEngine.Object.FindObjectsOfType<TMPro.TMP_Text>())
                if (text.name == "ObjectiveText") return text.text;
            throw new Exception("HUD ObjectiveText was not found.");
        }

        private static void DriveZhouDialogueAndInteraction()
        {
            if (SceneManager.GetActiveScene().name != SceneNames.Chapter03 || SceneFlow.IsTransitioning) { Next(0, 0.15); return; }
            var story = UnityEngine.Object.FindObjectOfType<StoryPlayer>();
            if (story == null) { Next(0, 0.1); return; }
            if (story.IsPlaying) { AdvanceStory(story); Next(0, 0.06); return; }
            var zhou = FindInteraction("NPC_周伯");
            if (!GameManager.Instance.State.HasFlag("warehouse_intro_done"))
            {
                if (zhou.CanLaunchConfrontation()) throw new Exception("Zhou confrontation opened before the warehouse dialogue.");
                Interact(zhou);
                Next(0, 0.1);
                return;
            }
            if (!zhou.CanLaunchConfrontation()) throw new Exception("Second E is not ready after warehouse dialogue.");
            Capture("Zhou_01_Before_Second_E.png");
            Interact(zhou);
            Next(1, 0.25);
        }

        private static void VerifyAndResolveZhou()
        {
            if (SceneManager.GetActiveScene().name != "Confrontation_03_Zhou" || SceneFlow.IsTransitioning) { Next(1, 0.2); return; }
            var controller = UnityEngine.Object.FindObjectOfType<ConfrontationController>();
            if (controller == null || controller.ui == null) { Next(1, 0.1); return; }
            if (controller.TestMode || controller.returnSceneName != SceneNames.Chapter03)
                throw new Exception("Zhou confrontation did not launch from the real warehouse story.");
            string visible = VisibleOwnedCards(controller);
            if (visible != "letter,ledger,tape,roster") throw new Exception("Unexpected real Zhou hand: " + visible);
            PlayCard(controller, "letter");
            PlayCard(controller, "ledger");
            PlayCard(controller, "tape");
            if (!controller.IsResolved || !controller.IsSuccess || controller.Score != 85)
                throw new Exception("Zhou evidence chain did not resolve correctly.");
            if (!controller.CanChooseB2() || !controller.ui.cooperateButton.interactable)
                throw new Exception("Police ending was not unlocked by the real prior story state.");
            Capture("Zhou_02_Real_Evidence_Success.png");
            Next(2, 0.25);
        }

        private static void ChoosePoliceEnding()
        {
            if (SceneManager.GetActiveScene().name == SceneNames.Ending)
            {
                if (!GameManager.Instance.State.HasFlag("ending_b2")) throw new Exception("Ending B2 flag missing.");
                Finish("PASS: warehouse initial E dialogue, second E confrontation, real hand, Zhou suppression and B2 entry verified.");
                return;
            }
            var controller = UnityEngine.Object.FindObjectOfType<ConfrontationController>();
            if (controller == null || SceneFlow.IsTransitioning) { Next(2, 0.15); return; }
            controller.ui.cooperateButton.onClick.Invoke();
            Next(2, 0.4);
        }

        private static string VisibleOwnedCards(ConfrontationController controller)
        {
            var ids = new System.Collections.Generic.List<string>();
            foreach (var card in controller.ui.cards)
            {
                if (!card.gameObject.activeSelf)
                {
                    if (card.button.interactable) throw new Exception("Hidden card remains interactable: " + card.evidenceId);
                    continue;
                }
                if (!controller.OwnsEvidence(card.evidenceId)) throw new Exception("Unowned card in story hand: " + card.evidenceId);
                ids.Add(card.evidenceId);
            }
            return string.Join(",", ids.ToArray());
        }

        private static Interactable FindInteraction(string name)
        {
            foreach (var item in UnityEngine.Object.FindObjectsOfType<Interactable>())
                if (item.name == name) return item;
            throw new Exception("Missing interaction: " + name);
        }

        private static void Interact(Interactable item)
        {
            typeof(Interactable).GetField("playerInside", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(item, true);
            item.TryInteract();
        }

        private static void PlayCard(ConfrontationController controller, string id)
        {
            foreach (var card in controller.ui.cards)
            {
                if (card.evidenceId != id) continue;
                card.button.onClick.Invoke();
                return;
            }
            throw new Exception("Missing card: " + id);
        }

        private static void AdvanceStory(StoryPlayer story)
        {
            if (++actions > 180) throw new Exception("Story did not reach its expected interaction.");
            var dialogue = UIRoot.Instance.Dialogue;
            var choices = UIRoot.Instance.DialoguePanel.transform.Find("Choices");
            if (choices != null && choices.gameObject.activeSelf) { dialogue.TriggerChoice(0); return; }
            if (dialogue.IsTyping) { dialogue.SkipTypewriter(); return; }
            var advance = typeof(StoryPlayer).GetMethod("Advance", BindingFlags.Instance | BindingFlags.NonPublic);
            advance.Invoke(story, null);
        }

        private static StoryNode GetCurrentNode(StoryPlayer story)
        {
            var field = typeof(StoryPlayer).GetField("node", BindingFlags.Instance | BindingFlags.NonPublic);
            return field == null ? null : field.GetValue(story) as StoryNode;
        }

        private static void Next(int step, double delay)
        {
            SessionState.SetInt(StepKey, step);
            nextTime = EditorApplication.timeSinceStartup + delay;
        }

        private static void Capture(string name)
        {
            ScreenCapture.CaptureScreenshot(Folder + "/" + name);
        }

        private static void Finish(string message)
        {
            if (!SessionState.GetBool(RunningKey, false)) return;
            finalMessage = message;
            SessionState.SetBool(RunningKey, false);
            EditorApplication.isPlaying = false;
            EditorApplication.playModeStateChanged += RestoreAfterPlay;
        }

        private static void RestoreAfterPlay(PlayModeStateChange change)
        {
            if (change != PlayModeStateChange.EnteredEditMode) return;
            EditorApplication.playModeStateChanged -= RestoreAfterPlay;
            if (SessionState.GetBool(HadSaveKey, false)) File.WriteAllText(SaveSystem.Path, SessionState.GetString(SaveDataKey, ""));
            else if (File.Exists(SaveSystem.Path)) File.Delete(SaveSystem.Path);
            EditorSceneManager.playModeStartScene = null;
            PlayerSettings.runInBackground = SessionState.GetBool(BackgroundKey, true);
            string mode = SessionState.GetString(ModeKey, "ghost");
            File.WriteAllText(Folder + "/" + mode + "_result.txt", finalMessage);
            EditorSceneManager.OpenScene("Assets/Game/Scenes/Chapter02_Hospital.unity", OpenSceneMode.Single);
            Debug.Log("[Story Confrontation Test] " + finalMessage);
        }
    }
}

