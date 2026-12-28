using System;
using UnityEngine;
using UnityEngine.UIElements;

public class GameOverScreen : ButtonControl
{
    [SerializeField] private string retryButtonName = "RestartButton";
    [SerializeField] private string newMapButtonName = "NewMapButton";
    [SerializeField] private string mainMenuButtonName = "MainMenuButton";
    private SceneLoader sceneLoader => ServiceLocator.Instance.GetService<SceneLoader>();
    private LoadingScreenManager loadingScreenManager => ServiceLocator.Instance.GetService<LoadingScreenManager>();

    void Awake()
    {
        GlobalEvents eventBus = Resources.Load<GlobalEvents>(nameof(GlobalEvents));
        eventBus.PlayerCrashed.AddListener(OnPlayerCrashed);
    }
    protected override void RegisterButtons()
    {
        ConnectButton(retryButtonName, OnRetryButtonPressed);
        ConnectButton(newMapButtonName, OnNewMapButtonPressed);
        ConnectButton(mainMenuButtonName, OnMainMenuButtonPressed);
    }

    protected override void UnregisterButtons()
    {
        DisconnectButton(retryButtonName, OnRetryButtonPressed);
        DisconnectButton(newMapButtonName, OnNewMapButtonPressed);
        DisconnectButton(mainMenuButtonName, OnMainMenuButtonPressed);
    }

    private void OnPlayerCrashed()
    {
        Debug.Log("GAME OVER");
        uiManager.ChangeState(UIManager.UIStates.GameOver);
    }

    private void OnRetryButtonPressed()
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

    private void OnNewMapButtonPressed()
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

    private void OnMainMenuButtonPressed()
    {
        loadingScreenManager.SetLoadingTransition(LoadingScreenManager.LoadingType.SweepUp);

        Resources.Load<SeedData>(nameof(SeedData)).RerollSeed();
        
        uiManager.ChangeState(UIManager.UIStates.TitleScreen, 0.5f);

        sceneLoader
            .NewTransition()
            .Load(SceneDatabase.Scenes.TitleScreen, SceneDatabase.GetSceneName(SceneDatabase.Scenes.TitleScreen), true)
            .UseLoadingOverlay()
            .Unload(SceneDatabase.Scenes.MainLevel)
            .Perform();
    }
}
