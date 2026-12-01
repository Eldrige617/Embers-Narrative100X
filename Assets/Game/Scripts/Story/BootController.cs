using Embers.Core;
using Embers.UI;
using UnityEngine;

namespace Embers.Story
{
    public class BootController : MonoBehaviour
    {
        private void Start()
        {
            if (UIRoot.Instance != null) UIRoot.Instance.ShowTitle();
            if (GameManager.Instance != null) GameManager.Instance.Audio.PlayRain();
        }
    }
}
