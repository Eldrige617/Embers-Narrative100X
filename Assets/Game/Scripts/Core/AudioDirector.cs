// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：AudioDirector.cs
// 职责：音频总控：雨声循环、枪声、UI、脚步、门、纸张、对峙常用音效。
// 说明：挂在 GameManager 上，跨场景常驻；只负责播放，不参与剧情判定。
// ============================================================
using UnityEngine;

namespace Embers.Core
{
    public class AudioDirector : MonoBehaviour
    {
        [Header("原有音频")]
        public AudioClip rainLoop;
        public AudioClip gunshot;
        public AudioClip uiClick;

        [Header("新增环境与 UI")]
        public AudioClip uiHover;
        public AudioClip cityAmbience;
        public AudioClip roomTone;
        public AudioClip musicBed;

        [Header("脚步")]
        public AudioClip[] footstepClips;

        [Header("剧情/场景音效")]
        public AudioClip doorOpen;
        public AudioClip paperPickup;
        public AudioClip tapeInsert;
        public AudioClip briefcaseLatch;
        public AudioClip siren;
        public AudioClip heartbeat;

        [Header("通知")]
        public AudioClip success;
        public AudioClip failure;

        public AudioSource ambience;
        public AudioSource sfx;
        public AudioSource bed;
        public AudioSource music;

        private void Awake()
        {
            if (ambience == null) ambience = gameObject.AddComponent<AudioSource>();
            if (sfx == null) sfx = gameObject.AddComponent<AudioSource>();
            if (bed == null) bed = gameObject.AddComponent<AudioSource>();
            if (music == null) music = gameObject.AddComponent<AudioSource>();

            ambience.loop = true;
            ambience.playOnAwake = false;
            ambience.volume = 0.32f;

            sfx.playOnAwake = false;
            sfx.volume = 0.7f;

            bed.loop = true;
            bed.playOnAwake = false;
            bed.volume = 0.14f;

            music.loop = true;
            music.playOnAwake = false;
            music.volume = 0.06f;

            if (musicBed != null)
            {
                music.clip = musicBed;
                music.Play();
            }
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

        public void PlayHover()
        {
            PlayOneShot(uiHover, 0.22f);
        }

        public void PlayFootstep()
        {
            if (footstepClips == null || footstepClips.Length == 0) return;
            var clip = footstepClips[Random.Range(0, footstepClips.Length)];
            PlayOneShot(clip, 0.28f);
        }

        public void PlayDoor()
        {
            PlayOneShot(doorOpen, 0.42f);
        }

        public void PlayPaperPickup()
        {
            PlayOneShot(paperPickup, 0.36f);
        }

        public void PlayTape()
        {
            PlayOneShot(tapeInsert, 0.42f);
        }

        public void PlayBriefcase()
        {
            PlayOneShot(briefcaseLatch, 0.48f);
        }

        public void PlaySiren()
        {
            PlayOneShot(siren, 0.32f);
        }

        public void PlayHeartbeat()
        {
            PlayOneShot(heartbeat, 0.30f);
        }

        public void PlaySuccess()
        {
            PlayOneShot(success, 0.40f);
        }

        public void PlayFailure()
        {
            PlayOneShot(failure, 0.40f);
        }

        public void PlaySceneBed(string sceneName)
        {
            if (bed == null) return;

            AudioClip clip = null;
            if (sceneName == "Chapter02_Hospital" ||
                sceneName == "Chapter02_Stronghold" ||
                sceneName == "Chapter02_Storehouse" ||
                sceneName == "Chapter03_Warehouse")
            {
                clip = roomTone;
            }
            else if (sceneName == "Prologue" ||
                     sceneName == "Chapter01_Parking" ||
                     sceneName == "Chapter01_Casino" ||
                     sceneName == "Chapter02_Shop")
            {
                clip = cityAmbience;
            }

            if (clip == null)
            {
                bed.Stop();
                return;
            }

            if (bed.clip != clip)
            {
                bed.clip = clip;
                bed.loop = true;
                bed.volume = 0.14f;
                bed.Play();
            }
            else if (!bed.isPlaying)
            {
                bed.Play();
            }
        }

        public void StopSceneBed()
        {
            if (bed != null) bed.Stop();
        }

        private void PlayOneShot(AudioClip clip, float volume)
        {
            if (clip != null && sfx != null) sfx.PlayOneShot(clip, volume);
        }
    }
}
