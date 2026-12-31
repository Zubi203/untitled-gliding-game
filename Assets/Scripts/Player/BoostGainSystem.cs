using System.Collections.Generic;
using PooledAudioSystem;
using UnityEngine;

public class BoostGainSystem : MonoBehaviour
{
    private static readonly Vector3[] rayDirections = new Vector3[]
    {
        Vector3.up, Vector3.down, Vector3.left, Vector3.right, Vector3.forward, Vector3.back,
        new Vector3(1, 1, 1).normalized, new Vector3(-1, 1, 1).normalized,
        new Vector3(1, -1, 1).normalized, new Vector3(-1, -1, 1).normalized,
        new Vector3(1, 1, -1).normalized, new Vector3(-1, 1, -1).normalized,
        new Vector3(1, -1, -1).normalized, new Vector3(-1, -1, -1).normalized
    };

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
    [SerializeField] private Dictionary<BoostGainTiers, ComboDisplayView.comboTiers> comboMessages = new Dictionary<BoostGainTiers, ComboDisplayView.comboTiers>
    {
        {BoostGainTiers.Nice, ComboDisplayView.comboTiers.Low},
        {BoostGainTiers.Great, ComboDisplayView.comboTiers.Medium},
        {BoostGainTiers.Perfect, ComboDisplayView.comboTiers.High},
    };
    [SerializeField] private float comboBufferDuration = 0.3f;

    [Header("Camera Shake")]
    [SerializeField] private float maxShakeIntensity = 2f;
    [SerializeField] private float shakeLerpSpeed = 30f;
    [SerializeField] private float maxPlayerSpeed = 500f;
    [SerializeField] private AnimationCurve shakeCurve;
    private GlobalEvents globalEvents;
    private float shakeMagnitude = 0;

