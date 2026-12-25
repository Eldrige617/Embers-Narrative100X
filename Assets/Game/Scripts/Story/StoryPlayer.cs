// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：StoryPlayer.cs
// 职责：剧情播放器：按 StoryChapter 节点推进台词、选项与节点效果。
// 说明：挂在章节场景的 StoryPlayer 物体上；第一章由 Interactable 启动，二/三章自动播放。
// ============================================================
using System.Collections;
using Embers.Core;
using Embers.Data;
using Embers.UI;
using Embers.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Embers.Story
{
    /// <summary>
    /// 章节驱动器：读取 StoryChapter 数据，逐句播放，处理选项、证据、信任与章节切换。
    /// 不依赖具体 UI 布局，只通过 UIRoot 找到常驻 DialogueUI。
    /// </summary>
    public class StoryPlayer : MonoBehaviour
    {
        // 也可以只填 chapterId，运行时从 Resources/Story 加载。
        public StoryChapter chapter;
        public string chapterId;
        // 第一章由 Interactable 启动；二、三章保持 true 自动播放。
        public bool autoStart = true;
        public bool autoBindUi = true;
        // 对峙返回时由 ConfrontationStoryReturn 设置，避免重播本章 intro。
        public bool suppressIntro;
        // 序章/片头：隐藏 HUD 与暂停/证据入口，只保留对话框。
        public bool hideHud;

        private GameManager gm;
        private DialogueUI dialogue;
        private StoryNode node;
        private int lineIndex;
        private bool waitingChoice;
        private bool started;

        // 给 Interactable 判断“当前是否正在对话”，防止二次交互。
        public bool IsPlaying { get { return started; } }

        // Start：加载章节、绑定 HUD，再决定是否自动开始。
        private void Start()
        {
            gm = GameManager.Instance;
            if (gm == null)
            {
                Debug.LogError("[Embers] 场景缺少 GameManager。");
                enabled = false;
                return;
            }

            if (chapter == null && !string.IsNullOrEmpty(chapterId))
            {
                chapter = Resources.Load<StoryChapter>("Story/" + chapterId);
            }
            if (chapter == null)
            {
                Debug.LogError("[Embers] StoryPlayer 没有指定 StoryChapter / chapterId。");
                enabled = false;
                return;
            }

            if (autoBindUi && UIRoot.Instance != null)
            {
                if (hideHud) UIRoot.Instance.ShowCinematic();
                else
                {
                    UIRoot.Instance.BindChapter(chapter);
                    // 显式同步一次地点/目标，避免常驻 HUD 保留上一章的目标文字。
                    UIRoot.Instance.SetLocation(chapter.location, chapter.objective);
                }
                dialogue = UIRoot.Instance.Dialogue;
            }
            if (dialogue == null)
            {
                Debug.LogError("[Embers] 场景缺少 UIRoot / DialogueUI。");
                enabled = false;
                return;
            }

            if (gm.Audio != null)
                gm.Audio.PlaySceneBed(SceneManager.GetActiveScene().name);

            if (autoStart)
                BeginAtNode(chapter.startNodeId);
            else if (!suppressIntro && !string.IsNullOrEmpty(chapter.introNodeId))
                BeginAtNode(chapter.introNodeId);
        }

        /// <summary>由 Interactable 调用：从指定节点开始播放，且只允许开始一次。</summary>
        // 外部启动入口：一次对话只允许开始一次；结束后 started 会复位。
        public void BeginAtNode(string nodeId)
        {
            if (started) return;
            started = true;
            // 开场自白/NPC 对话开始时锁住玩家；ReturnToExploration 会恢复。
            var player = FindObjectOfType<PlayerMotor2D>();
            if (player != null) player.SetControl(false);
            if (UIRoot.Instance != null) UIRoot.Instance.HidePrompt();
            EnterNode(string.IsNullOrEmpty(nodeId) ? chapter.startNodeId : nodeId);
        }

        // Update：数字键选项、R 重置、Space/点击推进；暂停时完全不接收输入。
        private void Update()
        {
            if (!started || dialogue == null) return;
            if (Time.timeScale <= 0f) return;

            if (Input.GetKeyDown(KeyCode.R))
            {
                RestartCurrentNode();
                return;
            }

            if (waitingChoice)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1)) dialogue.TriggerChoice(0);
                else if (Input.GetKeyDown(KeyCode.Alpha2)) dialogue.TriggerChoice(1);
                else if (Input.GetKeyDown(KeyCode.Alpha3)) dialogue.TriggerChoice(2);
                return;
            }

            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                if (dialogue.IsTyping) dialogue.SkipTypewriter();
                else Advance();
            }
        }

        // 进入节点：先执行进入效果（发证据/加信任/设 flag/音效），再播第一句。
        private void EnterNode(string id)
        {
            node = chapter.GetNode(id);
            lineIndex = 0;
            waitingChoice = false;

            if (node == null)
            {
                CompleteChapter();
                return;
            }

            ApplyEnterEffects();
            ShowNext();
        }

        // 节点进入效果集中在这里，方便策划只改数据、不改代码。
        private void ApplyEnterEffects()
        {
            if (node == null || gm == null) return;
            if (node.enterGrantEvidenceIds != null)
            {
                foreach (var id in node.enterGrantEvidenceIds)
                    if (!string.IsNullOrEmpty(id)) gm.AddEvidence(id);
            }
            if (node.enterTrustDelta != 0) gm.AddTrust(node.enterTrustDelta);
            if (!string.IsNullOrEmpty(node.enterSetFlag)) gm.SetFlag(node.enterSetFlag);
            if (!string.IsNullOrEmpty(node.enterSfx) && gm.Audio != null)
            {
                if (node.enterSfx == "gunshot") gm.Audio.PlayGunshot();
                else if (node.enterSfx == "rain_stop") gm.Audio.StopRain();
            }
        }

        // 推进顺序：台词 → 选项 → nextNodeId → 结束节点。
        private void ShowNext()
        {
            if (lineIndex < node.lines.Count)
            {
                var line = node.lines[lineIndex];
                lineIndex++;
                dialogue.ShowLine(line);
                return;
            }

            if (node.choices.Count > 0)
            {
                waitingChoice = true;
                dialogue.ShowChoices(node.choices, OnChoice);
                return;
            }

            if (!string.IsNullOrEmpty(node.nextNodeId))
            {
                EnterNode(node.nextNodeId);
                return;
            }

            FinishNode();
        }

        private void Advance()
        {
            if (dialogue.IsTyping)
            {
                dialogue.SkipTypewriter();
                return;
            }
            ShowNext();
        }

        // 选项结算：信任、提交证据、上交左轮、设置 flag，然后跳转。
        private void OnChoice(int index)
        {
            if (node == null || index < 0 || index >= node.choices.Count) return;
            var c = node.choices[index];
            waitingChoice = false;

            if (c.trustDelta != 0) gm.AddTrust(c.trustDelta);
            if (c.submitRevolver) gm.SubmitRevolver();
            if (c.submitEvidenceIds != null)
            {
                foreach (var id in c.submitEvidenceIds)
                    if (!string.IsNullOrEmpty(id)) gm.SubmitEvidence(id);
            }
            if (!string.IsNullOrEmpty(c.setFlag)) gm.SetFlag(c.setFlag);

            if (!string.IsNullOrEmpty(c.nextNodeId)) EnterNode(c.nextNodeId);
            else FinishNode();
        }

        // 节点结束：returnToExploration 的节点回探索，其余完成整章。
        private void FinishNode()
        {
            if (node != null && node.returnToExploration)
            {
                ReturnToExploration();
                return;
            }
            CompleteChapter();
        }

        /// <summary>R 重置当前节点：不重复执行 enter 效果，避免重复拿证据/加信任。</summary>
        // R 重置当前节点：只重置播放位置，不重复执行 enter 效果。
        public void RestartCurrentNode()
        {
            if (!started || node == null) return;
            lineIndex = 0;
            waitingChoice = false;
            if (dialogue != null) dialogue.Hide();
            if (GameManager.Instance != null) GameManager.Instance.Toast("已重置当前对话。");
            ShowNext();
        }

        // 鬼哥这类中间对话结束后：隐藏对话框、恢复 HUD、重新允许玩家移动。
        private void ReturnToExploration()
        {
            started = false;
            if (dialogue != null) dialogue.Hide();
            if (UIRoot.Instance != null)
            {
                // 固定镜头章节结束节点也不能短暂恢复 HUD 或玩家控制。
                if (hideHud) UIRoot.Instance.ShowCinematic();
                else UIRoot.Instance.ShowGame();
                UIRoot.Instance.HidePrompt();
            }
            var player = FindObjectOfType<PlayerMotor2D>();
            if (player != null) player.SetControl(!hideHud);
        }

        // 整章结束：隐藏对话并交给 GameManager 处理场景流转。
        private void CompleteChapter()
        {
            if (dialogue != null) dialogue.Hide();
            if (gm != null) gm.CompleteChapter(chapter.chapterId);
        }
    }
}



