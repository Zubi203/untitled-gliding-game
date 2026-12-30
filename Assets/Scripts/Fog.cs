using Unity.VisualScripting;
using UnityEngine;

public class Fog : MonoBehaviour
{
    void Start()
    {
        SetColor();
    }
    private void SetColor()
    {
        ParticleSystem[] fogParticles = GetComponentsInChildren<ParticleSystem>();
        Color color = RenderSettings.fogColor;

        foreach (ParticleSystem particles in fogParticles)
        {
            var main = particles.main;
            main.startColor = color;
        }
    }
}
