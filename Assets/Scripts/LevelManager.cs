using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.SocialPlatforms.Impl;

public class LevelManager : Service
{
    #region Initialize
    void Awake()
    {
        RegisterToServiceLocator(this);
    }

    void OnDestroy()
    {
        UnregisterFromServiceLocator<LevelManager>();
        if (scoreData != null) scoreData.ResetTimer();
        if (globalEvents != null) globalEvents.LoadFinished.RemoveListener(SetupLevel);
    }

    #endregion
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private GameObject portalPrefab;
    [SerializeField] private Transform playerSpawnPoint;
    [SerializeField] private Transform portalSpawnPoint;
    private bool timerActive = false;
    private MapManager mapManager => ServiceLocator.Instance.GetService<MapManager>();
    private ScoreData scoreData;
    private GlobalEvents globalEvents;

    void Start()
    {
        AssertReferences();
        scoreData = Resources.Load<ScoreData>(nameof(ScoreData));
        globalEvents = Resources.Load<GlobalEvents>(nameof(GlobalEvents));

        globalEvents.LoadFinished.AddListener(SetupLevel);
    }

    private void SetupLevel()
    {
        globalEvents.LoadFinished.RemoveListener(SetupLevel);
        
        // spawn player and initialize
        GameObject player = Instantiate(playerPrefab, playerSpawnPoint.position, playerSpawnPoint.rotation, transform);

        // spawn portal

        // create map
        mapManager.BuildLevel();

        SetTimerActive(true);
    }

    private void AssertReferences()
    {
        Assert.IsNotNull(playerPrefab, "player prefab has not been assigned");
        Assert.IsNotNull(playerSpawnPoint, "player spawn point transform has not been assigned");
    }

    public void SetTimerActive(bool active)
    {
        timerActive = active;
    }

    private void Update()
    {
        if (timerActive)
        {
            scoreData.IncrementTimer();
        }
    }
}
