using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private GameObject portalPrefab;
    [SerializeField] private Transform playerSpawnPoint;
    [SerializeField] private Transform portalSpawnPoint;
    private MapManager mapManager => ServiceLocator.Instance.GetService<MapManager>();

    void Start()
    {
        AssertReferences();

        // spawn player and initialize
        GameObject player = Instantiate(playerPrefab, playerSpawnPoint.position, playerSpawnPoint.rotation, transform);
        Resources.Load<PlayerData>(nameof(PlayerData)).ResetVelocity();

        // spawn portal

        // create map
        mapManager.BuildLevel();
    }

    private void AssertReferences()
    {
        Assert.IsNotNull(playerPrefab, "player prefab has not been assigned");
        Assert.IsNotNull(playerSpawnPoint, "player spawn point transform has not been assigned");
    }
}
