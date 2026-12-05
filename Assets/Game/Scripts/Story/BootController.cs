// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：BootController.cs
// 职责：Boot 场景入口：显示标题、启动雨声。
// 说明：Boot.unity 里挂在一个空物体上，只执行一次。
// ============================================================
using Embers.Core;
using Embers.UI;
using UnityEngine;

namespace Embers.Story
{
    public class BootController : MonoBehaviour
    {
        // Boot 场景唯一职责：显示标题并确保雨声在播。
        private void Start()
        {
            if (UIRoot.Instance != null) UIRoot.Instance.ShowTitle();
            if (GameManager.Instance != null) GameManager.Instance.Audio.PlayRain();
        }
    }
}
