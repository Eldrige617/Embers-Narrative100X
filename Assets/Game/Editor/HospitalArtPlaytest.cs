using System;
using System.IO;
using System.Reflection;
using Embers.Story;
using Embers.UI;
using Embers.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Embers.EditorTools
{
    /// <summary>医院美术重构的实际运行验收，不修改场景或玩家存档。</summary>
    [InitializeOnLoad]
    public static class HospitalArtPlaytest
    {
        private const string RunningKey = "Embers.HospitalArtPlaytest.Running";
        private const string StepKey = "Embers.HospitalArtPlaytest.Step";
        private const string PreviousBackgroundKey = "Embers.HospitalArtPlaytest.PreviousBackground";
        private const string Folder = "E:/Embers-Unityv3.0/Assets/Screenshots";
        private const string DoneFile = Folder + "/Hospital_Art_Test_Done.txt";
        private static double nextTime;
        private static float startX;
        private static float injectedHorizontal;

        static HospitalArtPlaytest()
        {
            EditorApplication.update += Tick;
        }

        [MenuItem("Embers/Tests/Run Hospital Art Playtest")]
        public static void Run()
        {
            Directory.CreateDirectory(Folder);
            foreach (var file in Directory.GetFiles(Folder, "Hospital_Rebuilt_*.png")) File.Delete(file);
            File.WriteAllText(DoneFile, "RUNNING");
            SessionState.SetBool(RunningKey, true);
            SessionState.SetInt(StepKey, 0);
            SessionState.SetBool(PreviousBackgroundKey, PlayerSettings.runInBackground);
            PlayerSettings.runInBackground = true;
            nextTime = 0;
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(
                "Assets/Game/Scenes/Chapter02_Hospital.unity");
            EditorApplication.isPlaying = true;
        }

        private static void Tick()
        {
            if (!SessionState.GetBool(RunningKey, false) || !EditorApplication.isPlaying) return;
            var player = UnityEngine.Object.FindObjectOfType<PlayerMotor2D>();
            if (player != null && Mathf.Abs(injectedHorizontal) > 0.01f) SetHorizontal(player, injectedHorizontal);
            if (EditorApplication.timeSinceStartup < nextTime) return;
            var ui = UIRoot.Instance;
            if (ui == null || ui.HUDPanel == null || !ui.HUDPanel.activeSelf) return;
            if (player == null) return;

            int step = SessionState.GetInt(StepKey, 0);
            try
            {
                switch (step)
                {
                    case 0:
                        CloseAllStories();
                        Next(1, 0.8);
                        break;
                    case 1:
                        Capture("Hospital_Rebuilt_Location.png");
                        Next(2, 4.0);
                        break;
                    case 2:
                        startX = player.transform.position.x;
                        SetHorizontal(player, 1f);
                        Next(3, 0.75);
                        break;
                    case 3:
                        SetHorizontal(player, 0f);
                        if (player.transform.position.x <= startX + 0.5f)
                            throw new Exception("Player did not move right correctly.");
                        if (Mathf.Abs(player.transform.position.y + 4.10f) > 0.12f)
                            throw new Exception("Player left the intended floor height.");
                        Capture("Hospital_Rebuilt_Walk.png");
                        Next(4, 0.2);
                        break;
                    case 4:
                        SetHorizontal(player, -1f);
                        Next(5, 2.2);
                        break;
                    case 5:
                        SetHorizontal(player, 0f);
                        if (player.transform.position.x < 0.60f)
                            throw new Exception("Player crossed the hospital bed boundary.");
                        Capture("Hospital_Rebuilt_LeftBoundary.png");
                        Next(6, 0.2);
                        break;
                    case 6:
                        SetHorizontal(player, 1f);
                        Next(7, 3.2);
                        break;
                    case 7:
                        SetHorizontal(player, 0f);
                        if (player.transform.position.x > 8.40f)
                            throw new Exception("Player crossed the right corridor boundary.");
                        Capture("Hospital_Rebuilt_RightBoundary.png");
                        Finish("PASS: hospital floor, horizontal movement, bed exclusion, right boundary and UI verified.");
                        break;
                }
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Finish("FAIL: " + exception.Message);
            }
        }

        private static void SetHorizontal(PlayerMotor2D player, float value)
        {
            injectedHorizontal = value;
            var field = typeof(PlayerMotor2D).GetField("horizontal", BindingFlags.Instance | BindingFlags.NonPublic);
            if (field == null) throw new Exception("Player horizontal input field unavailable.");
            field.SetValue(player, value);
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
            File.WriteAllText(DoneFile, message);
            SessionState.SetBool(RunningKey, false);
            EditorApplication.isPlaying = false;
            EditorSceneManager.playModeStartScene = null;
            PlayerSettings.runInBackground = SessionState.GetBool(PreviousBackgroundKey, true);
        }
    }
}
