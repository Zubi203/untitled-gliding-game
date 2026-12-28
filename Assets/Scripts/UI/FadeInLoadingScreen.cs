using System.Collections;
using UnityEngine;

public class FadeInLoadingScreen : LoadingScreen
{
    [SerializeField] private CanvasGroup overlayTransparency;
    private float sceneTransitionEnterCountdown, sceneTransitionExitCountdown;

    public override void StartTransition()
    {
        if (overlayTransparency == null) return;

        StartCoroutine(FadeIn());
    }

    public override void EndTransition()
    {
        if (overlayTransparency == null) return;

        StartCoroutine(FadeOut());
    }

    public override void UpdateLoadingView(float loadingPercent)
    {
        throw new System.NotImplementedException();
    }

    private IEnumerator FadeIn()
    {
        overlayTransparency.alpha = 0f;
        sceneTransitionEnterCountdown = 0f;
        while (sceneTransitionEnterCountdown < TransitionDuration)
        {
            sceneTransitionEnterCountdown += Time.deltaTime;
            float progress = sceneTransitionEnterCountdown / TransitionDuration;
            overlayTransparency.alpha = progress;
            yield return null;
        }
    }

    private IEnumerator FadeOut()
    {
        overlayTransparency.alpha = 1f;
        sceneTransitionExitCountdown = TransitionDuration;
        while (sceneTransitionExitCountdown > 0f)
        {
            sceneTransitionExitCountdown -= Time.deltaTime;
            float progress = sceneTransitionExitCountdown / TransitionDuration;
            overlayTransparency.alpha = progress;
            yield return null;
        } 
    }
}