    [Header("Sound Effects")]
    [SerializeField] private float minPitch = 1f;
    [SerializeField] private float maxPitch = 2f;
    [SerializeField] private int pitchSteps = 10;
    [SerializeField] private float soundInterval = 0.1f;
    [SerializeField] private float climbingPitchResetDuration = 0.5f;
    private float soundIntervalTimer, climbingPitchResetTimer, currentPitch;
    private AudioManager audioManager => ServiceLocator.Instance.GetService<AudioManager>();
    private SoundData soundData;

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
        globalEvents = Resources.Load<GlobalEvents>(nameof(GlobalEvents));
        playerData = Resources.Load<PlayerData>(nameof(PlayerData));
        soundData = Resources.Load<SoundData>(nameof(SoundData));
        playerData.ResetEnergy();
    }

    void FixedUpdate()
    {
        collidersInRange = Physics.OverlapSphere(transform.position, wallDetectionRange, wallMask, QueryTriggerInteraction.Ignore);

        CheckForCombo();

        OnGrazeWall();
        
        PersistentCameraShake();
    }

    void Update()
    {
        TryPlayGainSound();
    }

    private void PersistentCameraShake()
    {
        if (globalEvents == null) return;

        if (collidersInRange.Length == 0)
        {
            shakeMagnitude = Mathf.Lerp(shakeMagnitude, 0f, Time.deltaTime * shakeLerpSpeed);
            globalEvents.ShakeCameraPersistent?.Invoke(0f);
            return;
        }

        float closestWallDist = CheckDistanceToClosestWall();
        float wallProximityPercent = 1f - (closestWallDist / wallDetectionRange);
        float shakeSpeedMultiplier = 1f;
        if (TryGetComponent(out Rigidbody rb))
        {
            shakeSpeedMultiplier = rb.linearVelocity.magnitude / maxPlayerSpeed;
        }
        float shakeMagnitudeTarget = shakeCurve.Evaluate(wallProximityPercent) * maxShakeIntensity * shakeSpeedMultiplier;
        shakeMagnitudeTarget = Mathf.Clamp(shakeMagnitudeTarget, 0f, 1f);
        shakeMagnitude = Mathf.Lerp(shakeMagnitude, shakeMagnitudeTarget, Time.deltaTime * shakeLerpSpeed);
        globalEvents.ShakeCameraPersistent?.Invoke(shakeMagnitude);
    }

    private void EmitComboSound(BoostGainTiers comboTier)
    {
        if (audioManager == null || soundData == null) return;

        switch (comboTier)
        {
            case BoostGainTiers.Nice:
                audioManager.CreateSound(soundData.ComboLow)
                            .WithCustomPitch(0.6f)
                            .WithCustomVolume(0.2f)
                            .SetMixerGroup(soundData.ScoreSoundsMixer)
                            .WithPosition(transform.position)
                            .Play();
                break;
            case BoostGainTiers.Great:
                audioManager.CreateSound(soundData.ComboMedium)
                            .WithCustomPitch(0.6f)
                            .WithCustomVolume(0.2f)
                            .SetMixerGroup(soundData.ScoreSoundsMixer)
                            .WithPosition(transform.position)
                            .Play();
                break;
            case BoostGainTiers.Perfect:
                audioManager.CreateSound(soundData.ComboHigh)
                            .WithCustomPitch(0.6f)
                            .WithCustomVolume(0.2f)
                            .SetMixerGroup(soundData.ScoreSoundsMixer)
                            .WithPosition(transform.position)
                            .Play();
                break;
        }
    }

    private void CheckForCombo()
    {
        isBufferActive = comboBufferTimer > 0f;
        if (!isBufferActive && wasBufferActive)
        {
            BoostGainTiers comboTier = BoostGainTiers.Nice;
            if(highestWallCount <= comboThresholds[BoostGainTiers.Nice])
            {
                comboTier = (closestDistance < wallDetectionRange / 3) ? BoostGainTiers.Great : BoostGainTiers.Nice;
            }
            else if (highestWallCount <= comboThresholds[BoostGainTiers.Great])
            {
                comboTier = (closestDistance < wallDetectionRange / 3) ? BoostGainTiers.Perfect : BoostGainTiers.Great;
            }
            else
            {
                comboTier = BoostGainTiers.Perfect;
            }
            EmitComboSound(comboTier);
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

        float closestDist = CheckDistanceToClosestWall();
        if (closestDist < wallDetectionRange / 2)
        {
            playerData.GainEnergy(2);
        }
        else
        {
            playerData.GainEnergy();
        }
        
    }

    private void TryPlayGainSound()
    {
        if (climbingPitchResetTimer > 0)
        {
            climbingPitchResetTimer -= Time.deltaTime;
        }

        if (playerData.CurrentEnergy >= playerData.MaxEnergy) return;
        if (collidersInRange.Length == 0) return;
        if (audioManager == null || soundData == null) return;

        if (soundIntervalTimer > 0f)
        {
            soundIntervalTimer -= Time.deltaTime;
            return;
        }
        soundIntervalTimer = soundInterval;

        if (climbingPitchResetTimer > 0)
        {
            float pitchStep = (maxPitch - minPitch) / pitchSteps;
            currentPitch = Mathf.Clamp(currentPitch + pitchStep, minPitch, maxPitch);
            climbingPitchResetTimer -= Time.deltaTime;
        }
        else
        {
            currentPitch = minPitch;
        }

        audioManager.CreateSound(soundData.BoostGain)
                    .WithCustomPitch(currentPitch)
                    .WithCustomVolume(0.6f)
                    .SetMixerGroup(soundData.ScoreSoundsMixer)
                    .WithPosition(transform.position)
                    .Play();
        climbingPitchResetTimer = climbingPitchResetDuration;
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
        float closestDist = wallDetectionRange;

        foreach (Vector3 dir in rayDirections)
        {
            if (Physics.Raycast(transform.position, dir, out RaycastHit hit, wallDetectionRange, wallMask, QueryTriggerInteraction.Ignore))
            {
                if (hit.distance < closestDist)
                {
                    closestDist = hit.distance;
                }
            }
        }

        return closestDist;
    }
}
