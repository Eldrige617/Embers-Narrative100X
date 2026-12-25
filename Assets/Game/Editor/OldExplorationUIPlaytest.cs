using System;
using System.IO;
using System.Reflection;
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
    /// <summary>一次性的旧探索 UI 运行验收；只读预览，不写入玩家存档。</summary>
    [InitializeOnLoad]
    public static class OldExplorationUIPlaytest
    {
        private const string RunningKey = "Embers.OldUIPlaytest.Running";
        private const string StepKey = "Embers.OldUIPlaytest.Step";
        private const string PreviousBackgroundKey = "Embers.OldUIPlaytest.PreviousBackground";
        private const string Folder = "E:/Embers-Unityv3.0/Assets/Screenshots";
        private static double nextTime;

        static OldExplorationUIPlaytest()
        {
            EditorApplication.update += Tick;
        }

        [MenuItem("Embers/Tests/Run Old Exploration UI Playtest")]
        public static void Run()
        {
            Directory.CreateDirectory(Folder);
            foreach (var file in Directory.GetFiles(Folder, "OldUI_*.png")) File.Delete(file);
            File.WriteAllText(Folder + "/OldUI_Automated_Test_Done.txt", "RUNNING");
            SessionState.SetBool(RunningKey, true);
            SessionState.SetInt(StepKey, 0);
            SessionState.SetBool(PreviousBackgroundKey, PlayerSettings.runInBackground);
            PlayerSettings.runInBackground = true;
            nextTime = 0;
            EditorSceneManager.playModeStartScene = null;
            EditorApplication.isPlaying = true;
        }

        private static void Tick()
        {
            if (!SessionState.GetBool(RunningKey, false) || !EditorApplication.isPlaying) return;
            if (EditorApplication.timeSinceStartup < nextTime) return;
            var ui = UIRoot.Instance;
            if (ui == null || ui.HUDPanel == null || !ui.HUDPanel.activeSelf) return;

            int step = SessionState.GetInt(StepKey, 0);
            try
            {
                switch (step)
                {
                    case 0:
                        CloseAllStories();
                        Next(1, 1.5);
                        break;
                    case 1:
                        Capture("OldUI_Parking_Location.png");
                        Next(2, 6.0);
                        break;
                    case 2:
                        Capture("OldUI_Parking_Explore.png");
                        Next(3, 0.2);
                        break;
                    case 3:
                        MoveNearNpc();
                        Next(4, 1.2);
                        break;
                    case 4:
                        var prompt = ui.HUDPanel.transform.Find("PromptPanel");
                        if (prompt == null || !prompt.gameObject.activeSelf)
                            throw new Exception("World interaction prompt did not appear after entering the NPC trigger");
                        Capture("OldUI_Parking_WorldPrompt.png");
                        Next(5, 0.2);
                        break;
                    case 5:
                        PreviewEvidence();
                        Next(6, 0.6);
                        break;
                    case 6:
                        Capture("OldUI_Parking_EvidenceCard.png");
                        Next(7, 0.2);
                        break;
                    case 7:
                        ui.Dialogue.ShowLine(new StoryLine {
                            speaker = "沈烬",
                            text = "别站在我背后。雨能冲淡名字，却冲淡不了证据。"
                        });
                        Next(8, 2.0);
                        break;
                    case 8:
                        Capture("OldUI_Parking_Dialogue.png");
                        Next(9, 0.2);
                        break;
                    case 9:
                        SceneManager.LoadScene("Assets/Game/Scenes/Chapter02_Hospital.unity");
                        Next(10, 2.2);
                        break;
                    case 10:
                        CloseAllStories();
                        Next(11, 0.6);
                        break;
                    case 11:
                        Capture("OldUI_Hospital.png");
                        Next(12, 0.2);
                        break;
                    case 12:
                        SceneManager.LoadScene("Assets/Game/Scenes/Chapter03_Warehouse.unity");
                        Next(13, 2.2);
                        break;
                    case 13:
                        CloseAllStories();
                        Next(14, 0.6);
                        break;
                    case 14:
                        Capture("OldUI_Warehouse.png");
                        Next(15, 1.2);
                        break;
                    case 15:
                        Finish("PASS: parking exploration, world prompt, evidence card, dialogue, hospital and warehouse captured.");
                        break;
                }
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Finish("FAIL: " + exception.Message);
            }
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
            Debug.Log("[Embers UI Test] Captured " + name);
        }

        private static void CloseAllStories()
        {
            foreach (var story in UnityEngine.Object.FindObjectsOfType<StoryPlayer>())
            {
                if (!story.IsPlaying) continue;
                var method = typeof(StoryPlayer).GetMethod("ReturnToExploration", BindingFlags.Instance | BindingFlags.NonPublic);
                if (method != null) method.Invoke(story, null);
            }
        }

        private static void MoveNearNpc()
        {
            Interactable selected = null;
            foreach (var item in UnityEngine.Object.FindObjectsOfType<Interactable>())
                if (item.prompt.Contains("鬼哥")) { selected = item; break; }
            if (selected == null) throw new Exception("Ghost NPC interaction missing in parking scene");
            var player = UnityEngine.Object.FindObjectOfType<PlayerMotor2D>();
            if (player == null) throw new Exception("Player missing in parking scene");
            player.transform.position = selected.transform.position + Vector3.right * 0.35f;
            Physics2D.SyncTransforms();
            var playerCollider = player.GetComponent<Collider2D>();
            if (playerCollider != null) selected.SendMessage("OnTriggerEnter2D", playerCollider, SendMessageOptions.DontRequireReceiver);
        }

        private static void PreviewEvidence()
        {
            var gm = Embers.Core.GameManager.Instance;
            if (gm == null || gm.Catalog == null) throw new Exception("Evidence catalog unavailable");
            EvidenceDefinition definition = null;
            foreach (var item in gm.Catalog.evidence)
                if (item != null) { definition = item; break; }
            if (definition == null) throw new Exception("No evidence definition available");
            UIRoot.Instance.ToastUI.ShowEvidence(definition);
        }

        private static void DisableGameViewGizmos()
        {
            var gameViewType = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView");
            if (gameViewType == null) return;
            var window = EditorWindow.GetWindow(gameViewType);
            if (window == null) return;
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var gizmos = gameViewType.GetField("m_Gizmos", flags);
            if (gizmos != null) gizmos.SetValue(window, false);
            var showGizmos = gameViewType.GetField("m_ShowGizmos", flags);
            if (showGizmos != null) showGizmos.SetValue(window, false);
            window.Repaint();
        }

        private static void Finish(string message)
        {
            File.WriteAllText(Folder + "/OldUI_Automated_Test_Done.txt", message);
            SessionState.SetBool(RunningKey, false);
            EditorApplication.isPlaying = false;
            PlayerSettings.runInBackground = SessionState.GetBool(PreviousBackgroundKey, true);
        }
    }
}
