using UnityEngine;

public class ClampParticleTexture : MonoBehaviour
{
    void Start()
    {
        ParticleSystemRenderer psRenderer = GetComponent<ParticleSystemRenderer>();
        if (psRenderer != null && psRenderer.material != null)
        {
            Texture mainTex = psRenderer.material.mainTexture;
            if (mainTex != null)
            {
                mainTex.wrapMode = TextureWrapMode.Repeat;
            }
        }
    }
}
