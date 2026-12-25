using System.Collections.Generic;
using Embers.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Embers.Confrontation
{
    /// <summary>
    /// Rules only. Backgrounds, portraits, cards and panels are serialized scene objects.
    /// Test mode uses an isolated local state; production mode reads and saves the original GameState.
    /// </summary>
    public sealed class ConfrontationController : MonoBehaviour
    {
        [Header("Data and editable UI")]
        public ConfrontationDefinition definition;
        public ConfrontationUI ui;

        [Header("Story return — filled automatically when launched from a chapter")]
        public string returnSceneName = "";
        public string returnNodeId = "";

        private static bool storyLaunchPending;
        private static string pendingOpponentId;
        private static string pendingConfrontationScene;
        private static string pendingReturnScene;
        private static string pendingReturnNode;
        private static string completedReturnNode;

        [Header("Isolated demo state — does not touch the original save")]
        public bool testMode = true;
        public List<string> testEvidence = new List<string> { "letter", "ledger", "tape", "receipt", "tip", "roster", "revolver" };
        [Range(0, 100)] public int testTrust = 60;
        public bool testRevolverAlreadyHandedIn;

        [Header("Optional serialized audio")]
        public AudioSource sfxSource;
        public AudioClip cardSfx;
        public AudioClip cardHoverSfx;
        public AudioClip briefcaseOpenSfx;
        public AudioClip successSfx;
        public AudioClip failureSfx;
        public AudioClip revolverSfx;
        public AudioSource ambienceSource;
        public AudioClip ambienceLoop;
        [Range(0, 1)] public float sfxVolume = 0.55f;
        [Range(0, 1)] public float hoverVolume = 0.22f;

        private static readonly HashSet<string> DemoFlags = new HashSet<string>();
        private static bool demoRevolverHandedIn;
        private static bool demoInitialized;
        private ConfrontationRecord record;

        public ConfrontationDefinition Definition { get { return definition; } }
        public bool TestMode { get { return testMode; } }
        public int Score { get { return record != null ? record.score : 0; } }
        public int PlaysUsed { get { return record != null ? record.playsUsed : 0; } }
        public bool IsResolved { get { return record != null && record.resolved; } }
        public bool IsSuccess { get { return record != null && record.success; } }
        public bool HasStoryReturn { get { return !testMode && !string.IsNullOrEmpty(returnSceneName); } }

        /// <summary>
        /// 从正式剧情进入卡牌。场景资产仍保留独立测试模式，只有经此入口启动时才读取原存档。
        /// </summary>
        public static void LaunchFromStory(string opponentId, string confrontationScene,
            string returnScene, string returnNode)
        {
            pendingOpponentId = opponentId;
            pendingConfrontationScene = confrontationScene;
            pendingReturnScene = returnScene;
            pendingReturnNode = returnNode;
            storyLaunchPending = true;

            if (SceneFlow.Instance != null) SceneFlow.Instance.Load(confrontationScene);
            else SceneManager.LoadScene(confrontationScene);
        }

        /// <summary>医院读取并消费一次返回节点，避免重复进入后续对白。</summary>
        public static string ConsumeStoryReturnNode()
        {
            string value = completedReturnNode;
            completedReturnNode = null;
            return value;
        }

        private void Awake()
        {
            EnsureSingleEventSystem();
            if (!storyLaunchPending || definition == null || definition.opponentId != pendingOpponentId) return;

            testMode = false;
            returnSceneName = pendingReturnScene;
            returnNodeId = pendingReturnNode;
            storyLaunchPending = false;
            pendingOpponentId = null;
            pendingConfrontationScene = null;
            pendingReturnScene = null;
            pendingReturnNode = null;
        }

        private void EnsureSingleEventSystem()
        {
            var systems = FindObjectsOfType<UnityEngine.EventSystems.EventSystem>(true);
            var localScene = gameObject.scene;
            UnityEngine.EventSystems.EventSystem external = null;
            UnityEngine.EventSystems.EventSystem firstLocal = null;
            foreach (var system in systems)
            {
                if (system.gameObject.scene == localScene)
                {
                    if (firstLocal == null) firstLocal = system;
                }
                else if (external == null && system.enabled && system.gameObject.activeInHierarchy)
                    external = system;
            }

            if (external != null)
            {
                // 正式切场：保留原项目常驻输入系统，本场景的备用节点不启用。
                foreach (var system in systems)
                    if (system.gameObject.scene == localScene) system.gameObject.SetActive(false);
                return;
            }

            // 独立打开卡牌场景：没有外部输入系统，启用自己的可编辑 EventSystem。
            if (firstLocal != null) firstLocal.gameObject.SetActive(true);
            bool keep = true;
            foreach (var system in systems)
            {
                if (system.gameObject.scene != localScene) continue;
                if (keep && system == firstLocal) { keep = false; continue; }
                if (system != firstLocal) system.gameObject.SetActive(false);
            }
        }

        private void Start()
        {
            if (definition == null || ui == null)
            {
                Debug.LogError("[Confrontation] Definition or editable UI reference is missing.", this);
                enabled = false;
                return;
            }

            if (testMode)
            {
                if (!demoInitialized)
                {
                    DemoFlags.Clear();
                    demoRevolverHandedIn = testRevolverAlreadyHandedIn;
                    demoInitialized = true;
                }
                record = NewRecord();
            }
            else
            {
                var manager = GameManager.Instance;
                if (manager == null)
                {
                    Debug.LogError("[Confrontation] Production mode requires GameManager.", this);
                    enabled = false;
                    return;
                }
                record = manager.State.GetConfrontation(definition.opponentId);
            }
            ui.Bind(this);
            // 对峙场景有自己的雨声；停掉章节探索的环境底噪，避免叠加。
            if (GameManager.Instance != null && GameManager.Instance.Audio != null)
                GameManager.Instance.Audio.StopSceneBed();
            if (ambienceSource != null && ambienceLoop != null)
            {
                ambienceSource.clip = ambienceLoop;
                ambienceSource.loop = true;
                if (!ambienceSource.isPlaying) ambienceSource.Play();
            }
            PlaySfx(briefcaseOpenSfx);
        }

        private void Update()
        {
            if (record == null) return;
            for (int i = 0; i < ui.cards.Length && i < 7; i++)
            {
                if (!CanUseEvidenceShortcut(i) || !Input.GetKeyDown(KeyCode.Alpha1 + i)) continue;
                ui.ShowEvidenceDetails(ui.cards[i]);
                PlayEvidence(ui.cards[i].evidenceId);
            }
            if (testMode && Input.GetKeyDown(KeyCode.R)) ResetEncounter();
        }

        public bool CanUseEvidenceShortcut(int index)
        {
            if (record == null || record.resolved || ui == null || ui.cards == null ||
                index < 0 || index >= ui.cards.Length || ui.cards[index] == null) return false;
            var card = ui.cards[index];
            return card.gameObject.activeSelf && OwnsEvidence(card.evidenceId) && !HasUsed(card.evidenceId);
        }

        private ConfrontationRecord NewRecord()
        {
            return new ConfrontationRecord { opponentId = definition.opponentId };
        }

        public void PlayEvidence(string evidenceId)
        {
            if (record == null || record.resolved) return;
            var reaction = definition.GetReaction(evidenceId);
            if (reaction == null)
            {
                ui.ShowReaction("这张牌尚未配置对当前角色的效果。");
                return;
            }
            if (IsRevolverHandedIn(evidenceId))
            {
                ui.ShowReaction("左轮已经交给梁警官，不能再作为特殊牌出示。");
                return;
            }
            if (!OwnsEvidence(evidenceId))
            {
                ui.ShowReaction("你还没有这件证据。先在探索流程中找到它。");
                return;
            }
            if (record.usedEvidenceIds.Contains(evidenceId))
            {
                ui.ShowReaction("这件证据在本场已经出示过，换一张或结束对峙。");
                return;
            }
            if (record.playsUsed >= definition.maxPlays)
            {
                ResolveEncounter();
                return;
            }

            record.usedEvidenceIds.Add(evidenceId);
            record.playsUsed++;
            record.score = Mathf.Clamp(record.score + reaction.delta, 0, 100);

            if (reaction.submitEvidence && !testMode && GameManager.Instance != null)
                GameManager.Instance.SubmitEvidence(evidenceId);
            if (reaction.submitRevolver)
            {
                if (testMode) demoRevolverHandedIn = true;
                else if (GameManager.Instance != null) GameManager.Instance.SubmitRevolver();
            }
            if (!string.IsNullOrEmpty(reaction.setFlag)) SetFlag(reaction.setFlag);

            string sign = reaction.delta > 0 ? "+" : "";
            ui.ShowReaction(reaction.response + "\n" + definition.psychologyLabel + " " + sign + reaction.delta);
            PlaySfx(cardSfx);
            SaveProgress();

            if (!string.IsNullOrEmpty(reaction.immediateEndingFlag))
            {
                record.resolved = true;
                record.success = false;
                SetFlag("revolver_revealed");
                SaveProgress();
                PlaySfx(revolverSfx);
                ChooseEnding(reaction.immediateEndingFlag);
                return;
            }
            if (record.score >= definition.targetScore || record.playsUsed >= definition.maxPlays)
                ResolveEncounter();
            else ui.Refresh();
        }

        public void FinishEncounter()
        {
            if (record == null || record.resolved) return;
            ResolveEncounter();
        }

        private void ResolveEncounter()
        {
            record.resolved = true;
            record.success = record.score >= definition.targetScore;
            SetFlag(definition.opponentId + "_confrontation_complete");
            SetFlag(definition.opponentId + (record.success ? "_confrontation_success" : "_confrontation_failure"));
            SetFlag(record.success ? definition.successFlag : definition.failureFlag);
            if (record.success)
            {
                if (definition.opponentId == "ghost")
                {
                    SetFlag("ghost_talked");
                    SetFlag("ghost_warning");
                }
                else if (definition.opponentId == "liang") SetFlag("police_support");
                else if (definition.opponentId == "zhou") SetFlag("zhou_suppressed");
            }
            SaveProgress();
            PlaySfx(record.success ? successSfx : failureSfx);
            ui.ShowResult(record.success, record.success ? definition.successText : definition.failureText);
        }

        public void ResetEncounter()
        {
            if (!testMode || record == null) return;
            record = NewRecord();
            DemoFlags.Remove(definition.opponentId + "_confrontation_complete");
            DemoFlags.Remove(definition.opponentId + "_confrontation_success");
            DemoFlags.Remove(definition.opponentId + "_confrontation_failure");
            DemoFlags.Remove(definition.successFlag);
            DemoFlags.Remove(definition.failureFlag);
            if (definition.opponentId == "ghost")
            {
                DemoFlags.Remove("ghost_talked");
                DemoFlags.Remove("ghost_warning");
            }
            else if (definition.opponentId == "liang")
            {
                DemoFlags.Remove("police_support");
                demoRevolverHandedIn = testRevolverAlreadyHandedIn;
            }
            else if (definition.opponentId == "zhou")
            {
                DemoFlags.Remove("zhou_suppressed");
                DemoFlags.Remove("revolver_revealed");
            }
            ui.resultPanel.SetActive(false);
            ui.dialogueText.text = definition.openingText;
            ui.reactionText.text = "本场已重置。选择一张证据开始对峙。";
            ui.Refresh();
        }

        public void GoNext()
        {
            if (SceneFlow.IsTransitioning) return;
            if (HasStoryReturn)
            {
                completedReturnNode = returnNodeId;
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.State.currentChapter = returnSceneName;
                    GameManager.Instance.Save();
                }
                if (SceneFlow.Instance != null) SceneFlow.Instance.Load(returnSceneName);
                else SceneManager.LoadScene(returnSceneName);
                return;
            }

            if (testMode && definition.opponentId == "zhou")
            {
                DemoFlags.Clear();
                demoRevolverHandedIn = testRevolverAlreadyHandedIn;
            }
            if (!string.IsNullOrEmpty(definition.nextSceneName))
                SceneManager.LoadScene(definition.nextSceneName);
        }

        public bool CanChooseB2()
        {
            if (record == null || !record.success || !HasFlag("police_support")) return false;
            if (!testMode)
                return GameManager.Instance != null && GameManager.Instance.CanUnlockB2();
            return testTrust >= 50 && demoRevolverHandedIn &&
                   testEvidence.Contains("letter") && testEvidence.Contains("ledger") && testEvidence.Contains("tape");
        }

        public void ChooseEnding(string endingFlag)
        {
            if (endingFlag == "ending_b2" && !CanChooseB2())
            {
                ui.ShowReaction("警方路线尚未解锁：检查压制、布场、信任、证据链和左轮状态。 ");
                return;
            }
            SetFlag(endingFlag);
            if (testMode)
            {
                ui.ShowEndingPreview(endingFlag);
                return;
            }
            SaveProgress();
            if (SceneFlow.Instance != null) SceneFlow.Instance.LoadEnding();
            else SceneManager.LoadScene(SceneNames.Ending);
        }

        public bool OwnsEvidence(string evidenceId)
        {
            if (IsRevolverHandedIn(evidenceId)) return false;
            if (testMode) return testEvidence.Contains(evidenceId);
            return GameManager.Instance != null && GameManager.Instance.State.HasEvidence(evidenceId);
        }

        public bool HasUsed(string evidenceId)
        {
            return record != null && record.usedEvidenceIds.Contains(evidenceId);
        }

        public bool IsRevolverHandedIn(string evidenceId)
        {
            if (evidenceId != "revolver") return false;
            if (testMode) return demoRevolverHandedIn;
            return GameManager.Instance != null && GameManager.Instance.State.revolverHandedIn;
        }

        private bool HasFlag(string flag)
        {
            if (string.IsNullOrEmpty(flag)) return false;
            if (testMode) return DemoFlags.Contains(flag);
            return GameManager.Instance != null && GameManager.Instance.State.HasFlag(flag);
        }

        private void SetFlag(string flag)
        {
            if (string.IsNullOrEmpty(flag)) return;
            if (testMode) DemoFlags.Add(flag);
            else if (GameManager.Instance != null) GameManager.Instance.SetFlag(flag);
        }

        private void SaveProgress()
        {
            if (!testMode && GameManager.Instance != null) GameManager.Instance.Save();
        }

        public void PlayCardHoverSfx()
        {
            if (sfxSource != null && cardHoverSfx != null) sfxSource.PlayOneShot(cardHoverSfx, hoverVolume);
        }

        private void PlaySfx(AudioClip clip)
        {
            if (sfxSource != null && clip != null) sfxSource.PlayOneShot(clip, sfxVolume);
        }

        public string GetDebugSnapshot()
        {
            return "opponent=" + definition.opponentId + "; score=" + Score + "; plays=" + PlaysUsed +
                   "; resolved=" + IsResolved + "; success=" + IsSuccess + "; revolverHandedIn=" +
                   demoRevolverHandedIn + "; canB2=" + CanChooseB2() + "; testMode=" + testMode;
        }
    }
}

