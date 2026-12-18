using Unity.VisualScripting;
using UnityEngine;

public class LevelEndPortal : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";
    private SceneLoader sceneLoader => ServiceLocator.Instance.GetService<SceneLoader>();

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        OnPlayerDetected();
    }

    private void OnPlayerDetected()
    {
        Time.timeScale = 0;

        //preserve player boost, rotation, and velocity
        PlayerData playerData = Resources.Load<PlayerData>(nameof(PlayerData));
        playerData.PreserveBoost();
        playerData.PreserveVelocity();


        // add score pool to total and preserve current score
        ScoreData scoreData = Resources.Load<ScoreData>(nameof(ScoreData));
        scoreData.AddPoolToTotal();
        scoreData.PreserveCurrentScore();

        // reroll seed
        Resources.Load<SeedData>(nameof(SeedData)).RerollSeed();

        // reload scene 
        sceneLoader
            .NewTransition()
            .Load(SceneDatabase.Scenes.TestLevel, SceneDatabase.GetSceneName(SceneDatabase.Scenes.TestLevel), true)
            .UseLoadingOverlay()
            .Unload(SceneDatabase.Scenes.TestLevel)
            .Perform();
    }
}
