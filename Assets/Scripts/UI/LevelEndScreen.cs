using UnityEngine;

public class LevelEndScreen : ButtonControl
{
    [SerializeField] private string retryButtonName = "RetryButton";
    [SerializeField] private string newMapButtonName = "NewMapButton";
    [SerializeField] private string saveSeedButtonName = "SaveMapButton";
    [SerializeField] private string mainMenuButtonName = "MainMenuButton";
    private SceneLoader sceneLoader => ServiceLocator.Instance.GetService<SceneLoader>();
    private LoadingScreenManager loadingScreenManager => ServiceLocator.Instance.GetService<LoadingScreenManager>();
    protected override void RegisterButtons()
    {
        ConnectButton(retryButtonName, OnRetryButtonPressed);
        ConnectButton(newMapButtonName, OnNewMapButtonPressed);
        ConnectButton(saveSeedButtonName, OnSaveSeedButtonPressed);
        ConnectButton(mainMenuButtonName, OnMainMenuButtonPressed);
    }

    protected override void UnregisterButtons()
    {
        DisconnectButton(retryButtonName, OnRetryButtonPressed);
        DisconnectButton(newMapButtonName, OnNewMapButtonPressed);
        DisconnectButton(saveSeedButtonName, OnSaveSeedButtonPressed);
        DisconnectButton(mainMenuButtonName, OnMainMenuButtonPressed);
    }

    //Button press methods
    private void OnRetryButtonPressed()
    {
        uiManager.ChangeState(UIManager.UIStates.InGameHUD, 1f);

        loadingScreenManager.SetLoadingTransition(LoadingScreenManager.LoadingType.Twirl);

        sceneLoader
                .NewTransition()
                .Load(SceneDatabase.Scenes.MainLevel, SceneDatabase.GetSceneName(SceneDatabase.Scenes.MainLevel), true)
                .UseLoadingOverlay()
                .Unload(SceneDatabase.Scenes.LevelEnd)
                .Perform();

    }

    private void OnSaveSeedButtonPressed()
    {
        // save current seed in seed data
    }

    private void OnNewMapButtonPressed()
    {
        Resources.Load<SeedData>(nameof(SeedData)).RerollSeed();

        uiManager.ChangeState(UIManager.UIStates.InGameHUD, 1f);

        loadingScreenManager.SetLoadingTransition(LoadingScreenManager.LoadingType.Twirl);

        sceneLoader
                .NewTransition()
                .Load(SceneDatabase.Scenes.MainLevel, SceneDatabase.GetSceneName(SceneDatabase.Scenes.MainLevel), true)
                .UseLoadingOverlay()
                .Unload(SceneDatabase.Scenes.LevelEnd)
                .Perform();
        
    }

    private void OnMainMenuButtonPressed()
    {
        uiManager.ChangeState(UIManager.UIStates.TitleScreen, 0.8f);

        loadingScreenManager.SetLoadingTransition(LoadingScreenManager.LoadingType.Fade);

        sceneLoader
                .NewTransition()
                .Load(SceneDatabase.Scenes.TitleScreen, SceneDatabase.GetSceneName(SceneDatabase.Scenes.TitleScreen), true)
                .UseLoadingOverlay()
                .Unload(SceneDatabase.Scenes.LevelEnd)
                .Perform();
    }
}
