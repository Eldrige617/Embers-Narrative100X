// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：SaveSystem.cs
// 职责：JSON 存档读写：persistentDataPath/embers_save.json。
// 说明：只处理文件与序列化，不修改游戏状态。
// ============================================================
using System;
using System.IO;
using UnityEngine;

namespace Embers.Core
{
    public static class SaveSystem
    {
        // 存档文件名固定，方便定位与手动删除。
        private const string FileName = "embers_save.json";

        // 实际路径：Windows 下通常在 AppData/LocalLow/Group X/余烬 Embers。
        public static string Path
        {
            get { return System.IO.Path.Combine(Application.persistentDataPath, FileName); }
        }

        // 标题界面的“继续”按钮根据它决定是否可点。
        public static bool HasSave
        {
            get { return File.Exists(Path); }
        }

        // 写 JSON；失败只警告，不打断游戏。
        public static void Save(GameState state)
        {
            if (state == null) return;
            try
            {
                File.WriteAllText(Path, JsonUtility.ToJson(state, true));
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Embers] 存档失败: " + e.Message);
            }
        }

        // 读 JSON；对旧存档做空列表修复，避免 NullReference。
        public static GameState Load()
        {
            if (!HasSave) return null;
            try
            {
                var json = File.ReadAllText(Path);
                var state = JsonUtility.FromJson<GameState>(json);
                if (state == null) return null;
                if (state.evidenceOwned == null) state.evidenceOwned = new System.Collections.Generic.List<string>();
                if (state.evidenceSubmitted == null) state.evidenceSubmitted = new System.Collections.Generic.List<string>();
                if (state.flags == null) state.flags = new System.Collections.Generic.List<string>();
                return state;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Embers] 读档失败: " + e.Message);
                return null;
            }
        }

        // 删除存档；菜单 Embers/3 会调用。
        public static void Delete()
        {
            if (HasSave) File.Delete(Path);
        }
    }
}
