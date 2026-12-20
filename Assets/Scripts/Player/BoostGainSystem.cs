using System.Collections.Generic;
using UnityEngine;

public class BoostGainSystem : MonoBehaviour
{
    public enum BoostGainTiers
    {
        Great,
        Perfect
    }

    [Header("Graze")]
    [SerializeField] private LayerMask wallMask = 8;
    [SerializeField] private float wallDetectionRange = 40;
    [SerializeField] private float grazeGainDoubleDuration = 1f;
    [SerializeField] private float grazeMultiplierBufferDuration = 0.3f;

    [Header("Combo")]
    [SerializeField] private Dictionary<BoostGainTiers, int> comboThresholds = new Dictionary<BoostGainTiers, int>
    {
        {BoostGainTiers.Great, 3},
        {BoostGainTiers.Perfect, 4},
    };
    [SerializeField] private Dictionary<BoostGainTiers, float> boostGainAmounts = new Dictionary<BoostGainTiers, float>
    {
        {BoostGainTiers.Great, 0.2f},
        {BoostGainTiers.Perfect, 0.4f},
    };
    [SerializeField] private float wallDetectionBufferDuration = 0.5f;
    
    private Collider[] collidersInRange;
    private PlayerData playerData;

    void Start()
    {
        playerData = Resources.Load<PlayerData>(nameof(PlayerData));
        playerData.ResetEnergy();
    }

    void FixedUpdate()
    {
        collidersInRange = Physics.OverlapSphere(transform.position, wallDetectionRange, wallMask);

        //check walls and activate buffer if the number goes from 1 to 2

        OnGrazeWall();
    }

    private void OnGrazeWall()
    {
        if (collidersInRange.Length == 0) return;

        playerData.GainEnergy();
    }

    private int CheckNumberOfNearbyWalls()
    {
        return 0;
    }

    private float CheckDistanceToClosestWall()
    {
        return 0;
    }
}
