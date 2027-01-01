using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MapSelectScreen : ButtonControl
{
    private enum State
    {
        Main,
        AddSeed,
        DeleteSeed
    }
    [SerializeField] private Dictionary<State, string> menuPanelNames = new Dictionary<State, string>
    {
        {State.Main, "MapMenuMain"},
        {State.AddSeed, "MapMenuSeedEntry"},
        {State.DeleteSeed, "MapMenuSeedDelete"},
    };
    private State currentState = State.Main;

    [SerializeField] private string playButtonName = "PlayButton";
    [SerializeField] private string addSeedButtonName = "AddMapButton";
    [SerializeField] private string deleteSeedButtonName = "DeleteMapButton";
    [SerializeField] private string backButtonName = "BackButton";
    [SerializeField] private string confirmDeleteButtonName = "ConfirmDeleteButton";
    [SerializeField] private string cancelDeleteButtonName = "CancelDeleteButton";
    [SerializeField] private string confirmAddButtonName = "SaveSeedButton";
    [SerializeField] private string cancelAddButtonName = "CancelSaveButton";

    private SceneLoader sceneLoader => ServiceLocator.Instance.GetService<SceneLoader>();
    private LoadingScreenManager loadingScreenManager => ServiceLocator.Instance.GetService<LoadingScreenManager>();

    protected override void RegisterButtons()
    {
        ChangeState(State.Main);

        ConnectButton(playButtonName, PlayButtonPressed);
        ConnectButton(addSeedButtonName, AddMapButtonPressed);
        ConnectButton(deleteSeedButtonName, DeleteMapButtonPressed);
        ConnectButton(backButtonName, BackButtonPressed);
        ConnectButton(confirmDeleteButtonName, ConfirmDeleteButtonPressed);
        ConnectButton(cancelDeleteButtonName, CancelDeleteButtonPressed);
        ConnectButton(confirmAddButtonName, ConfirmAddButtonPressed);
        ConnectButton(cancelAddButtonName, CancelAddButtonPressed);
    }

    protected override void UnregisterButtons()
    {
        DisconnectButton(playButtonName, PlayButtonPressed);
        DisconnectButton(addSeedButtonName, AddMapButtonPressed);
        DisconnectButton(deleteSeedButtonName, DeleteMapButtonPressed);
        DisconnectButton(backButtonName, BackButtonPressed);
        DisconnectButton(confirmDeleteButtonName, ConfirmDeleteButtonPressed);
        DisconnectButton(cancelDeleteButtonName, CancelDeleteButtonPressed);
        DisconnectButton(confirmAddButtonName, ConfirmAddButtonPressed);
        DisconnectButton(cancelAddButtonName, CancelAddButtonPressed);
    }

    private void ChangeState(State newState)
    {
        currentState = newState;
        foreach (State key in menuPanelNames.Keys)
        {
            if (currentState == key)
            {
                ShowElement(menuPanelNames[key]);
            }
            else
            {
                HideElement(menuPanelNames[key]);
            }
        }
    }

    #region Button Actions

    private void PlayButtonPressed()
    {
        Resources.Load<GlobalEvents>(nameof(GlobalEvents)).PlayButtonPressed?.Invoke();
        
        loadingScreenManager.SetLoadingTransition(LoadingScreenManager.LoadingType.SweepUp);

        uiManager.ChangeState(UIManager.UIStates.InGameHUD, 1.5f);

        Resources.Load<SeedData>(nameof(SeedData)).RerollSeed();

        sceneLoader
            .NewTransition()
            .Load(SceneDatabase.Scenes.MainLevel, SceneDatabase.GetSceneName(SceneDatabase.Scenes.MainLevel), true)
            .WithDelay(1f)
            .UseLoadingOverlay()
            .Unload(SceneDatabase.Scenes.TitleScreen)
            .Perform();
    }

    private void AddMapButtonPressed()
    {
        ChangeState(State.AddSeed);
    }

    private void DeleteMapButtonPressed()
    {
        ChangeState(State.DeleteSeed);
    }

    private void BackButtonPressed()
    {
        uiManager.ReturnToPreviousState();
    }

    private void ConfirmDeleteButtonPressed()
    {
        //delete selected seed
        ChangeState(State.Main);
    }

    private void CancelDeleteButtonPressed()
    {
        ChangeState(State.Main);
    }

    private void ConfirmAddButtonPressed()
    {
        //add to saved seeds
        ChangeState(State.Main);
    }

    private void CancelAddButtonPressed()
    {
        ChangeState(State.Main);
    }

    #endregion
}
