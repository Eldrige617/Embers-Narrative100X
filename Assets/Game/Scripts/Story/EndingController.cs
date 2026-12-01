using Embers.Core;
using Embers.UI;
using UnityEngine;

namespace Embers.Story
{
    public class EndingController : MonoBehaviour
    {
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
