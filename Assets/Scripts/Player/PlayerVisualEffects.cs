using Unity.VisualScripting;
using UnityEngine;

public class PlayerVisualEffects : MonoBehaviour
{
    [SerializeField] private Material playerMaterial;
    [SerializeField] private ParticleSystem flameParticles;
    [SerializeField] private ParticleSystem flameBurstParticles;
    [SerializeField] private ParticleSystem distortionEffect;
    [SerializeField] private ParticleSystem speedLinesEffect;
    [SerializeField] private ParticleSystem auraEffect;

    void Start()
    {
        ResetEffects();
    }

    //plays when boost ability is available
    public void EnergyChargedEffect()
    {
        SetFresnel(true);
        if (flameBurstParticles != null) flameBurstParticles.Play();
        if (flameParticles != null) flameParticles.Play();
    }

    //plays when boost is activated
    public void EnergyReleasedEffect()
    {
        if (flameParticles != null) flameParticles.Stop();
        if (distortionEffect != null) distortionEffect.Play();
        // emit large flame particle burst/sonic boom
        SetFresnel(true);
        if (auraEffect != null) auraEffect.Play();
        if (speedLinesEffect != null) speedLinesEffect.Play();
    }

    //plays when boost activation ends
    public void EnergyExhaustedEffect()
    {
        if (auraEffect != null) auraEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        if (flameParticles != null) flameParticles.Stop();
        if (speedLinesEffect != null) speedLinesEffect.Stop();
        SetFresnel(false);
    }

    public void ResetEffects()
    {
        if (flameParticles != null) flameParticles.Stop();
        SetFresnel(false);
    }


    private void SetFresnel(bool setActive)
    {
        float value = (setActive) ? 1f : 0f;
        playerMaterial.SetFloat("_FresnelActive", value);
    }
}
