using System.Collections;
using Embers.Core;
using Embers.Data;
using Embers.UI;
using Embers.World;
using UnityEngine;

namespace Embers.Story
{
    /// <summary>
    /// 章节驱动器：读取 StoryChapter 数据，逐句播放，处理选项、证据、信任与章节切换。
    /// 不依赖具体 UI 布局，只通过 UIRoot 找到常驻 DialogueUI。
    /// </summary>
    public class StoryPlayer : MonoBehaviour
    {
        public StoryChapter chapter;
        public string chapterId;
        public bool autoStart = true;
        public bool autoBindUi = true;

        private GameManager gm;
        private DialogueUI dialogue;
        private StoryNode node;
        private int lineIndex;
        private bool waitingChoice;
        private bool started;

        public bool IsPlaying { get { return started; } }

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
                UIRoot.Instance.BindChapter(chapter);
                dialogue = UIRoot.Instance.Dialogue;
            }
            if (dialogue == null)
            {
                Debug.LogError("[Embers] 场景缺少 UIRoot / DialogueUI。");
                enabled = false;
                return;
            }

            if (autoStart) BeginAtNode(chapter.startNodeId);
        }

        /// <summary>由 Interactable 调用：从指定节点开始播放，且只允许开始一次。</summary>
        public void BeginAtNode(string nodeId)
        {
            if (started) return;
            started = true;
            if (UIRoot.Instance != null) UIRoot.Instance.HidePrompt();
            EnterNode(string.IsNullOrEmpty(nodeId) ? chapter.startNodeId : nodeId);
        }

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
        public void RestartCurrentNode()
        {
            if (!started || node == null) return;
            lineIndex = 0;
            waitingChoice = false;
            if (dialogue != null) dialogue.Hide();
            if (GameManager.Instance != null) GameManager.Instance.Toast("已重置当前对话。");
            ShowNext();
        }

        private void ReturnToExploration()
        {
            started = false;
            if (dialogue != null) dialogue.Hide();
            if (UIRoot.Instance != null)
            {
                UIRoot.Instance.ShowGame();
                UIRoot.Instance.HidePrompt();
            }
            var player = FindObjectOfType<PlayerMotor2D>();
            if (player != null) player.SetControl(true);
        }

        private void CompleteChapter()
        {
            if (dialogue != null) dialogue.Hide();
            if (gm != null) gm.CompleteChapter(chapter.chapterId);
        }
    }
}

