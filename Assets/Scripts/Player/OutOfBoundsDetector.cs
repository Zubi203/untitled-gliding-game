using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class OutOfBoundsDetector : MonoBehaviour
{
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
    private float resetCountdownTimer, 
    currentVignetteIntensity, targetVignetteIntensity, 
    currentOverlayIntensity, targetOverlayIntensity,
    currentOverlayTransparency, targetOverlayTransparency;
    private bool inLevelBounds = true, isResettingLevel = false;
    Collider[] boundsColliders;
    private Vignette vignette;

    private UIManager uiManager => ServiceLocator.Instance.GetService<UIManager>();
    private SceneLoader sceneLoader => ServiceLocator.Instance.GetService<SceneLoader>();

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
        boundsColliders = Physics.OverlapSphere(transform.position, 50f, boundsLayer);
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
    }

    private void OnTimeout()
    {
        if(sceneLoader == null || uiManager == null) return;

        if (isResettingLevel) return;
        isResettingLevel = true;

        uiManager.ChangeState(UIManager.UIStates.InGameHUD, 1f);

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
}
