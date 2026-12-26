using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using SaveAndLoadSystem;
using PooledAudioSystem;

[RequireComponent(typeof(Collider))]
public class DestroyOnCrash : MonoBehaviour
{
    [SerializeField] private string wallTag = "Wall";
    [SerializeField] private float sceneReloadDelay = 1f;
    [SerializeField] private GameObject[] playerVisuals;
    [SerializeField] private MonoBehaviour[] scriptsToDisable;
    [SerializeField] private ParticleSystem deathParticles;
    private bool isReloadingScene;
    private AudioManager audioManager => ServiceLocator.Instance.GetService<AudioManager>();
    private SoundData soundData;

    void Awake()
    {
        isReloadingScene = false;
        soundData = Resources.Load<SoundData>(nameof(SoundData));
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(wallTag))
        {
            Crash();
        }
    }

    void Crash()
    {
        if (deathParticles != null)
        {
            deathParticles.Play();
        }

        if (audioManager != null && soundData != null)
        {
            audioManager.CreateSound(soundData.Crash)
                        .WithCustomVolume(0.6f)
                        .WithCustomPitch(0.5f)
                        .SetMixerGroup(soundData.SoundEffectsMixer)
                        .WithPosition(transform.position)
                        .Play();
        }

        //screen shake
        if (TryGetComponent<BoxCollider>(out BoxCollider collider))
        {
            collider.enabled = false;
        }

        foreach (GameObject visual in playerVisuals)
        {
            visual.SetActive(false);
        }

        foreach (MonoBehaviour script in scriptsToDisable)
        {
            script.enabled = false;
        }
        
        if(TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.isKinematic = true;
        }

        Resources.Load<GlobalEvents>(nameof(GlobalEvents)).ShakeCameraPersistent?.Invoke(0f);
        
        StartCoroutine(ReloadCurrentScene());
    }

    IEnumerator ReloadCurrentScene()
    {
        if (isReloadingScene) yield break;

        isReloadingScene = true;
        yield return new WaitForSeconds(sceneReloadDelay);
        
        GlobalEvents eventBus = Resources.Load<GlobalEvents>(nameof(GlobalEvents));
        eventBus.PlayerCrashed?.Invoke();
        SaveSystem.Save();

        isReloadingScene = false;
    }
}
