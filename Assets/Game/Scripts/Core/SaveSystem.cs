using System;
using System.IO;
using UnityEngine;

namespace Embers.Core
{
    public static class SaveSystem
    {
        private const string FileName = "embers_save.json";

        public static string Path
        {
            get { return System.IO.Path.Combine(Application.persistentDataPath, FileName); }
        }

        public static bool HasSave
        {
            get { return File.Exists(Path); }
        }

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

        public static void Delete()
        {
            if (HasSave) File.Delete(Path);
        }
    }
}
