using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.XR;

public class UIManager : Service
{
    #region Service
    void Awake()
    {
        RegisterToServiceLocator(this);
    }

    void OnDestroy()
    {
        UnregisterFromServiceLocator<UIManager>();
    }

    #endregion

    [System.Serializable]
    private struct PanelInfo
    {
        public GameObject panel;
        public bool pauseGame ;
    }

    [System.Serializable]
    private struct StatePanels
    {
        public List<UIPanels> visiblePanels;
    }

    public enum UIStates{
        None,
        TitleScreen,
        Paused,
        Settings,
        GameOver,
        InGameHUD,
        MapSelect,
        LevelEnd
    }

    public enum UIPanels
    {
        MainMenu,
        Scores,
        HUD,
        PauseMenu,
        SettingsMenu,
        CrashedMenu,
        MapSelectMenu,
        LevelEndMenu
    }

    [SerializeField] private Dictionary<UIPanels, PanelInfo> Panels = new Dictionary<UIPanels, PanelInfo>
    {
        {UIPanels.MainMenu , new PanelInfo()},
        {UIPanels.Scores , new PanelInfo()},
        {UIPanels.HUD , new PanelInfo()},
        {UIPanels.PauseMenu , new PanelInfo()},
        {UIPanels.SettingsMenu , new PanelInfo()},
        {UIPanels.CrashedMenu , new PanelInfo()},
        {UIPanels.MapSelectMenu , new PanelInfo()},
        {UIPanels.LevelEndMenu , new PanelInfo()}
    };

    private UIStates currentState = UIStates.None;
    private UIStates previousState = UIStates.None;
    private List<UIPanels> visiblePanels = new List<UIPanels>();
    private bool isChangingState = false;

    private void Start()
    {
        ChangeState(UIStates.TitleScreen);
        GlobalEvents eventBus = Resources.Load<GlobalEvents>(nameof(GlobalEvents));
        eventBus.PauseGame.AddListener(PauseButtonPressed);

    }

    private void PauseButtonPressed()
    {
        switch (currentState)
        {
            case UIStates.Paused:
                ChangeState(UIStates.InGameHUD);
                break;
            case UIStates.InGameHUD:
                ChangeState(UIStates.Paused);
                break;
            case UIStates.Settings:
                ReturnToPreviousState();
                break;
        }
    }

    public void ChangeState(UIStates newState, float waitTime = 0f)
    {
        if (isChangingState) return;

        previousState = currentState;
        currentState = UIStates.None;
        OnCurrentStateChanged();
        
        if (waitTime == 0f)
        {
            currentState = newState;
            OnCurrentStateChanged();
            return;
        }

        StartCoroutine(ChangeStateAfterDelay(newState, waitTime));
        
    }

    private IEnumerator ChangeStateAfterDelay(UIStates newState, float waitTime)
    {
        if (isChangingState) yield break;

        isChangingState = true;

        yield return new WaitForSeconds(waitTime);

        isChangingState = false;
        currentState = newState;
        OnCurrentStateChanged();
    }

    public void ReturnToPreviousState()
    {
        ChangeState(previousState);
    }

    private void OnCurrentStateChanged()
    {
        switch (currentState)
        {
            case UIStates.TitleScreen:
                visiblePanels.Clear();
                visiblePanels.Add(UIPanels.MainMenu);
                visiblePanels.Add(UIPanels.Scores);
                break;
            case UIStates.GameOver:
                visiblePanels.Clear();
                visiblePanels.Add(UIPanels.CrashedMenu);
                visiblePanels.Add(UIPanels.Scores);
                break;
            case UIStates.MapSelect:
                visiblePanels.Clear();
                visiblePanels.Add(UIPanels.MapSelectMenu);
                break;
            case UIStates.Paused:
                visiblePanels.Clear();
                visiblePanels.Add(UIPanels.PauseMenu);
                visiblePanels.Add(UIPanels.Scores);
                visiblePanels.Add(UIPanels.HUD);
                break;
            case UIStates.InGameHUD:
                visiblePanels.Clear();
                visiblePanels.Add(UIPanels.HUD);
                break;
            case UIStates.None:
                visiblePanels.Clear();
                break;
            case UIStates.Settings:
                visiblePanels.Clear();
                visiblePanels.Add(UIPanels.SettingsMenu);
                break;
            case UIStates.LevelEnd:
                visiblePanels.Clear();
                visiblePanels.Add(UIPanels.LevelEndMenu);
                break;
        }
        UpdateVisiblePanels();
    }

    private void UpdateVisiblePanels()
    {
        bool pause = false;
        foreach (UIPanels key in Panels.Keys)
        {
            if (Panels[key].panel == null) continue;
            
            if (visiblePanels.Contains(key))
            {
                Panels[key].panel.SetActive(true);
            }
            else
            {
                Panels[key].panel.SetActive(false);
            }
        }

        foreach (UIPanels panel in visiblePanels)
        {
            if (Panels[panel].pauseGame)
            {
                pause = true;
                break;
            }
        }

        Time.timeScale = (pause) ? 0 : 1;

    }
}
