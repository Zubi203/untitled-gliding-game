using System.Collections.Generic;
using UnityEngine;

public class BoostGainSystem : MonoBehaviour
{
    enum WallDirections
    {
        Left,
        Right,
        Up,
        Down,
        Forward,
        Back,
    }


    public enum BoostGainTiers
    {
        Nice,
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
        {BoostGainTiers.Nice, 2},
        {BoostGainTiers.Great, 3},
        {BoostGainTiers.Perfect, 4},
    };
    [SerializeField] private Dictionary<BoostGainTiers, float> boostGainAmounts = new Dictionary<BoostGainTiers, float>
    {
        {BoostGainTiers.Nice, 0.1f},
        {BoostGainTiers.Great, 0.2f},
        {BoostGainTiers.Perfect, 0.4f},
    };
    [SerializeField] private Dictionary<BoostGainTiers, string> comboMessages = new Dictionary<BoostGainTiers, string>
    {
        {BoostGainTiers.Nice, "Nice"},
        {BoostGainTiers.Great, "Great!"},
        {BoostGainTiers.Perfect, "Perfect!"},
    };
    [SerializeField] private float comboBufferDuration = 0.3f;
    private Collider[] collidersInRange;
    private PlayerData playerData;
    private bool isGrazingWall = false;
    private readonly Dictionary<WallDirections, Vector3> wallRaycastDirections = new Dictionary<WallDirections, Vector3>{
        {WallDirections.Back, Vector3.back},
        {WallDirections.Forward, Vector3.forward},
        {WallDirections.Right, Vector3.right},
        {WallDirections.Left, Vector3.left},
        {WallDirections.Up, Vector3.up},
        {WallDirections.Down, Vector3.down}
    };
    private int nearbyWallsCurrentFrame, nearbyWallsPrevFrame, highestWallCount;
    private float comboBufferTimer, closestDistance;
    private bool isBufferActive, wasBufferActive;
    private List<Vector3> closestPoints = new List<Vector3>();

    void Start()
    {
        playerData = Resources.Load<PlayerData>(nameof(PlayerData));
        playerData.ResetEnergy();
    }

    void FixedUpdate()
    {
        collidersInRange = Physics.OverlapSphere(transform.position, wallDetectionRange, wallMask);

        CheckForCombo();

        OnGrazeWall();
    }

    private void CheckForCombo()
    {
        isBufferActive = comboBufferTimer > 0f;
        if (!isBufferActive && wasBufferActive)
        {
            BoostGainTiers comboTier = BoostGainTiers.Nice;
            if(highestWallCount <= comboThresholds[BoostGainTiers.Nice])
            {
                comboTier = (closestDistance < wallDetectionRange / 2) ? BoostGainTiers.Great : BoostGainTiers.Nice;
            }
            else if (highestWallCount <= comboThresholds[BoostGainTiers.Great])
            {
                comboTier = (closestDistance < wallDetectionRange / 2) ? BoostGainTiers.Perfect : BoostGainTiers.Great;
            }
            else
            {
                comboTier = BoostGainTiers.Perfect;
            }
            float boostGainPercent = boostGainAmounts[comboTier];
            playerData.GainEnergyPercent(boostGainPercent);
            Resources.Load<GlobalEvents>(nameof(GlobalEvents)).BoostComboActivated?.Invoke(comboMessages[comboTier]);
        }
        wasBufferActive = comboBufferTimer > 0f;


        if (comboBufferTimer > 0f)
        {
            float currentWallDist = CheckDistanceToClosestWall();
            if (currentWallDist < closestDistance)
            {
                closestDistance = currentWallDist;
            }

            int currentWallCount = CheckNumberOfNearbyWalls();
            if (currentWallCount > highestWallCount)
            {
                highestWallCount = currentWallCount;
            }

            comboBufferTimer -= Time.deltaTime;
            return;
        }


        nearbyWallsCurrentFrame = CheckNumberOfNearbyWalls();
        if(nearbyWallsPrevFrame < comboThresholds[BoostGainTiers.Nice] && nearbyWallsCurrentFrame >= comboThresholds[BoostGainTiers.Nice])
        {
            closestDistance = wallDetectionRange;
            highestWallCount = nearbyWallsCurrentFrame;
            comboBufferTimer = comboBufferDuration;
        }
        nearbyWallsPrevFrame = CheckNumberOfNearbyWalls();
    }

    private void OnGrazeWall()
    {
        if (collidersInRange.Length == 0) return;

        playerData.GainEnergy();
    }

    private int CheckNumberOfNearbyWalls()
    {
        int nearbyWalls = 0;
        foreach (WallDirections direction in wallRaycastDirections.Keys)
        {
            if (Physics.Raycast(transform.position, wallRaycastDirections[direction], out RaycastHit hit, wallDetectionRange, wallMask))
            {
                nearbyWalls += 1;
            }
        }
        return nearbyWalls;
    }

    private float CheckDistanceToClosestWall()
    {
        if (collidersInRange.Length <= 0) return wallDetectionRange;

        closestPoints.Clear();
        foreach (Collider wall in collidersInRange)
        {
            if (wall == null) continue;
            closestPoints.Add(wall.ClosestPoint(transform.position));
        }

        float closestDist = Mathf.Infinity;
        foreach (Vector3 point in closestPoints)
        {
            float dist = Vector3.Distance(transform.position, point);
            if (dist < closestDist)
            {
                closestDist = dist;
            }
        }

        return closestDist;
    }
}
