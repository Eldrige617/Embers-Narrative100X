using System;
using System.Collections.Generic;
using Embers.Data;
using Embers.UI;
using UnityEngine;

namespace Embers.Core
{
    /// <summary>
    /// 跨场景单例：持有存档状态、证据目录、场景流转和全局事件。
    /// 场景里放一个 GameManager 预制体即可；重复实例会在 Awake 中自毁。
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Data")]
        public EvidenceCatalog evidenceCatalog;

        [Header("Runtime")]
        [SerializeField] private GameState state = new GameState();

        public GameState State { get { return state; } }
        public EvidenceCatalog Catalog { get { return evidenceCatalog; } }
        public AudioDirector Audio { get; private set; }

        public event Action OnStateChanged;
        public event Action<EvidenceDefinition> OnEvidenceAdded;
        public event Action<string> OnToast;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            Audio = GetComponent<AudioDirector>();
            if (Audio == null) Audio = gameObject.AddComponent<AudioDirector>();

            var loaded = SaveSystem.Load();
            if (loaded != null) state = loaded;
            EnsureStarterEvidence();

            Audio.PlayRain();
        }

        private void Start()
        {
            if (Audio != null) Audio.PlayRain();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void OnApplicationQuit()
        {
            Save();
        }

        public void NewGame()
        {
            state = new GameState();
            EnsureStarterEvidence();
            state.currentChapter = SceneNames.Chapter01;
            Save();
            OnStateChanged?.Invoke();
            Toast("新的雨夜开始了。");
        }

        public void ContinueGame()
        {
            var loaded = SaveSystem.Load();
            if (loaded != null) state = loaded;
            EnsureStarterEvidence();
            OnStateChanged?.Invoke();
        }

        public void Save()
        {
            SaveSystem.Save(state);
        }

        private void EnsureStarterEvidence()
        {
            if (!state.HasEvidence("revolver"))
            {
                state.AddEvidence("revolver");
            }
        }

        public EvidenceDefinition GetEvidence(string id)
        {
            return evidenceCatalog != null ? evidenceCatalog.Get(id) : null;
        }

        public bool AddEvidence(string id, bool notify = true, bool save = true)
        {
            var def = GetEvidence(id);
            if (def == null)
            {
                Debug.LogWarning("[Embers] 未找到证据定义: " + id);
                return false;
            }

            if (!state.AddEvidence(id)) return false;
            OnEvidenceAdded?.Invoke(def);
            OnStateChanged?.Invoke();
            if (notify) Toast("获得证据：" + def.displayName);
            if (save) Save();
            return true;
        }

        public bool SubmitEvidence(string id, bool notify = true)
        {
            var def = GetEvidence(id);
            if (def == null) return false;
            if (!state.SubmitEvidence(id)) return false;
            OnStateChanged?.Invoke();
            if (notify) Toast("已提交：" + def.displayName);
            Save();
            return true;
        }

        public void SubmitRevolver()
        {
            if (state.revolverHandedIn) return;
            state.revolverHandedIn = true;
            OnStateChanged?.Invoke();
            Toast("已上交：父亲的旧左轮");
            Save();
        }

        public void AddTrust(int delta)
        {
            if (delta == 0) return;
            state.AddTrust(delta);
            OnStateChanged?.Invoke();
            Save();
        }

        public void SetFlag(string flag)
        {
            if (string.IsNullOrEmpty(flag)) return;
            state.SetFlag(flag);
            OnStateChanged?.Invoke();
            Save();
        }

        public bool CanUnlockB2()
        {
            if (evidenceCatalog == null) return false;
            if (state.trust < 50) return false;
            if (!state.revolverHandedIn) return false;

            foreach (var def in evidenceCatalog.Required)
            {
                if (def == null) continue;
                if (def.id == "revolver") continue;
                if (!state.HasEvidence(def.id)) return false;
                if (!state.HasSubmitted(def.id)) return false;
            }

            return true;
        }

        public void CompleteChapter(string chapterId)
        {
            Save();
            if (chapterId == SceneNames.Chapter03 || chapterId == "Chapter03_Warehouse")
            {
                state.currentChapter = "Ending";
                Save();
                if (SceneFlow.Instance != null) SceneFlow.Instance.LoadEnding();
                return;
            }

            var next = SceneNames.NextChapter(chapterId);
            state.currentChapter = next;
            Save();
            if (SceneFlow.Instance != null) SceneFlow.Instance.LoadChapter(next);
        }

        public void NotifyDeath()
        {
            state.deaths++;
            OnStateChanged?.Invoke();
            Save();
            Toast("你死了一次。检查点会把你拉回来。");
        }

        public void Toast(string message)
        {
            OnToast?.Invoke(message);
        }
    }
}
