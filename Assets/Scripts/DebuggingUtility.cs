using UnityEngine;

public class DebuggingUtility : MonoBehaviour
{
    private UIManager uiManager => ServiceLocator.Instance.GetService<UIManager>();
    private SceneLoader sceneLoader => ServiceLocator.Instance.GetService<SceneLoader>();
    private LoadingScreenManager loadingScreenManager => ServiceLocator.Instance.GetService<LoadingScreenManager>();

    void Update()
    {
        if (Input.GetKey(KeyCode.R))
        {
            ResetSeed();
        }

        if (Input.GetKey(KeyCode.M))
        {
            RetryCurrentMap();
        }

        if (Input.GetKey(KeyCode.B))
        {
            InfiniteBoostMeter();
        }
    }

    private void ResetSeed()
    {
        loadingScreenManager.SetLoadingTransition(LoadingScreenManager.LoadingType.SweepUp);

        Resources.Load<SeedData>(nameof(SeedData)).RerollSeed();

        uiManager.ChangeState(UIManager.UIStates.InGameHUD, 1f);

        sceneLoader
            .NewTransition()
            .Load(SceneDatabase.Scenes.MainLevel, SceneDatabase.GetSceneName(SceneDatabase.Scenes.MainLevel), true)
            .UseLoadingOverlay()
            .Unload(SceneDatabase.Scenes.MainLevel)
            .Perform();
    }

    private void RetryCurrentMap()
    {
        loadingScreenManager.SetLoadingTransition(LoadingScreenManager.LoadingType.SweepUp);

        uiManager.ChangeState(UIManager.UIStates.InGameHUD, 1f);

        sceneLoader
            .NewTransition()
            .Load(SceneDatabase.Scenes.MainLevel, SceneDatabase.GetSceneName(SceneDatabase.Scenes.MainLevel), true)
            .UseLoadingOverlay()
            .Unload(SceneDatabase.Scenes.MainLevel)
            .Perform();
    }

    private void InfiniteBoostMeter()
    {
        PlayerData playerData = Resources.Load<PlayerData>(nameof(PlayerData));
        playerData.ToggleInfiniteBoost();
    }
}
