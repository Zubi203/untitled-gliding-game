using System.Collections;
using UnityEngine;

public class ShaderMaterialLoadingScreen : LoadingScreen
{
    [SerializeField] private Material loadingScreenMaterial;
    [SerializeField] private string loadingScreenParamName = "_Progress";
    [SerializeField] private float minloadingScreenProgress = 0f;
    [SerializeField] private float maxloadingScreenProgress = 1f;
    private float sceneTransitionEnterCountdown, sceneTransitionExitCountdown, currentLoadingProgress;

    void Start()
    {
        loadingScreenMaterial.SetFloat(loadingScreenParamName, minloadingScreenProgress);
    }
    public override void StartTransition()
    {
        if (loadingScreenMaterial == null) return;
        if (!loadingScreenMaterial.HasProperty(loadingScreenParamName)) return;

        StartCoroutine(TransitionEnter());
    }

    public override void EndTransition()
    {
        if (loadingScreenMaterial == null) return;
        if (!loadingScreenMaterial.HasProperty(loadingScreenParamName)) return;

        StartCoroutine(TransitionExit());
    }

    public override void UpdateLoadingView(float loadingPercent)
    {
        throw new System.NotImplementedException();
    }

    private IEnumerator TransitionEnter()
    {
        currentLoadingProgress = minloadingScreenProgress;
        sceneTransitionEnterCountdown = 0f;
        while (sceneTransitionEnterCountdown < TransitionDuration)
        {
            sceneTransitionEnterCountdown += Time.deltaTime;
            float progressPercent = sceneTransitionEnterCountdown / TransitionDuration;
            currentLoadingProgress = (progressPercent * (maxloadingScreenProgress - minloadingScreenProgress)) + minloadingScreenProgress;
            loadingScreenMaterial.SetFloat(loadingScreenParamName, currentLoadingProgress);
            yield return null;
        }
    }

    private IEnumerator TransitionExit()
    {
        currentLoadingProgress = maxloadingScreenProgress;
        sceneTransitionExitCountdown = TransitionDuration;
        while (sceneTransitionExitCountdown > 0f)
        {
            sceneTransitionExitCountdown -= Time.deltaTime;
            float progressPercent = sceneTransitionExitCountdown / TransitionDuration;
            currentLoadingProgress = (progressPercent * (maxloadingScreenProgress - minloadingScreenProgress)) + minloadingScreenProgress;
            loadingScreenMaterial.SetFloat(loadingScreenParamName, currentLoadingProgress);
            yield return null;
        } 
    }
}
