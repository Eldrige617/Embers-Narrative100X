// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：EndingController.cs
// 职责：Ending 场景入口：根据 flag 选择 A / B1 / B2 结局卡。
// 说明：Ending.unity 里挂在一个空物体上。
// ============================================================
using Embers.Core;
using Embers.UI;
using UnityEngine;

namespace Embers.Story
{
    public class EndingController : MonoBehaviour
    {
        // 读 ending flag；默认 A，避免没有 flag 时空白。
        private void Start()
        {
            if (UIRoot.Instance == null) return;
            var gm = GameManager.Instance;
            string flag = "ending_a";
            if (gm != null)
            {
                if (gm.State.HasFlag("ending_b2")) flag = "ending_b2";
                else if (gm.State.HasFlag("ending_b1")) flag = "ending_b1";
            }
            UIRoot.Instance.ShowEnding(flag);
        }
    }
}
