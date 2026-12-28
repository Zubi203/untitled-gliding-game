using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class OutOfBoundsDetector : MonoBehaviour
{
    [Header("Screen Effect")]
    [SerializeField] private LayerMask boundsLayer;
    [SerializeField] private Material screenEffectMaterial;
    [SerializeField] private Material skyboxMaterial;
    [SerializeField] private Volume postProcessing;
    [SerializeField] private AnimationCurve darknessCurve;
    [SerializeField] private float resetCountdownDuration = 5f;
    [SerializeField] private float maxVignetteIntensity = 0.5f;
    [SerializeField] private float maxOverlayTransparency = 1f;
    [SerializeField] private float maxOverlayIntensity = 4f;
    [SerializeField] private float minOverlayIntensity = 0.5f;

    [Header("Sound Filter")]
    [SerializeField] private AnimationCurve soundFilterCurve;
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private float minLowpassCutoffFreq = 2000f;
    [SerializeField] private float maxLowpassCutoffFreq = 8000f;
    [SerializeField] private float minLowpassResonance = 1f;
    [SerializeField] private float maxLowpassResonance = 2f;

    private float resetCountdownTimer, 
    currentVignetteIntensity, targetVignetteIntensity, 
    currentOverlayIntensity, targetOverlayIntensity,
    currentOverlayTransparency, targetOverlayTransparency;
    private bool inLevelBounds = true, isResettingLevel = false;
    Collider[] boundsColliders;
    private Vignette vignette;

    private UIManager uiManager => ServiceLocator.Instance.GetService<UIManager>();
    private SceneLoader sceneLoader => ServiceLocator.Instance.GetService<SceneLoader>();
    private LoadingScreenManager loadingScreenManager => ServiceLocator.Instance.GetService<LoadingScreenManager>();

    void Start()
    {
        resetCountdownTimer = resetCountdownDuration;
        isResettingLevel = false;
        if (postProcessing.profile.TryGet(out Vignette vig))
        {
            vignette = vig;
        }
    }

    void FixedUpdate()
    {
        boundsColliders = Physics.OverlapSphere(transform.position, 20f, boundsLayer);
        inLevelBounds = boundsColliders.Length > 0;
        
        if(inLevelBounds)
        {
            resetCountdownTimer += Time.fixedDeltaTime * 2;
            resetCountdownTimer = Mathf.Clamp(resetCountdownTimer, 0, resetCountdownDuration);
        }
        else
        {
            if (resetCountdownTimer > 0f)
            {
                resetCountdownTimer -= Time.fixedDeltaTime;
                resetCountdownTimer = Mathf.Clamp(resetCountdownTimer, 0, resetCountdownDuration);
            }
            else
            {
                OnTimeout();
            }
        }
        AdjustScreenEffects();
        AdjustSoundFilter();
        DampenVelocity();
    }

    private void DampenVelocity()
    {
        if (TryGetComponent(out Rigidbody rb))
        {
            if (inLevelBounds)
            {
                rb.linearDamping = Mathf.Lerp(rb.linearDamping, 0, Time.fixedDeltaTime * 5f);
            }
            else
            {
                rb.linearDamping = Mathf.Lerp(rb.linearDamping, 25, Time.fixedDeltaTime * 2f);
            }
        }
    }

    private void OnTimeout()
    {
        if(sceneLoader == null || uiManager == null) return;

        if (isResettingLevel) return;
        isResettingLevel = true;

        uiManager.ChangeState(UIManager.UIStates.InGameHUD, 1f);

        loadingScreenManager.SetLoadingTransition(LoadingScreenManager.LoadingType.Fade);

        sceneLoader
            .NewTransition()
            .Load(SceneDatabase.Scenes.MainLevel, SceneDatabase.GetSceneName(SceneDatabase.Scenes.MainLevel), true)
            .UseLoadingOverlay()
            .Unload(SceneDatabase.Scenes.MainLevel)
            .Perform();
    }

    private void AdjustScreenEffects()
    {
        if (vignette == null || screenEffectMaterial == null || skyboxMaterial == null) return;

        float lerpPercent = 1f - (resetCountdownTimer / resetCountdownDuration);
        lerpPercent = darknessCurve.Evaluate(lerpPercent);
        vignette.intensity.value = Mathf.Lerp(0f, maxVignetteIntensity, lerpPercent);
        float overlayTransparency = Mathf.Lerp(0f, maxOverlayTransparency, lerpPercent);
        float overlayIntensity = Mathf.Lerp(minOverlayIntensity, maxOverlayIntensity, lerpPercent);
        float skyDarkness = Mathf.Lerp(0f, 1f, lerpPercent);
        screenEffectMaterial.SetFloat("_Transparency", overlayTransparency);
        screenEffectMaterial.SetFloat("_OverlayBlend", overlayIntensity);
        skyboxMaterial.SetFloat("_Darkness", skyDarkness);
    }

    private void AdjustSoundFilter()
    {
        if (audioMixer == null) return;

        float lerpPercent = 1f - (resetCountdownTimer / resetCountdownDuration);
        lerpPercent = soundFilterCurve.Evaluate(lerpPercent);
        float resonance = Mathf.Lerp(minLowpassResonance, maxLowpassResonance, lerpPercent);
        resonance = Mathf.Clamp(resonance, 1f, 10f);
        float cutoffFreq = Mathf.Lerp(maxLowpassCutoffFreq, minLowpassCutoffFreq, lerpPercent);
        cutoffFreq = Mathf.Clamp(cutoffFreq, 0f, 22000f);
        audioMixer.SetFloat("LowpassCutoffFreq", cutoffFreq);
        audioMixer.SetFloat("LowpassResonance", resonance);
    }
}
