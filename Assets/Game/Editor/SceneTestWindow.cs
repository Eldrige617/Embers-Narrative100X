// ============================================================
// 《余烬》EMBERS · 编辑器工具
// 文件：SceneTestWindow.cs
// 职责：不经过序章/章节流程，直接播放任意场景；可临时写入测试状态。
// 说明：带状态播放会备份当前存档，退出 Play 后自动恢复。
// ============================================================
using System;
using System.IO;
using Embers.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Embers.EditorTools
{
    public class SceneTestWindow : EditorWindow
    {
        private const string TestSaveFlag = "Embers.SceneTest.Active";
        private static readonly string BackupPath =
            Path.Combine(Application.dataPath, "../Library/EmbersSceneTestBackup.json");

        private static readonly string[] SceneNames =
        {
            "Boot",
            "Prologue",
            "Chapter01_Parking",
            "Chapter01_Casino",
            "Chapter02_Shop",
            "Chapter02_Storehouse",
            "Chapter02_Hospital",
            "Chapter02_Stronghold",
            "Chapter03_Warehouse",
            "Confrontation_01_Ghost",
            "Confrontation_02_Liang",
            "Confrontation_03_Zhou",
            "Ending"
        };

        private enum Preset
        {
            默认,
            序章,
            第一章,
            第二章小店,
            第二章货仓,
            第二章医院,
            第二章布场,
            第三章,
            结局A,
            结局B1,
            结局B2
        }

        private int sceneIndex;
        private Preset preset = Preset.默认;
        private bool writeTestState = true;

        [MenuItem("Embers/测试/场景测试窗口")]
        public static void Open()
        {
            GetWindow<SceneTestWindow>("场景测试");
        }

        [MenuItem("Embers/测试/恢复测试前存档")]
        public static void RestoreBackup()
        {
            if (!File.Exists(BackupPath))
            {
                Debug.Log("[SceneTest] 没有可恢复的测试备份。");
                return;
            }

            File.Copy(BackupPath, SaveSystem.Path, true);
            File.Delete(BackupPath);
            AssetDatabase.Refresh();
            Debug.Log("[SceneTest] 已恢复测试前存档。");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("场景直测", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "直接打开场景并进入 Play，不经过序章和章节流程。\n" +
                "带状态播放会临时覆盖存档，退出 Play 后自动恢复。",
                MessageType.Info);

            sceneIndex = EditorGUILayout.Popup("场景", sceneIndex, SceneNames);
            preset = (Preset)EditorGUILayout.EnumPopup("状态预设", preset);
            writeTestState = EditorGUILayout.Toggle("写入测试状态", writeTestState);

            EditorGUILayout.Space();
            if (GUILayout.Button("直接播放", GUILayout.Height(30)))
            {
                PlayScene(false);
            }

            if (GUILayout.Button("带状态播放", GUILayout.Height(30)))
            {
                PlayScene(true);
            }

            EditorGUILayout.Space();
            if (GUILayout.Button("恢复测试前存档"))
            {
                RestoreBackup();
            }

            EditorGUILayout.HelpBox(
                "直接播放不会修改存档；如果当前存档缺少证据，场景里的选项可能不可用。\n" +
                "带状态播放会按预设填充证据、信任和 flag。",
                MessageType.None);
        }

        private void PlayScene(bool applyState)
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("场景测试", "已经在 Play 模式中。", "好");
                return;
            }

            var active = EditorSceneManager.GetActiveScene();
            if (active.isDirty &&
                !EditorUtility.DisplayDialog("场景未保存", "当前场景有未保存修改，继续会丢失。", "继续", "取消"))
            {
                return;
            }

            var sceneName = SceneNames[sceneIndex];
            if (applyState && writeTestState)
            {
                BackupSave();
                var state = BuildState(preset, sceneName);
                SaveSystem.Save(state);
                SessionState.SetBool(TestSaveFlag, true);
                Debug.Log("[SceneTest] 写入测试状态: " + preset + " / " + sceneName);
            }

            EditorSceneManager.OpenScene("Assets/Game/Scenes/" + sceneName + ".unity", OpenSceneMode.Single);
            EditorApplication.isPlaying = true;
        }

        private static GameState BuildState(Preset preset, string sceneName)
        {
            var state = new GameState();
            state.currentChapter = ChapterForScene(sceneName);
            state.trust = 0;

            // 按章节进度补必要证据；可选证据不补。
            if (preset != Preset.序章 && preset != Preset.第一章)
            {
                state.AddEvidence("letter");
            }
            if (preset == Preset.第二章医院 || preset == Preset.第二章布场 ||
                preset == Preset.第三章 || preset == Preset.结局A ||
                preset == Preset.结局B1 || preset == Preset.结局B2)
            {
                state.AddEvidence("ledger");
                state.AddEvidence("tape");
                state.trust = 50;
            }
            if (preset == Preset.第二章布场 || preset == Preset.第三章)
            {
                state.SetFlag("ghost_talked");
                state.SetFlag("ghost_confrontation_complete");
                state.SetFlag("hospital_main_evidence_received");
                state.SetFlag("liang_final_talked");
            }
            if (preset == Preset.结局A) state.SetFlag("ending_a");
            if (preset == Preset.结局B1) state.SetFlag("ending_b1");
            if (preset == Preset.结局B2)
            {
                state.SetFlag("ending_b2");
                state.revolverHandedIn = true;
            }

            return state;
        }

        private static string ChapterForScene(string sceneName)
        {
            switch (sceneName)
            {
                case "Prologue": return "Prologue";
                case "Chapter01_Parking": return "Chapter01_Parking";
                case "Chapter01_Casino": return "Chapter01_Parking";
                case "Chapter02_Shop": return "Chapter02_Shop";
                case "Chapter02_Storehouse": return "Chapter02_Storehouse";
                case "Chapter02_Hospital": return "Chapter02_Hospital";
                case "Chapter02_Stronghold": return "Chapter02_Stronghold";
                case "Chapter03_Warehouse": return "Chapter03_Warehouse";
                case "Confrontation_01_Ghost": return "Confrontation_01_Ghost";
                case "Confrontation_02_Liang": return "Confrontation_02_Liang";
                case "Confrontation_03_Zhou": return "Confrontation_03_Zhou";
                case "Ending": return "Ending";
                default: return "Boot";
            }
        }

        private static void BackupSave()
        {
            var dir = Path.GetDirectoryName(BackupPath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

            if (File.Exists(SaveSystem.Path))
            {
                File.Copy(SaveSystem.Path, BackupPath, true);
                SessionState.SetBool("Embers.SceneTest.HadSave", true);
            }
            else
            {
                if (File.Exists(BackupPath)) File.Delete(BackupPath);
                SessionState.SetBool("Embers.SceneTest.HadSave", false);
            }
        }

        [InitializeOnLoadMethod]
        private static void HookPlayMode()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private static void OnPlayModeChanged(PlayModeStateChange change)
        {
            if (change != PlayModeStateChange.EnteredEditMode) return;
            if (!SessionState.GetBool(TestSaveFlag, false)) return;

            var hadSave = SessionState.GetBool("Embers.SceneTest.HadSave", false);
            if (hadSave && File.Exists(BackupPath))
            {
                File.Copy(BackupPath, SaveSystem.Path, true);
                File.Delete(BackupPath);
                Debug.Log("[SceneTest] 已恢复测试前存档。");
            }
            else if (!hadSave)
            {
                SaveSystem.Delete();
                Debug.Log("[SceneTest] 测试前没有存档，已删除测试存档。");
            }

            SessionState.SetBool(TestSaveFlag, false);
            SessionState.SetBool("Embers.SceneTest.HadSave", false);
        }
    }
}
