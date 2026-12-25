using System.Collections;
using Embers.Core;
using Embers.Data;
using UnityEngine;
using TMPro;

namespace Embers.UI
{
    /// <summary>探索 HUD：轻量章节信息、短暂地点牌、目标和世界位置交互提示。</summary>
    public class HUDUI : MonoBehaviour
    {
        private TMP_Text chapterText;
        private TMP_Text locationText;
        private TMP_Text evidenceText;
        private TMP_Text objectiveText;
        private StoryChapter chapter;
        private WorldInteractionPrompt interactionPrompt;
        private CanvasGroup locationGroup;
        private CanvasGroup hintGroup;
        private CanvasGroup objectiveGroup;
        private Coroutine locationRoutine;
        private Coroutine hintRoutine;
        private Coroutine objectiveRoutine;
        private string pendingLocation = "";
        private string pendingObjective = "";

        private void Awake()
        {
            chapterText = FindText("ChapterText");
            locationText = FindText("LocationText");
            evidenceText = FindText("EvidenceText");
            objectiveText = FindText("ObjectiveText");

            var prompt = transform.Find("PromptPanel");
            if (prompt != null) interactionPrompt = prompt.GetComponent<WorldInteractionPrompt>();
            var location = transform.Find("LocationCard");
            if (location != null) locationGroup = location.GetComponent<CanvasGroup>();
            var hint = FindTransform("HintText");
            if (hint != null) hintGroup = hint.GetComponent<CanvasGroup>();
            var objective = transform.Find("ObjectiveBox");
            if (objective != null) objectiveGroup = objective.GetComponent<CanvasGroup>();
            if (interactionPrompt != null) interactionPrompt.Hide();
        }

        private void OnEnable()
        {
            if (GameManager.Instance != null) GameManager.Instance.OnStateChanged += Refresh;
            Refresh();
            ShowLocationCard();
            RestartHint();
        }

        private void OnDisable()
        {
            if (GameManager.Instance != null) GameManager.Instance.OnStateChanged -= Refresh;
        }

        public void ShowPrompt(string value)
        {
            ShowPrompt(value, null);
        }

        public void ShowPrompt(string value, Transform target)
        {
            if (interactionPrompt == null) return;
            interactionPrompt.Show(CleanPrompt(value), target);
        }

        public void HidePrompt()
        {
            if (interactionPrompt != null) interactionPrompt.Hide();
        }

        private static string CleanPrompt(string value)
        {
            if (string.IsNullOrEmpty(value)) return "互动";
            string result = value.Trim();
            if (result.StartsWith("按 E")) result = result.Substring(3).TrimStart();
            else if (result.StartsWith("按E")) result = result.Substring(2).TrimStart();
            return string.IsNullOrEmpty(result) ? "互动" : result;
        }

        public void SetLocation(string location, string objective)
        {
            pendingLocation = location ?? "";
            pendingObjective = objective ?? "";
            if (locationText != null) locationText.text = pendingLocation;
            SetObjective(pendingObjective);
            ShowLocationCard();
        }

        private void SetObjective(string objective)
        {
            if (objectiveText == null) return;
            string next = string.IsNullOrEmpty(objective) ? "" : objective;
            if (objectiveText.text == next) return;
            objectiveText.text = next;
            if (objectiveRoutine != null) StopCoroutine(objectiveRoutine);
            if (isActiveAndEnabled) objectiveRoutine = StartCoroutine(ObjectivePulse());
        }

        public void Bind(StoryChapter storyChapter)
        {
            chapter = storyChapter;
            if (chapterText != null) chapterText.text = chapter != null ? chapter.title : "";
            SetLocation(chapter != null ? chapter.location : "", chapter != null ? chapter.objective : "");
            Refresh();
        }

        public void Refresh()
        {
            if (evidenceText == null || GameManager.Instance == null) return;
            var state = GameManager.Instance.State;
            int count = state != null ? state.evidenceOwned.Count : 0;
            evidenceText.text = "证据  " + count.ToString("00") + "    TAB";
        }

        private void ShowLocationCard()
        {
            if (locationGroup == null || !isActiveAndEnabled) return;
            if (locationRoutine != null) StopCoroutine(locationRoutine);
            locationRoutine = StartCoroutine(LocationRoutine());
        }

        private IEnumerator LocationRoutine()
        {
            locationGroup.alpha = 0f;
            float t = 0f;
            while (t < 0.22f)
            {
                t += Time.unscaledDeltaTime;
                locationGroup.alpha = Mathf.Clamp01(t / 0.22f);
                yield return null;
            }
            locationGroup.alpha = 1f;
            yield return new WaitForSecondsRealtime(2.8f);
            t = 0f;
            while (t < 0.55f)
            {
                t += Time.unscaledDeltaTime;
                locationGroup.alpha = 1f - Mathf.Clamp01(t / 0.55f);
                yield return null;
            }
            locationGroup.alpha = 0f;
            locationRoutine = null;
        }

        private void RestartHint()
        {
            if (hintGroup == null || !isActiveAndEnabled) return;
            if (hintRoutine != null) StopCoroutine(hintRoutine);
            hintRoutine = StartCoroutine(HintRoutine());
        }

        private IEnumerator HintRoutine()
        {
            hintGroup.alpha = 0.86f;
            yield return new WaitForSecondsRealtime(7f);
            float t = 0f;
            while (t < 0.8f)
            {
                t += Time.unscaledDeltaTime;
                hintGroup.alpha = 0.86f * (1f - Mathf.Clamp01(t / 0.8f));
                yield return null;
            }
            hintGroup.alpha = 0f;
            hintRoutine = null;
        }

        private IEnumerator ObjectivePulse()
        {
            if (objectiveGroup == null) yield break;
            objectiveGroup.alpha = 1f;
            yield return new WaitForSecondsRealtime(2.2f);
            float t = 0f;
            while (t < 0.5f)
            {
                t += Time.unscaledDeltaTime;
                objectiveGroup.alpha = Mathf.Lerp(1f, 0.84f, Mathf.Clamp01(t / 0.5f));
                yield return null;
            }
            objectiveGroup.alpha = 0.84f;
            objectiveRoutine = null;
        }

        private Transform FindTransform(string name)
        {
            foreach (var child in GetComponentsInChildren<Transform>(true))
                if (child.name == name) return child;
            return null;
        }

        private TMP_Text FindText(string name)
        {
            var found = FindTransform(name);
            return found != null ? found.GetComponent<TMP_Text>() : null;
        }
    }
}
