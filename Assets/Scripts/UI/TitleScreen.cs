using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using SaveAndLoadSystem;

public class TitleScreen : ButtonControl
{
    [SerializeField] private string playButtonName = "Play";
    [SerializeField] private string settingsButtonName = "Settings";
    [SerializeField] private string mapButtonName = "Maps";
    [SerializeField] private string exitButtonName = "Exit";

    private SceneLoader sceneLoader => ServiceLocator.Instance.GetService<SceneLoader>();
    private LoadingScreenManager loadingScreenManager => ServiceLocator.Instance.GetService<LoadingScreenManager>();

    protected override void RegisterButtons()
    {
        ConnectButton(playButtonName, PlayButtonPressed);
        ConnectButton(settingsButtonName, SettingsButtonPressed);
        ConnectButton(mapButtonName, MapsButtonPressed);
        ConnectButton(exitButtonName, ExitButtonPressed);
    }

    protected override void UnregisterButtons()
    {
        DisconnectButton(playButtonName, PlayButtonPressed);
        DisconnectButton(settingsButtonName, SettingsButtonPressed);
        DisconnectButton(mapButtonName, MapsButtonPressed);
        DisconnectButton(exitButtonName, ExitButtonPressed);
    }

    

    private void PlayButtonPressed()
    {
        Resources.Load<GlobalEvents>(nameof(GlobalEvents)).PlayButtonPressed?.Invoke();
        loadingScreenManager.SetLoadingTransition(LoadingScreenManager.LoadingType.SweepUp);

        uiManager.ChangeState(UIManager.UIStates.InGameHUD, 1.5f);

        sceneLoader
            .NewTransition()
            .Load(SceneDatabase.Scenes.MainLevel, SceneDatabase.GetSceneName(SceneDatabase.Scenes.MainLevel), true)
            .UseLoadingOverlay()
            .WithDelay(1f)
            .Unload(SceneDatabase.Scenes.TitleScreen)
            .Perform();
    }

    private void SettingsButtonPressed()
    {
        uiManager.ChangeState(UIManager.UIStates.Settings);
    }

    private void MapsButtonPressed()
    {
        uiManager.ChangeState(UIManager.UIStates.MapSelect);
    }

    private void ExitButtonPressed()
    {
        SaveSystem.Save();
        Application.Quit();
    }
}
