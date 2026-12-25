using System;
using System.Collections;
using Embers.Confrontation;
using Embers.Core;
using Embers.UI;
using Embers.World;
using UnityEngine;

namespace Embers.Story
{
    /// <summary>
    /// 医院纯背景剧情：自动播放头像对话并在主线结束后发放证据。
    /// 梁警官对峙不在此触发；下一布场场景由玩家靠近梁警官按 E 主动开始。
    /// </summary>
    [DefaultExecutionOrder(100)]
    public sealed class HospitalCinematicDirector : MonoBehaviour
    {
        [Header("Editable scene references")]
        public StoryPlayer story;

        [Header("Dialogue completion rewards")]
        public string[] rewardEvidenceIds = { "ledger", "tape" };
        public string rewardFlag = "hospital_main_evidence_received";
        [Min(0f)] public float rewardHold = 1.8f;

        private bool monitorMainStory;
        private bool completionStarted;

        public bool MainDialogueStarted { get; private set; }
        public bool RewardsGranted { get; private set; }

        private void Start()
        {
            if (story == null) story = FindObjectOfType<StoryPlayer>();
            if (story != null)
            {
                story.autoStart = false;
                story.hideHud = true;
            }

            LockExplorationAndHideActors();
            if (UIRoot.Instance != null) UIRoot.Instance.ShowCinematic();
            StartCoroutine(BeginMainDialogue());
        }

        private IEnumerator BeginMainDialogue()
        {
            yield return null;
            if (story == null || story.chapter == null) yield break;
            story.BeginAtNode(story.chapter.startNodeId);
            MainDialogueStarted = true;
            monitorMainStory = true;
        }

        private void Update()
        {
            if (!monitorMainStory || completionStarted || story == null) return;
            if (!story.IsPlaying) StartCoroutine(CompleteMainDialogue());
        }

        private IEnumerator CompleteMainDialogue()
        {
            completionStarted = true;
            monitorMainStory = false;
            GrantDialogueRewards();
            if (rewardHold > 0f) yield return new WaitForSeconds(rewardHold);
            if (GameManager.Instance != null && story != null && story.chapter != null)
                GameManager.Instance.CompleteChapter(story.chapter.chapterId);
        }

        private void GrantDialogueRewards()
        {
            if (GameManager.Instance == null) return;
            if (!GameManager.Instance.State.HasFlag(rewardFlag))
            {
                if (rewardEvidenceIds != null)
                {
                    foreach (string id in rewardEvidenceIds)
                    {
                        if (string.IsNullOrEmpty(id) || GameManager.Instance.State.HasEvidence(id)) continue;
                        GameManager.Instance.AddEvidence(id);
                    }
                }
                GameManager.Instance.SetFlag(rewardFlag);
            }
            RewardsGranted = true;
        }

        private void LockExplorationAndHideActors()
        {
            foreach (var motor in FindObjectsOfType<PlayerMotor2D>(true))
            {
                motor.SetControl(false);
                motor.enabled = false;
            }
            foreach (var interactable in FindObjectsOfType<Interactable>(true))
                interactable.enabled = false;
            foreach (var label in FindObjectsOfType<NpcNameLabel>(true))
                label.enabled = false;

            foreach (string name in new[] { "Player", "NPC_阿七", "NPC_红姐", "NPC_梁警官" })
            {
                var actor = GameObject.Find(name);
                if (actor != null) actor.SetActive(false);
            }

            if (UIRoot.Instance != null)
            {
                var root = UIRoot.Instance.transform;
                for (int i = root.childCount - 1; i >= 0; i--)
                {
                    var child = root.GetChild(i);
                    if (child.name == "NameLabel") Destroy(child.gameObject);
                }
            }
        }
    }
}

