// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：EndingUI.cs
// 职责：结局卡：根据 ending_a / ending_b1 / ending_b2 显示标题、正文与状态。
// 说明：由 EndingController 调用；Replay / ReturnTitle 会走 SceneFlow 转场。
// ============================================================
using Embers.Core;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace Embers.UI
{
    public class EndingUI : MonoBehaviour
    {
        // 结局卡的标题、正文、状态与两个按钮。
        private TMP_Text kicker;
        private TMP_Text title;
        private TMP_Text body;
        private TMP_Text stateText;
        private Button returnButton;
        private Button replayButton;

        // Awake：绑定文本与按钮。
        private void Awake()
        {
            kicker = FindText("EndingKicker");
            title = FindText("EndingTitle");
            body = FindText("EndingBody");
            stateText = FindText("EndingState");
            returnButton = FindButton("ReturnTitleButton");
            replayButton = FindButton("ReplayButton");

            if (returnButton != null) returnButton.onClick.AddListener(ReturnTitle);
            if (replayButton != null) replayButton.onClick.AddListener(Replay);
        }

        private TMP_Text FindText(string name)
        {
            var t = transform.Find(name);
            return t != null ? t.GetComponent<TMP_Text>() : null;
        }

        private Button FindButton(string name)
        {
            var t = transform.Find(name);
            return t != null ? t.GetComponent<Button>() : null;
        }

        // 根据 ending_a / ending_b1 / ending_b2 选一套文案。
        public void Show(string flag)
        {
            if (string.IsNullOrEmpty(flag) && GameManager.Instance != null)
            {
                if (GameManager.Instance.State.HasFlag("ending_b2")) flag = "ending_b2";
                else if (GameManager.Instance.State.HasFlag("ending_b1")) flag = "ending_b1";
                else flag = "ending_a";
            }

            switch (flag)
            {
                case "ending_b2":
                    Set("ENDING B2  ·  THE FIRE", "生 火", "雨停了。\n沈烬把证据交给梁警官，也把后背交给了阿七和红姐。\n法庭的灯亮起时，他终于不再站在雨里。", "信任达成 · 证据提交 · 弧光完整");
                    break;
                case "ending_b1":
                    Set("ENDING B1  ·  ASHES", "灰 烬", "周伯死了。\n仇报了，但枪声把所有人留在了原地。\n梁警官在门外等着，雨没有停。", "信任同伴 · 坚持私刑 · 弧光 50%");
                    break;
                default:
                    Set("ENDING A  ·  EMBERS", "余 烬", "他坐上了那把椅子。\n椅子还是热的，门还是背对的。\n雨声盖过了所有人的名字。", "出卖同伴 · 弧光 0%");
                    break;
            }
        }

        // 一次性写入四块文本，避免重复赋值代码。
        private void Set(string k, string t, string b, string s)
        {
            if (kicker != null) kicker.text = k;
            if (title != null) title.text = t;
            if (body != null) body.text = b;
            if (stateText != null) stateText.text = s;
        }

        // 回标题：只发转场请求，BootController 负责显示标题。
        private void ReturnTitle()
        {
            if (SceneFlow.Instance != null) SceneFlow.Instance.LoadTitle();
        }

        // 重玩：重置状态并转场到第一章。
        private void Replay()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.NewGame();
                if (SceneFlow.Instance != null) SceneFlow.Instance.LoadChapter(SceneNames.Chapter01);
            }
        }
    }
}


