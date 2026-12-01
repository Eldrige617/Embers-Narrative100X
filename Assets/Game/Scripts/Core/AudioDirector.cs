using UnityEngine;

namespace Embers.Core
{
    public class AudioDirector : MonoBehaviour
    {
        public AudioClip rainLoop;
        public AudioClip gunshot;
        public AudioClip uiClick;
        public AudioSource ambience;
        public AudioSource sfx;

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

        public void PlayRain()
        {
            if (rainLoop == null || ambience == null) return;
            ambience.clip = rainLoop;
            if (!ambience.isPlaying) ambience.Play();
        }

        public void StopRain()
        {
            if (ambience != null) ambience.Stop();
        }

        public void PlayGunshot()
        {
            if (gunshot != null && sfx != null) sfx.PlayOneShot(gunshot);
        }

        public void PlayClick()
        {
            if (uiClick != null && sfx != null) sfx.PlayOneShot(uiClick, 0.45f);
        }
    }
}
