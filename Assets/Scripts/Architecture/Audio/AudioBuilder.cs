using UnityEngine;
using UnityEngine.Audio;

namespace PooledAudioSystem
{
    public class AudioBuilder
    {
        private readonly AudioManager audioManager;
        private AudioData audioData;
        private Vector3 position = Vector3.zero;
        private bool randomPitch = false;
        private float pitchVariation = 0f;

        public AudioBuilder(AudioManager audioManager, AudioClip audioClip)
        {
            this.audioManager = audioManager;
            audioData = new AudioData(audioClip);
        }

        public AudioBuilder SetMixerGroup(AudioMixerGroup mixerGroup)
        {
            audioData.mixerGroup = mixerGroup; 
            return this;
        }

        public AudioBuilder WithLoop()
        {
            audioData.loopSound = true; 
            return this;
        }

        public AudioBuilder WithCustomPitch(float pitch)
        {
            audioData.pitch = pitch; 
            return this;
        }

        public AudioBuilder WithCustomVolume(float volume)
        {
            audioData.volume = volume; 
            return this;
        }

        public AudioBuilder WithPosition(Vector3 position)
        {
            this.position = position;
            return this;
        }

        public AudioBuilder WithRandomPitch(float pitchVariation = 0.05f)
        {
            randomPitch = true;
            this.pitchVariation = pitchVariation;
            return this;
        }

        public void Play()
        {
            if (randomPitch)
            {
                audioData.pitch += Random.Range(-pitchVariation, pitchVariation);
            }
            
            AudioEmitter emitter = audioManager.Get();
            emitter.Initialize(audioData);
            emitter.transform.position = position;
            emitter.transform.parent = audioManager.transform;
            emitter.Play();
        }
    }
}
