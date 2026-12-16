using UnityEngine;
using UnityEngine.InputSystem;
using SaveAndLoadSystem;

public class Bootstrap : MonoBehaviour
{
    private InputAction pauseAction;

    void Start()
    {
        pauseAction = InputSystem.actions.FindAction("Pause");

        Resources.Load<SeedData>(nameof(SeedData)).RerollSeed();

        SaveSystem.Load();

        SceneLoader sceneLoader = ServiceLocator.Instance.GetService<SceneLoader>();
        sceneLoader
            .NewTransition()
            .Load(SceneDatabase.Scenes.TitleScreen, SceneDatabase.GetSceneName(SceneDatabase.Scenes.TitleScreen), true)
            .Load(SceneDatabase.Scenes.UIOverlay, SceneDatabase.GetSceneName(SceneDatabase.Scenes.UIOverlay))
            .Perform();
    }

    void Update()
    {
        if (pauseAction == null) return;
        
        if (pauseAction.WasPressedThisFrame())
        {
            GlobalEvents eventBus = Resources.Load<GlobalEvents>(nameof(GlobalEvents));
            eventBus.PauseGame?.Invoke();
        }

    }





}
