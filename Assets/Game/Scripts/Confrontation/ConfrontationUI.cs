using Embers.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Embers.Confrontation
{
    /// <summary>References to the fully editable Canvas hierarchy created in the Unity scene.</summary>
    public sealed class ConfrontationUI : MonoBehaviour
    {
        [Header("Cards already placed in the scene")]
        public EvidenceCardView[] cards;

        [Header("HUD")]
        public TMP_Text opponentNameText;
        public TMP_Text stageTitleText;
        public TMP_Text modeText;
        public TMP_Text psychologyLabelText;
        public TMP_Text scoreText;
        public TMP_Text playsText;
        public Image psychologyFill;
        public TMP_Text dialogueText;
        public TMP_Text reactionText;
        public TMP_Text detailTitleText;
        public TMP_Text detailBodyText;

        [Header("Actions")]
        public Button finishButton;
        public Button resetButton;
        public Button nextButton;
        public TMP_Text nextButtonText;

        [Header("Result Panel")]
        public GameObject resultPanel;
        public TMP_Text resultTitleText;
        public TMP_Text resultBodyText;
        public TMP_Text resultHintText;
        public Button cooperateButton;
        public TMP_Text cooperateButtonText;
        public Button revengeButton;
        public Button betrayButton;

        private ConfrontationController controller;

        private void Awake()
        {
            FontProvider.Apply(gameObject);
        }

        public void Bind(ConfrontationController owner)
        {
            controller = owner;
            var definition = controller.Definition;
            opponentNameText.text = definition.opponentName;
            if (stageTitleText != null)
            {
                stageTitleText.text = "";
                stageTitleText.gameObject.SetActive(false);
            }
            modeText.text = "独立测试 · 不写入旧存档";
            modeText.color = new Color(0.94f, 0.72f, 0.36f);
            modeText.gameObject.SetActive(controller.TestMode);
            psychologyLabelText.text = definition.psychologyLabel;
            dialogueText.text = definition.openingText;
            reactionText.text = "选择一张证据。每次出示都会消耗一个行动机会。";
            resultPanel.SetActive(false);
            resetButton.gameObject.SetActive(controller.TestMode);

            foreach (var card in cards)
            {
                var captured = card;
                card.Bind(this);
                card.button.onClick.AddListener(() => controller.PlayEvidence(captured.evidenceId));
            }
            finishButton.onClick.AddListener(controller.FinishEncounter);
            resetButton.onClick.AddListener(controller.ResetEncounter);
            nextButton.onClick.AddListener(controller.GoNext);
            cooperateButton.onClick.AddListener(() => controller.ChooseEnding("ending_b2"));
            revengeButton.onClick.AddListener(() => controller.ChooseEnding("ending_b1"));
            betrayButton.onClick.AddListener(() => controller.ChooseEnding("ending_a"));
            Refresh();

            EvidenceCardView firstOwned = null;
            foreach (var card in cards)
            {
                if (!card.gameObject.activeSelf || !controller.OwnsEvidence(card.evidenceId)) continue;
                firstOwned = card;
                break;
            }
            if (firstOwned != null) ShowEvidenceDetails(firstOwned);
            else
            {
                detailTitleText.text = "暂无可出示证据";
                detailBodyText.text = "先在前置剧情中取得证物，再回到这里建立证据链。";
                reactionText.text = "当前公文包中没有可用于这场对峙的证据。";
            }
            if (controller.IsResolved)
                ShowResult(controller.IsSuccess, controller.IsSuccess ? definition.successText : definition.failureText);
        }

        public void Refresh()
        {
            if (controller == null) return;
            var definition = controller.Definition;
            scoreText.text = controller.Score + " / " + definition.targetScore;
            playsText.text = "剩余行动  " + Mathf.Max(0, definition.maxPlays - controller.PlaysUsed) + " / " + definition.maxPlays;
            psychologyFill.fillAmount = Mathf.Clamp01((float)controller.Score / definition.targetScore);
            foreach (var card in cards)
            {
                bool owned = controller.OwnsEvidence(card.evidenceId);
                bool used = controller.HasUsed(card.evidenceId);
                card.gameObject.SetActive(controller.TestMode || owned || used);
                card.Refresh(owned, used, controller.IsRevolverHandedIn(card.evidenceId), controller.IsResolved);
            }
            LayoutVisibleHand();
        }

        private void LayoutVisibleHand()
        {
            int count = 0;
            foreach (var card in cards) if (card.gameObject.activeSelf) count++;
            if (count == 0) return;

            float spacing = count >= 6 ? 155f : count == 5 ? 175f : 190f;
            float startX = 800f - (250f + spacing * (count - 1)) * 0.5f;
            float middle = (count - 1) * 0.5f;
            int slot = 0;
            foreach (var card in cards)
            {
                if (!card.gameObject.activeSelf) continue;
                float x = startX + slot * spacing;
                float y = 620f + Mathf.Abs(slot - middle) * 6f;
                card.fanPosition = new Vector2(x + 125f, -(y + 125f));
                card.fanAngle = count > 1 ? (slot - middle) * Mathf.Min(4f, 24f / (count - 1)) : 0f;
                card.fanSiblingIndex = card.transform.GetSiblingIndex();
                slot++;
            }
        }

        public void ShowEvidenceDetails(EvidenceCardView card)
        {
            if (card == null) return;
            detailTitleText.text = card.nameText.text + "  /  " + card.category;
            detailBodyText.text = "来源：" + card.source + "\n" + card.description;
        }

        public void NotifyCardHover()
        {
            if (controller != null) controller.PlayCardHoverSfx();
        }

        public void ShowReaction(string text)
        {
            reactionText.text = text;
            Refresh();
        }

        public void ShowResult(bool success, string body)
        {
            resultPanel.SetActive(true);
            resultTitleText.text = success ? "对峙成立" : "对峙未成立";
            resultBodyText.text = body;
            bool isZhou = controller.Definition.opponentId == "zhou";
            cooperateButton.gameObject.SetActive(isZhou);
            revengeButton.gameObject.SetActive(isZhou);
            betrayButton.gameObject.SetActive(isZhou);
            nextButton.gameObject.SetActive(!isZhou);
            nextButtonText.text = controller.HasStoryReturn ? "返回剧情，继续故事" : "继续下一场对峙";
            if (isZhou)
            {
                cooperateButton.interactable = controller.CanChooseB2();
                cooperateButtonText.text = controller.CanChooseB2() ? "交出证据，配合警方" : "配合警方（条件未齐）";
                resultHintText.text = controller.CanChooseB2()
                    ? "证据链、压制、警方布场、信任与左轮状态均已满足。"
                    : "B2 需要：压制成功＋警方布场＋原证据链＋信任≥50＋左轮已上交。";
            }
            else if (controller.HasStoryReturn)
                resultHintText.text = success
                    ? "证据与对峙结果已保存，返回原场景继续剧情。"
                    : "当前证据链不足；保留对峙结果，返回原场景继续后续剧情。";
            else resultHintText.text = success ? "结果已写入剧情标记，可继续下一场。" : "可以重试，或带着当前结果继续。";
            Refresh();
        }

        public void ShowEndingPreview(string endingFlag)
        {
            resultPanel.SetActive(true);
            cooperateButton.gameObject.SetActive(false);
            revengeButton.gameObject.SetActive(false);
            betrayButton.gameObject.SetActive(false);
            nextButton.gameObject.SetActive(true);
            nextButtonText.text = "返回第一场重新测试";
            if (endingFlag == "ending_b2")
            {
                resultTitleText.text = "结局预览 / 生火";
                resultBodyText.text = "证据被交给警方。你不必再用一颗子弹证明自己活着。";
            }
            else if (endingFlag == "ending_b1")
            {
                resultTitleText.text = "结局预览 / 余烬";
                resultBodyText.text = "左轮改变了对峙的方向。证据仍在，但你选择了私刑。";
            }
            else
            {
                resultTitleText.text = "结局预览 / 熄雨";
                resultBodyText.text = "你出卖了愿意站在你身边的人，雨夜里只剩交易。";
            }
            resultHintText.text = "测试模式仅预览，不覆盖原存档；正式模式会进入原 Ending 场景。";
        }
    }
}

