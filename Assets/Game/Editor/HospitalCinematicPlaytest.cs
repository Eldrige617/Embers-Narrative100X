using System;
using System.IO;
using System.Reflection;
using Embers.Confrontation;
using Embers.Core;
using Embers.Data;
using Embers.Story;
using Embers.UI;
using Embers.World;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Embers.EditorTools
{
    /// <summary>验收纯背景医院：自动头像对话、结束奖励、卡牌提交、返回与下一章。</summary>
    [InitializeOnLoad]
    public static class HospitalCinematicPlaytest
    {
        private const string RunningKey = "Embers.HospitalCinematicPlaytest.Running";
        private const string StepKey = "Embers.HospitalCinematicPlaytest.Step";
        private const string HadSaveKey = "Embers.HospitalCinematicPlaytest.HadSave";
        private const string SaveDataKey = "Embers.HospitalCinematicPlaytest.SaveData";
        private const string PreviousBackgroundKey = "Embers.HospitalCinematicPlaytest.PreviousBackground";
        private const string Folder = "D:/KimiData/kimi/tasks/2026-12-22/22-04-23-6668421b/analysis/hospital_cinematic_test";
        private const string DoneFile = Folder + "/result.txt";
        private const string HospitalScene = "Assets/Game/Scenes/Chapter02_Hospital.unity";

        private static double nextTime;
        private static int ticks;
        private static int fastForwardActions;
        private static bool choicesCaptured;
        private static bool rewardsCaptured;
        private static bool confrontationInteractionSent;
        private static string finalMessage;

        static HospitalCinematicPlaytest()
        {
            EditorApplication.update += Tick;
        }

        [MenuItem("Embers/Tests/Run Hospital Cinematic Playtest")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) throw new Exception("请先停止播放，再运行医院验收。");
            Directory.CreateDirectory(Folder);
            foreach (var file in Directory.GetFiles(Folder, "*.png")) File.Delete(file);
            File.WriteAllText(DoneFile, "RUNNING");

            SessionState.SetBool(HadSaveKey, File.Exists(SaveSystem.Path));
            SessionState.SetString(SaveDataKey, File.Exists(SaveSystem.Path) ? File.ReadAllText(SaveSystem.Path) : "");
            var testState = new GameState { currentChapter = SceneNames.Chapter02 };
            testState.AddEvidence("revolver");
            SaveSystem.Save(testState);

            SessionState.SetBool(RunningKey, true);
            SessionState.SetInt(StepKey, 0);
            SessionState.SetBool(PreviousBackgroundKey, PlayerSettings.runInBackground);
            PlayerSettings.runInBackground = true;
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(HospitalScene);
            nextTime = 0;
            ticks = 0;
            fastForwardActions = 0;
            choicesCaptured = false;
            rewardsCaptured = false;
            confrontationInteractionSent = false;
            finalMessage = "";
            EditorApplication.isPlaying = true;
        }

        private static void Tick()
        {
            if (!SessionState.GetBool(RunningKey, false) || !EditorApplication.isPlaying) return;
            if (EditorApplication.timeSinceStartup < nextTime) return;
            if (++ticks > 1800)
            {
                Finish("FAIL: pure-background hospital playtest timed out at step " + SessionState.GetInt(StepKey, -1));
                return;
            }

            try
            {
                switch (SessionState.GetInt(StepKey, 0))
                {
                    case 0: WaitForAutomaticDialogue(); break;
                    case 1: CheckCompactDialogue(); break;
                    case 2: FastForwardMainStory(); break;
                    case 3: WaitForRewardsAndConfrontation(); break;
                    case 4: PlayLedgerAndTape(); break;
                    case 5: ResolveWithRoster(); break;
                    case 6: ReturnFromConfrontation(); break;
                    case 7: CheckHospitalReturn(); break;
                    case 8: FinishReturnedStory(); break;
                    case 9: VerifyHiddenCardGuardAfterCapture(); break;
                }
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Finish("FAIL: " + exception.Message);
            }
        }

        private static void WaitForAutomaticDialogue()
        {
            var director = UnityEngine.Object.FindObjectOfType<HospitalCinematicDirector>();
            var story = UnityEngine.Object.FindObjectOfType<StoryPlayer>();
            var ui = UIRoot.Instance;
            if (director == null || story == null || ui == null) { Next(0, 0.1); return; }
            if (!story.IsPlaying || !ui.DialoguePanel.activeSelf)
            {
                // 不注入 E、鼠标或按钮事件；剧情必须由场景自动开始。
                Next(0, 0.1);
                return;
            }
            if (!director.MainDialogueStarted) throw new Exception("Story started without the automatic hospital director.");
            AssertNoFullBodyActors();
            if (ui.HUDPanel.activeSelf) throw new Exception("Exploration HUD is visible in pure-background hospital.");
            if (GameManager.Instance.State.HasEvidence("ledger") || GameManager.Instance.State.HasEvidence("tape"))
                throw new Exception("Completion rewards were granted before the hospital dialogue.");
            var node = GetCurrentNode(story);
            if (node == null || node.id != story.chapter.startNodeId)
                throw new Exception("Hospital did not automatically begin at its start node.");
            ui.Dialogue.SkipTypewriter();
            Capture("01_Pure_Background_Auto_Dialogue.png");
            Next(1, 0.15);
        }

        private static void CheckCompactDialogue()
        {
            var ui = UIRoot.Instance;
            var canvas = ui.GetComponent<Canvas>();
            var dialogue = ui.DialoguePanel.transform;
            var shade = dialogue.Find("DialogueShade") as RectTransform;
            var body = dialogue.Find("BodyText") as RectTransform;
            var name = dialogue.Find("NameText") as RectTransform;
            var bodyText = body.GetComponent<TMP_Text>();
            Canvas.ForceUpdateCanvases();

            float screenRatio = shade.rect.height * canvas.scaleFactor / Screen.height;
            if (screenRatio < 0.20f || screenRatio > 0.25f)
                throw new Exception("Dialogue exceeds 1/4 screen or became too small: " + screenRatio);
            var shadeImage = shade.GetComponent<UnityEngine.UI.Image>();
            if (shadeImage == null || shadeImage.color.a > 0.45f)
                throw new Exception("Dialogue shade is still too opaque.");
            var legacyBox = dialogue.Find("Box");
            if (legacyBox != null && legacyBox.gameObject.activeSelf)
                throw new Exception("Legacy opaque Box is still covering the background.");
            if (body.anchoredPosition.y < 0f || body.anchoredPosition.y + body.rect.height > shade.rect.height + 1f)
                throw new Exception("Body text extends outside compact dialogue.");
            if (name.anchoredPosition.y + name.rect.height > shade.rect.height + 1f)
                throw new Exception("Speaker name extends outside compact dialogue.");

            string original = bodyText.text;
            var chapter = UnityEngine.Object.FindObjectOfType<StoryPlayer>().chapter;
            foreach (var node in chapter.nodes)
            foreach (var line in node.lines)
            {
                float needed = bodyText.GetPreferredValues(line.text, body.rect.width, 0f).y;
                if (needed > body.rect.height + 1f)
                    throw new Exception("Dialogue overflow at node " + node.id + ": needed " + needed + " height.");
            }
            bodyText.text = original;
            Canvas.ForceUpdateCanvases();
            Capture("02_Compact_Dialogue.png");
            Next(2, 0.15);
        }

        private static void FastForwardMainStory()
        {
            if (SceneManager.GetActiveScene().name != SceneNames.Chapter02)
            {
                Next(3, 0.2);
                return;
            }
            var director = UnityEngine.Object.FindObjectOfType<HospitalCinematicDirector>();
            var story = UnityEngine.Object.FindObjectOfType<StoryPlayer>();
            if (director == null || story == null) throw new Exception("Hospital story missing during fast forward.");
            if (!story.IsPlaying || SceneFlow.IsTransitioning)
            {
                Next(3, 0.15);
                return;
            }
            if (GameManager.Instance.State.HasEvidence("ledger") || GameManager.Instance.State.HasEvidence("tape"))
                throw new Exception("Ledger or tape entered the inventory before the whole dialogue finished.");
            if (++fastForwardActions > 140) throw new Exception("Main story did not reach its completion rewards.");
            AdvanceStory(story);
            Next(2, 0.055);
        }

        private static void WaitForRewardsAndConfrontation()
        {
            if (SceneManager.GetActiveScene().name == SceneNames.Chapter02)
            {
                var director = UnityEngine.Object.FindObjectOfType<HospitalCinematicDirector>();
                if (director != null && director.RewardsGranted)
                {
                    if (!GameManager.Instance.State.HasEvidence("ledger") || !GameManager.Instance.State.HasEvidence("tape"))
                        throw new Exception("Hospital completion did not grant both ledger and tape.");
                    if (!GameManager.Instance.State.HasFlag(director.rewardFlag))
                        throw new Exception("Hospital completion reward flag was not saved.");
                    if (!rewardsCaptured)
                    {
                        Capture("03_Dialogue_Completion_Rewards.png");
                        rewardsCaptured = true;
                    }
                }
                Next(3, 0.1);
                return;
            }
            if (SceneManager.GetActiveScene().name == SceneNames.Chapter02Stronghold)
            {
                if (SceneFlow.IsTransitioning) { Next(3, 0.2); return; }
                if (!GameManager.Instance.State.HasEvidence("ledger") || !GameManager.Instance.State.HasEvidence("tape"))
                    throw new Exception("Stronghold started without the hospital completion rewards.");
                if (!confrontationInteractionSent)
                {
                    Embers.World.Interactable liang = null;
                    foreach (var item in UnityEngine.Object.FindObjectsOfType<Embers.World.Interactable>())
                        if (item.name == "NPC_梁警官") liang = item;
                    if (liang == null || !liang.skipDialogueAndLaunchConfrontation || !liang.CanLaunchConfrontation())
                        throw new Exception("Liang stronghold interaction is not configured for E-launched confrontation.");
                    Capture("03b_Stronghold_Before_E.png");
                    typeof(Embers.World.Interactable).GetField("playerInside", BindingFlags.Instance | BindingFlags.NonPublic)
                        .SetValue(liang, true);
                    liang.TryInteract();
                    confrontationInteractionSent = true;
                }
                Next(3, 0.25);
                return;
            }
            if (SceneManager.GetActiveScene().name != "Confrontation_02_Liang")
            {
                Next(3, 0.2);
                return;
            }
            if (!confrontationInteractionSent) throw new Exception("Liang confrontation opened without the stronghold interaction.");
            var controller = UnityEngine.Object.FindObjectOfType<ConfrontationController>();
            if (controller == null || controller.ui == null) { Next(3, 0.15); return; }
            if (controller.TestMode) throw new Exception("Story-launched Liang confrontation is still in test mode.");
            if (!controller.HasStoryReturn || controller.returnSceneName != SceneNames.Chapter02Stronghold || controller.returnNodeId != "liang_case")
                throw new Exception("Liang confrontation return route is incorrect.");
            int activeEventSystems = 0;
            foreach (var eventSystem in UnityEngine.Object.FindObjectsOfType<UnityEngine.EventSystems.EventSystem>())
                if (eventSystem.enabled && eventSystem.gameObject.activeInHierarchy) activeEventSystems++;
            if (activeEventSystems != 1) throw new Exception("Expected exactly one active EventSystem, got " + activeEventSystems);

            Capture("04_Evidence_Confrontation.png");
            int visibleCards = 0;
            var visibleIds = new System.Collections.Generic.List<string>();
            foreach (var card in controller.ui.cards)
            {
                if (!card.gameObject.activeSelf)
                {
                    if (card.button.interactable) throw new Exception("Hidden unowned card remains interactable: " + card.evidenceId);
                    continue;
                }
                if (!controller.OwnsEvidence(card.evidenceId))
                    throw new Exception("Unowned evidence entered the story hand: " + card.evidenceId);
                visibleCards++;
                visibleIds.Add(card.evidenceId);
            }
            string expectedHand = "ledger,tape,tip,roster,revolver";
            string actualHand = string.Join(",", visibleIds.ToArray());
            if (visibleCards != 5 || actualHand != expectedHand)
                throw new Exception("Unexpected story hand. visible=" + actualHand +
                    "; owned=" + string.Join(",", GameManager.Instance.State.evidenceOwned.ToArray()) +
                    "; revolverHandedIn=" + GameManager.Instance.State.revolverHandedIn);
            if (controller.CanUseEvidenceShortcut(0)) throw new Exception("Unowned letter can be played by keyboard shortcut 1.");
            if (!controller.CanUseEvidenceShortcut(1)) throw new Exception("Owned ledger cannot be played by keyboard shortcut 2.");
            if (controller.ui.stageTitleText != null && controller.ui.stageTitleText.gameObject.activeSelf)
                throw new Exception("Chapter label is visible in the story confrontation.");
            if (controller.ui.modeText.gameObject.activeSelf) throw new Exception("Test-mode label is visible in story mode.");
            var caseImage = controller.ui.transform.Find("Briefcase").GetComponent<UnityEngine.UI.Image>();
            if (caseImage.sprite == null || caseImage.sprite.name != "briefcase_noir")
                throw new Exception("Redesigned briefcase is missing.");
            if (controller.ui.detailTitleText.text.Contains("密信")) throw new Exception("Details default to an unowned card.");
            Next(9, 0.25);
        }

        private static void VerifyHiddenCardGuardAfterCapture()
        {
            var controller = UnityEngine.Object.FindObjectOfType<ConfrontationController>();
            int oldPlays = controller.PlaysUsed;
            controller.ui.cards[0].button.onClick.Invoke();
            if (controller.PlaysUsed != oldPlays) throw new Exception("Direct event bypassed ownership validation.");
            Next(4, 0.15);
        }

        private static void PlayLedgerAndTape()
        {
            var controller = UnityEngine.Object.FindObjectOfType<ConfrontationController>();
            PlayCard(controller, "ledger");
            if (!GameManager.Instance.State.HasSubmitted("ledger")) throw new Exception("Ledger was not submitted by its card.");
            PlayCard(controller, "tape");
            if (!GameManager.Instance.State.HasSubmitted("tape")) throw new Exception("Tape was not submitted by its card.");
            if (controller.Score != 60) throw new Exception("Unexpected Liang score after ledger+tape: " + controller.Score);
            Capture("05_Evidence_Cards_Played.png");
            Next(5, 0.25);
        }

        private static void ResolveWithRoster()
        {
            var controller = UnityEngine.Object.FindObjectOfType<ConfrontationController>();
            PlayCard(controller, "roster");
            if (!controller.IsResolved || !controller.IsSuccess) throw new Exception("Liang confrontation did not resolve using only owned evidence.");
            if (controller.Score != 75) throw new Exception("Unexpected Liang score after ledger+tape+roster: " + controller.Score);
            if (!GameManager.Instance.State.HasSubmitted("roster")) throw new Exception("Roster was not submitted by its card.");
            if (!GameManager.Instance.State.HasFlag("police_support")) throw new Exception("Police support flag missing after success.");
            if (!controller.ui.resultPanel.activeSelf) throw new Exception("Confrontation result panel did not open.");
            Capture("06_Evidence_Result.png");
            Next(6, 0.25);
        }

        private static void ReturnFromConfrontation()
        {
            if (SceneFlow.IsTransitioning) { Next(6, 0.15); return; }
            var controller = UnityEngine.Object.FindObjectOfType<ConfrontationController>();
            if (controller == null) throw new Exception("Liang controller missing before return.");
            controller.ui.nextButton.onClick.Invoke();
            Next(7, 0.6);
        }

        private static void CheckHospitalReturn()
        {
            if (SceneManager.GetActiveScene().name != SceneNames.Chapter02Stronghold)
            {
                Next(7, 0.2);
                return;
            }
            var story = UnityEngine.Object.FindObjectOfType<StoryPlayer>();
            if (story == null || !story.IsPlaying)
            {
                Next(7, 0.15);
                return;
            }
            var node = GetCurrentNode(story);
            if (node == null || node.id != "liang_case_success") throw new Exception("Returned to wrong stronghold node.");
            if (GameManager.Instance.State.HasFlag("liang_confrontation_pending")) throw new Exception("Pending confrontation flag was not cleared.");
            UIRoot.Instance.Dialogue.SkipTypewriter();
            Capture("07_Stronghold_After_Confrontation.png");
            Next(8, 0.2);
        }

        private static void FinishReturnedStory()
        {
            if (SceneManager.GetActiveScene().name == SceneNames.Chapter03)
            {
                if (GameManager.Instance.State.currentChapter != SceneNames.Chapter03)
                    throw new Exception("Warehouse chapter state was not saved.");
                Finish("PASS: hospital rewards, stronghold E interaction, real evidence cards, stronghold return and warehouse entry verified.");
                return;
            }
            if (SceneManager.GetActiveScene().name != SceneNames.Chapter02Stronghold || SceneFlow.IsTransitioning)
            {
                Next(8, 0.2);
                return;
            }
            var story = UnityEngine.Object.FindObjectOfType<StoryPlayer>();
            AdvanceStory(story);
            Next(8, 0.06);
        }

        private static void AssertNoFullBodyActors()
        {
            foreach (string name in new[] { "Player", "NPC_阿七", "NPC_红姐", "NPC_梁警官" })
            {
                var actor = GameObject.Find(name);
                if (actor != null) throw new Exception("A full-body actor is visible in pure-background hospital: " + name);
            }
        }

        private static void PlayCard(ConfrontationController controller, string evidenceId)
        {
            foreach (var card in controller.ui.cards)
            {
                if (card == null || card.evidenceId != evidenceId) continue;
                card.button.onClick.Invoke();
                return;
            }
            throw new Exception("Evidence card not found: " + evidenceId);
        }

        private static void AdvanceStory(StoryPlayer story)
        {
            var dialogue = UIRoot.Instance.Dialogue;
            var choices = UIRoot.Instance.DialoguePanel.transform.Find("Choices");
            if (choices != null && choices.gameObject.activeSelf)
            {
                if (!choicesCaptured)
                {
                    ValidateChoices(choices as RectTransform);
                    Capture("02b_Portrait_Choices.png");
                    choicesCaptured = true;
                    return;
                }
                dialogue.TriggerChoice(0);
                return;
            }
            if (dialogue.IsTyping)
            {
                dialogue.SkipTypewriter();
                return;
            }
            var advance = typeof(StoryPlayer).GetMethod("Advance", BindingFlags.Instance | BindingFlags.NonPublic);
            if (advance == null) throw new Exception("StoryPlayer.Advance unavailable.");
            advance.Invoke(story, null);
        }

        private static void ValidateChoices(RectTransform choices)
        {
            var shade = UIRoot.Instance.DialoguePanel.transform.Find("DialogueShade") as RectTransform;
            for (int i = 0; i < 3; i++)
            {
                var choice = choices.Find("Choice" + i) as RectTransform;
                if (choice == null || !choice.gameObject.activeSelf) continue;
                float top = choices.anchoredPosition.y + choices.rect.height + choice.anchoredPosition.y;
                float bottom = top - choice.rect.height;
                if (top > shade.rect.height + 1f || bottom < -1f)
                    throw new Exception("Choice extends outside compact dialogue: " + i);
                var label = choice.GetComponentInChildren<TMP_Text>();
                float width = label.GetPreferredValues(label.text, 0f, label.rectTransform.rect.height).x;
                if (width > label.rectTransform.rect.width + 1f)
                    throw new Exception("Choice label overflows its button: " + label.text);
            }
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
            var gameViewType = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView");
            if (gameViewType != null)
            {
                var window = EditorWindow.GetWindow(gameViewType);
                if (window != null) { window.Focus(); window.Repaint(); }
            }
            ScreenCapture.CaptureScreenshot(Folder + "/" + name);
            Debug.Log("[Embers Hospital Test] Captured " + name);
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
            if (SessionState.GetBool(HadSaveKey, false))
                File.WriteAllText(SaveSystem.Path, SessionState.GetString(SaveDataKey, ""));
            else if (File.Exists(SaveSystem.Path)) File.Delete(SaveSystem.Path);

            EditorSceneManager.playModeStartScene = null;
            PlayerSettings.runInBackground = SessionState.GetBool(PreviousBackgroundKey, true);
            EditorSceneManager.OpenScene(HospitalScene, OpenSceneMode.Single);
            File.WriteAllText(DoneFile, finalMessage);
            Debug.Log("[Embers Hospital Test] " + finalMessage);
        }
    }
}

