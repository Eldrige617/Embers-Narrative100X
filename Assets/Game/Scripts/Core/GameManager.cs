// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：GameManager.cs
// 职责：全局游戏状态与流程单例：存档、证据、信任、章节、结局。
// 说明：挂在 GameManager.prefab 上，DontDestroyOnLoad；场景里的重复实例会自毁。
// ============================================================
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
        // 全局唯一实例：切场景不销毁；重复实例会在 Awake 中自毁。
        public static GameManager Instance { get; private set; }

        // 证据总表：运行时通过它把 id 映射到名称、来源、是否必要。
        [Header("Data")]
        public EvidenceCatalog evidenceCatalog;

        // 当前存档数据：信任、证据、flag、死亡数、当前章节。
        [Header("Runtime")]
        [SerializeField] private GameState state = new GameState();

        // 只读访问当前状态；修改请走 AddEvidence / AddTrust / SetFlag 等 API。
        public GameState State { get { return state; } }
        public EvidenceCatalog Catalog { get { return evidenceCatalog; } }
        public AudioDirector Audio { get; private set; }

        // UI 订阅这些事件刷新 HUD / 证据面板，避免每帧轮询。
        public event Action OnStateChanged;
        public event Action<EvidenceDefinition> OnEvidenceAdded;
        public event Action<string> OnToast;

        // Awake：建立单例、加载存档、确保初始左轮、启动雨声。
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

        // Start：场景开始后再补一次雨声，避免音频源尚未初始化。
        private void Start()
        {
            if (Audio != null) Audio.PlayRain();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        // 退出游戏时自动保存，避免丢进度。
        private void OnApplicationQuit()
        {
            Save();
        }

        // 新游戏：重置全部状态，从第一章开始。
        public void NewGame()
        {
            state = new GameState();
            EnsureStarterEvidence();
            state.currentChapter = SceneNames.Prologue;
            Save();
            OnStateChanged?.Invoke();
            if (Audio != null) Audio.PlayRain();
            Toast("新的雨夜开始了。");
        }

        // 继续游戏：从 JSON 存档恢复；没有存档时保持当前状态。
        public void ContinueGame()
        {
            var loaded = SaveSystem.Load();
            if (loaded != null) state = loaded;
            EnsureStarterEvidence();

            // 已经看完结局的存档不再把玩家送回 Ending 场景，
            // 否则标题界面的“继续”看起来就像“点开始却进结尾”。
            if (state.currentChapter == SceneNames.Ending || state.currentChapter == "Ending")
            {
                state = new GameState();
                EnsureStarterEvidence();
                state.currentChapter = SceneNames.Prologue;
                Save();
                OnStateChanged?.Invoke();
                Toast("上一条时间线已经结束。新的雨夜开始了。");
                return;
            }

            OnStateChanged?.Invoke();
        }

        // 手动保存；大多数状态修改 API 内部会自动调用。
        public void Save()
        {
            SaveSystem.Save(state);
        }

        // 左轮是父亲遗物，开局就在身上，不需要玩家拾取。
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

        // 获得证据：持有与提交分开；重复获得会返回 false。
        public bool AddEvidence(string id, bool notify = true, bool save = true)
        {
            var def = GetEvidence(id);
            if (def == null)
            {
                Debug.LogWarning("[Embers] 未找到证据定义: " + id);
                return false;
            }

            if (!state.AddEvidence(id)) return false;
            if (Audio != null)
            {
                if (id == "tape") Audio.PlayTape();
                else if (id != "revolver") Audio.PlayPaperPickup();
            }
            OnEvidenceAdded?.Invoke(def);
            OnStateChanged?.Invoke();
            if (notify) Toast("获得证据：" + def.displayName);
            if (save) Save();
            return true;
        }

        // 提交证据：只有已持有的证据才能提交；提交后不可撤销。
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

        // 上交左轮：B2 的前置条件之一。
        public void SubmitRevolver()
        {
            if (state.revolverHandedIn) return;
            state.revolverHandedIn = true;
            OnStateChanged?.Invoke();
            Toast("已上交：父亲的旧左轮");
            Save();
        }

        // 修改信任值，GameState 会自动限制在 0–100。
        public void AddTrust(int delta)
        {
            if (delta == 0) return;
            state.AddTrust(delta);
            OnStateChanged?.Invoke();
            Save();
        }

        // 写入剧情 flag；用于检查点、NPC 前置、结局标记。
        public void SetFlag(string flag)
        {
            if (string.IsNullOrEmpty(flag)) return;
            state.SetFlag(flag);
            OnStateChanged?.Invoke();
            Save();
        }

        // 清除一次性流程标记；状态没有变化时不重复写存档。
        public void ClearFlag(string flag)
        {
            if (!state.ClearFlag(flag)) return;
            OnStateChanged?.Invoke();
            Save();
        }

        // B2 条件：信任 ≥ 50 + 左轮已上交 + 持有三件必要证据。
        // 最终选择会统一提交证据，所以这里检查“持有”，不要求提前提交。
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
            }

            return true;
        }

        // 章节完成：保存状态，第三章结束后进入 Ending，否则进入下一章。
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
            if (!CanEnterChapter(next))
            {
                Toast("证据还不齐。先确认该拿的东西都拿到了。");
                return;
            }

            state.currentChapter = next;
            Save();
            if (SceneFlow.Instance != null) SceneFlow.Instance.LoadChapter(next);
        }

        // 章节解锁只看“持有”，不要求提交；可选证据永远不卡章。
        public bool CanEnterChapter(string chapterId)
        {
            switch (chapterId)
            {
                case "Chapter02_Shop":
                    return state.HasEvidence("letter");
                case "Chapter02_Hospital":
                case "Chapter03_Warehouse":
                    return state.HasEvidence("ledger") && state.HasEvidence("tape");
                default:
                    return true;
            }
        }

        // 死亡计数 + 自动保存；重生由 PlayerMotor2D 负责。
        public void NotifyDeath()
        {
            state.deaths++;
            OnStateChanged?.Invoke();
            Save();
            Toast("你死了一次。检查点会把你拉回来。");
        }

        // 通过事件把短提示交给 ToastUI，避免 GameManager 直接依赖 UI 布局。
        public void Toast(string message)
        {
            OnToast?.Invoke(message);
        }
    }
}

