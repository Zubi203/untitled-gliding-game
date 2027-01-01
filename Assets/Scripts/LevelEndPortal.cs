using Unity.VisualScripting;
using UnityEngine;

public class LevelEndPortal : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";
    private UIManager uiManager => ServiceLocator.Instance.GetService<UIManager>();
    private SceneLoader sceneLoader => ServiceLocator.Instance.GetService<SceneLoader>();
    private LevelManager levelManager => ServiceLocator.Instance.GetService<LevelManager>();
    private LoadingScreenManager loadingScreenManager => ServiceLocator.Instance.GetService<LoadingScreenManager>();

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        OnPlayerDetected();
    }

    private void OnPlayerDetected()
    {
        levelManager.SetTimerActive(false);
        
        Time.timeScale = 0;


        // save final time, highest combos, and highest speed for this round
        ScoreData scoreData = Resources.Load<ScoreData>(nameof(ScoreData));
        scoreData.SetFinalTime();

        // change load transition
        loadingScreenManager.SetLoadingTransition(LoadingScreenManager.LoadingType.Twirl);

        // change UI state
        uiManager.ChangeState(UIManager.UIStates.LevelEnd, 1f);
        
        // reload scene 
        sceneLoader
            .NewTransition()
            .Load(SceneDatabase.Scenes.LevelEnd, SceneDatabase.GetSceneName(SceneDatabase.Scenes.LevelEnd), true)
            .UseLoadingOverlay()
            .Unload(SceneDatabase.Scenes.MainLevel)
            .Perform();
    }
}
