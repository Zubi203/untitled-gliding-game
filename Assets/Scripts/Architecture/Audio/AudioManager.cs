using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Pool;

namespace PooledAudioSystem
{
    public class AudioManager : Service
    {
        #region Service
        void Awake()
        {
            RegisterToServiceLocator(this);
        }

        void OnDestroy()
        {
            UnregisterFromServiceLocator<AudioManager>();
        }

        #endregion

        private IObjectPool<AudioEmitter> audioEmitterPool;
        private readonly List<AudioEmitter> activeEmitters = new List<AudioEmitter>();

        [SerializeField] private AudioEmitter emitterPrefab;
        [SerializeField] private bool collectionCheck = true;
        [SerializeField] private int defaultPoolCapacity = 10;
        [SerializeField] private int maxPoolCapacity = 100;

        private void Start()
        {
            InitializePool();
        }

        public AudioBuilder CreateSound(AudioClip audioClip)
        {
            return new AudioBuilder(this, audioClip);
        }

        public AudioEmitter Get()
        {
            return audioEmitterPool.Get();
        }

        public void ReturnToPool(AudioEmitter emitter)
        {
            audioEmitterPool.Release(emitter);
        }

        private AudioEmitter CreateAudioEmitter()
        {
            var emitter = Instantiate(emitterPrefab);
            emitter.gameObject.SetActive(true);
            return emitter;
        }

        private void OnTakeFromPool(AudioEmitter audioEmitter)
        {
            audioEmitter.gameObject.SetActive(true);
            activeEmitters.Add(audioEmitter);
        }

        private void OnReturnToPool(AudioEmitter audioEmitter)
        {
            audioEmitter.gameObject.SetActive(false);
            activeEmitters.Remove(audioEmitter);
        }

        private void OnPoolDestroyed(AudioEmitter audioEmitter)
        {
            Destroy(audioEmitter.gameObject);
        }

        private void InitializePool()
        {
            audioEmitterPool = new ObjectPool<AudioEmitter>(
                CreateAudioEmitter,
                OnTakeFromPool,
                OnReturnToPool,
                OnPoolDestroyed,
                collectionCheck,
                defaultPoolCapacity,
                maxPoolCapacity
            );
        }
    }
}
