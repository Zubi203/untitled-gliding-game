using System;
using UnityEngine;
using UnityEngine.Audio;

namespace PooledAudioSystem
{
    [Serializable]
    public class AudioData
    {
        public AudioClip audioClip;
        public AudioMixerGroup mixerGroup;
        public bool loopSound = false;
        public bool playOnAwake = false;
        public float pitch = 1f;
        public float volume = 1f;

        public AudioData(AudioClip audioClip)
        {
            this.audioClip = audioClip;
        }
    }
}
