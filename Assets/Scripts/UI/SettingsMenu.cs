using UnityEngine;
using UnityEngine.UIElements;

public class SettingsMenu : ButtonControl
{
    [SerializeField] private string backButtonName = "BackButton";
    protected override void RegisterButtons()
    {
        ConnectButton(backButtonName, BackButtonPressed);
    }

    protected override void UnregisterButtons()
    {
        DisconnectButton(backButtonName, BackButtonPressed);
    }

    private void BackButtonPressed()
    {
        uiManager.ReturnToPreviousState();
    }
}
