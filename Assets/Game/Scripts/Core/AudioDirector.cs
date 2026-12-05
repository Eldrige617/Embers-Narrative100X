// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：AudioDirector.cs
// 职责：音频总控：雨声循环、枪声、UI 点击。
// 说明：挂在 GameManager 上，跨场景常驻；只负责播放，不参与剧情判定。
// ============================================================
using UnityEngine;

namespace Embers.Core
{
    public class AudioDirector : MonoBehaviour
    {
        // 三个音频片段：雨声循环、枪声、UI 点击。
        public AudioClip rainLoop;
        public AudioClip gunshot;
        public AudioClip uiClick;
        public AudioSource ambience;
        public AudioSource sfx;

        // Awake：创建/配置两个 AudioSource，避免依赖 Prefab 手工挂载。
        private void Awake()
        {
            if (ambience == null) ambience = gameObject.AddComponent<AudioSource>();
            if (sfx == null) sfx = gameObject.AddComponent<AudioSource>();
            ambience.loop = true;
            ambience.playOnAwake = false;
            ambience.volume = 0.32f;
            sfx.playOnAwake = false;
            sfx.volume = 0.7f;
        }

        // 开始雨声；已经在播时不重复启动。
        public void PlayRain()
        {
            if (rainLoop == null || ambience == null) return;
            ambience.clip = rainLoop;
            if (!ambience.isPlaying) ambience.Play();
        }

        // B2 结局雨停时调用。
        public void StopRain()
        {
            if (ambience != null) ambience.Stop();
        }

        // B1 结局枪声；一次性播放，不打断雨声。
        public void PlayGunshot()
        {
            if (gunshot != null && sfx != null) sfx.PlayOneShot(gunshot);
        }

        // UI 点击音效；音量压低，避免盖过台词。
        public void PlayClick()
        {
            if (uiClick != null && sfx != null) sfx.PlayOneShot(uiClick, 0.45f);
        }
    }
}
