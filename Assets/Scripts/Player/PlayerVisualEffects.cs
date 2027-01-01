using PooledAudioSystem;
using UnityEngine;

public class PlayerVisualEffects : MonoBehaviour
{
    [SerializeField] private Material playerMaterial;
    [SerializeField] private Material boostUIMaterial;
    [SerializeField] private ParticleSystem flameParticles;
    [SerializeField] private ParticleSystem flameBurstParticles;
    [SerializeField] private ParticleSystem distortionEffect;
    [SerializeField] private ParticleSystem dustEffect;
    [SerializeField] private ParticleSystem speedLinesEffect;
    [SerializeField] private Material auraMaterial;
    [SerializeField] private float minFresnel = 0.5f;
    [SerializeField] private float maxFresnel = 10f;
    private float auraTargetAlpha = 0f, auraCurrentAlpha, currentFresnelIntensity, targetFresnelIntensity;

    private AudioManager audioManager => ServiceLocator.Instance.GetService<AudioManager>();
    private SoundData soundData;


    void Start()
    {
        ResetEffects();
        soundData = Resources.Load<SoundData>(nameof(SoundData));
    }

    //title screen only
    public void OnFlapEffect()
    {
        if (distortionEffect != null) distortionEffect.Play();
        if (dustEffect != null) dustEffect.Play();
    }

    //plays when boost ability is available
    public void EnergyChargedEffect()
    {
        auraTargetAlpha = 0f;
        if (speedLinesEffect != null) speedLinesEffect.Stop();

        targetFresnelIntensity = (minFresnel + maxFresnel) / 2;
        if (flameBurstParticles != null) flameBurstParticles.Play();
        if (flameParticles != null) flameParticles.Play();

        if (audioManager != null && soundData != null)
        {
            audioManager.CreateSound(soundData.BoostReady)
                        .WithCustomPitch(0.7f)
                        .WithCustomVolume(0.5f)
                        .SetMixerGroup(soundData.SoundEffectsMixer)
                        .WithPosition(transform.position)
                        .Play();
        }

        if (boostUIMaterial != null)
        {
            Color boostColor = Color.HSVToRGB(0f, 1f, 1f);
            Color boostSecondaryColor = Color.HSVToRGB(0f, 1f, 0.8f);
            boostUIMaterial.SetColor("_SecondaryColor", boostSecondaryColor);
            boostUIMaterial.SetColor("_ProgressColor", boostColor);
        }
    }

    //plays when boost is activated
    public void EnergyReleasedEffect()
    {
        targetFresnelIntensity = minFresnel;
        if (flameParticles != null) flameParticles.Stop();
        if (distortionEffect != null) distortionEffect.Play();
        // emit large flame particle burst/sonic boom
        SetFresnel(true);
        if (speedLinesEffect != null) speedLinesEffect.Play();
        auraTargetAlpha = 1f;

        if (boostUIMaterial != null)
        {
            Color boostColor = Color.HSVToRGB(0f, 0.7f, 1f);
            Color boostSecondaryColor = Color.HSVToRGB(0f, 1f, 1f);
            boostUIMaterial.SetColor("_SecondaryColor", boostSecondaryColor);
            boostUIMaterial.SetColor("_ProgressColor", boostColor);
        }
    }

    //plays when boost activation ends
    public void EnergyExhaustedEffect()
    {
        targetFresnelIntensity = maxFresnel;
        if (flameParticles != null) flameParticles.Stop();
        if (speedLinesEffect != null) speedLinesEffect.Stop();
        SetFresnel(false);
        auraTargetAlpha = 0f;

        if (boostUIMaterial != null)
        {
            Color boostColor = Color.HSVToRGB(0, 0.8f, 0.8f);
            Color boostSecondaryColor = Color.HSVToRGB(0f, 1f, 0.7f);
            boostUIMaterial.SetColor("_SecondaryColor", boostSecondaryColor);
            boostUIMaterial.SetColor("_ProgressColor", boostColor);
        }
    }

    public void ResetEffects()
    {
        SetFresnel(false);
        currentFresnelIntensity = maxFresnel;
        if (flameParticles != null) flameParticles.Stop();
        auraTargetAlpha = 0f;

        if (boostUIMaterial != null)
        {
            Color boostColor = Color.HSVToRGB(0, 0.8f, 0.8f);
            Color boostSecondaryColor = Color.HSVToRGB(0f, 1f, 0.7f);
            boostUIMaterial.SetColor("_SecondaryColor", boostSecondaryColor);
            boostUIMaterial.SetColor("_ProgressColor", boostColor);
        }
    }


    private void SetFresnel(bool setActive)
    {
        float value = (setActive) ? 1f : 0f;
        playerMaterial.SetFloat("_FresnelActive", value);
    }

    private void OnDestroy()
    {
        ResetEffects();
    }

    private void Update()
    {
        AdjustWindAura();
        AdjustFresnel();
    }

    private void AdjustWindAura()
    {
        if (auraMaterial == null) return;

        auraCurrentAlpha = Mathf.Lerp(auraCurrentAlpha, auraTargetAlpha, Time.deltaTime * 10f);
        auraMaterial.SetFloat("_Visibility", auraCurrentAlpha);
    }

    private void AdjustFresnel()
    {
        if (playerMaterial == null) return;

        currentFresnelIntensity = Mathf.Lerp(currentFresnelIntensity, targetFresnelIntensity, Time.deltaTime * 20f);
        if (Mathf.Abs(maxFresnel - currentFresnelIntensity) < 0.1f)
        {
            SetFresnel(false);
        }
        else
        {
            SetFresnel(true);
        }
        playerMaterial.SetFloat("_FresnelPower", currentFresnelIntensity);
    }
}
