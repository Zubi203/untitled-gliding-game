using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseScreen : ButtonControl
{
    private SceneLoader sceneLoader => ServiceLocator.Instance.GetService<SceneLoader>();

    [SerializeField] private string resumeButtonName = "ResumeButton";
    [SerializeField] private string settingsButtonName = "SettingsButton";
    [SerializeField] private string saveMapButtonName = "SaveMapButton";
    [SerializeField] private string mainMenuButtonName = "MainMenuButton";


    protected override void RegisterButtons()
    {
        ConnectButton(resumeButtonName, ResumeButtonPressed);
        ConnectButton(settingsButtonName, SettingsButtonPressed);
        ConnectButton(saveMapButtonName, SaveMapButtonPressed);
        ConnectButton(mainMenuButtonName, MainMenuButtonPressed);
    }

    protected override void UnregisterButtons()
    {
        DisconnectButton(resumeButtonName, ResumeButtonPressed);
        DisconnectButton(settingsButtonName, SettingsButtonPressed);
        DisconnectButton(saveMapButtonName, SaveMapButtonPressed);
        DisconnectButton(mainMenuButtonName, MainMenuButtonPressed);
    }

    private void ResumeButtonPressed()
    {
        uiManager.ChangeState(UIManager.UIStates.InGameHUD);
    }

    private void SettingsButtonPressed()
    {
        uiManager.ChangeState(UIManager.UIStates.Settings);
    }

    private void SaveMapButtonPressed()
    {
        
    }

    private void MainMenuButtonPressed()
    {
        uiManager.ChangeState(UIManager.UIStates.TitleScreen);
        Resources.Load<SeedData>(nameof(SeedData)).RerollSeed();

        sceneLoader
            .NewTransition()
            .Load(SceneDatabase.Scenes.TitleScreen, SceneDatabase.GetSceneName(SceneDatabase.Scenes.TitleScreen), true)
            .UseLoadingOverlay()
            .Unload(SceneDatabase.Scenes.TestLevel)
            .Perform();
    }
}
