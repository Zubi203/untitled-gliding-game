using UnityEngine;

public class DebuggingUtility : MonoBehaviour
{
    private UIManager uiManager => ServiceLocator.Instance.GetService<UIManager>();
    private SceneLoader sceneLoader => ServiceLocator.Instance.GetService<SceneLoader>();

    void Update()
    {
        if (Input.GetKey(KeyCode.R))
        {
            ResetSeed();
        }

        if (Input.GetKey(KeyCode.M))
        {
            RetryCurrentMap();
        }

        if (Input.GetKey(KeyCode.B))
        {
            InfiniteBoostMeter();
        }
    }

    private void ResetSeed()
    {
        Resources.Load<SeedData>(nameof(SeedData)).RerollSeed();

        uiManager.ChangeState(UIManager.UIStates.InGameHUD, 1f);

        sceneLoader
            .NewTransition()
            .Load(SceneDatabase.Scenes.TestLevel, SceneDatabase.GetSceneName(SceneDatabase.Scenes.TestLevel), true)
            .UseLoadingOverlay()
            .Unload(SceneDatabase.Scenes.TestLevel)
            .Perform();
    }

    private void RetryCurrentMap()
    {
        uiManager.ChangeState(UIManager.UIStates.InGameHUD, 1f);

        sceneLoader
            .NewTransition()
            .Load(SceneDatabase.Scenes.TestLevel, SceneDatabase.GetSceneName(SceneDatabase.Scenes.TestLevel), true)
            .UseLoadingOverlay()
            .Unload(SceneDatabase.Scenes.TestLevel)
            .Perform();
    }

    private void InfiniteBoostMeter()
    {
        PlayerData playerData = Resources.Load<PlayerData>(nameof(PlayerData));
        playerData.ToggleInfiniteBoost();
    }
}
