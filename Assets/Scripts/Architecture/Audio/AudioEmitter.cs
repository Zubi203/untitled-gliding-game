using System;
using System.Collections;
using UnityEngine;


namespace PooledAudioSystem
{
    [Serializable]
    [RequireComponent(typeof(AudioSource))]
    public class AudioEmitter: MonoBehaviour
    {
        private AudioManager audioManager;
        private AudioSource audioSource;
        private Coroutine playingCoroutine;

        void Awake()
        {
            if (TryGetComponent<AudioSource>(out AudioSource source))
            {
                audioSource = source;
            }
            else
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        void Start()
        {
            audioManager = ServiceLocator.Instance.GetService<AudioManager>();
        }

        public void Play()
        {
            if (playingCoroutine != null)
            {
                StopCoroutine(playingCoroutine);
            }

            audioSource.Play();
            playingCoroutine = StartCoroutine(WaitForAudioToEnd());
        }

        private IEnumerator WaitForAudioToEnd()
        {
            yield return new WaitWhile(() => audioSource.isPlaying);
            audioManager.ReturnToPool(this);
        }

        public void Stop()
        {
            if (playingCoroutine != null)
            {
                StopCoroutine(playingCoroutine);
                playingCoroutine = null;
            }

            audioSource.Stop();
            audioManager.ReturnToPool(this);
        }

        public void Initialize(AudioData data)
        {
            audioSource.clip = data.audioClip;
            audioSource.loop = data.loopSound;
            audioSource.volume = data.volume;
            audioSource.pitch = data.pitch;
            audioSource.playOnAwake = data.playOnAwake;
            audioSource.outputAudioMixerGroup = data.mixerGroup;
        }
    }
}

