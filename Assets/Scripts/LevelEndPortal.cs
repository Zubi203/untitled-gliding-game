using Unity.VisualScripting;
using UnityEngine;

public class LevelEndPortal : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";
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


        // add score pool to total and preserve current score
        ScoreData scoreData = Resources.Load<ScoreData>(nameof(ScoreData));
        scoreData.SetFinalTime();
        

        // reroll seed
        Resources.Load<SeedData>(nameof(SeedData)).RerollSeed();

        // change load transition
        loadingScreenManager.SetLoadingTransition(LoadingScreenManager.LoadingType.Twirl);
        
        // reload scene 
        sceneLoader
            .NewTransition()
            .Load(SceneDatabase.Scenes.MainLevel, SceneDatabase.GetSceneName(SceneDatabase.Scenes.MainLevel), true)
            .UseLoadingOverlay()
            .Unload(SceneDatabase.Scenes.MainLevel)
            .Perform();
    }
}
