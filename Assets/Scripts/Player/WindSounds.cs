using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(AudioSource))]
public class WindSounds : MonoBehaviour
{
    private static readonly Vector3[] rayDirections = new Vector3[]
    {
        Vector3.up, Vector3.down, Vector3.left, Vector3.right, Vector3.forward, Vector3.back,
        new Vector3(1, 1, 1).normalized, new Vector3(-1, 1, 1).normalized,
        new Vector3(1, -1, 1).normalized, new Vector3(-1, -1, 1).normalized,
        new Vector3(1, 1, -1).normalized, new Vector3(-1, 1, -1).normalized,
        new Vector3(1, -1, -1).normalized, new Vector3(-1, -1, -1).normalized
    };

    [SerializeField] private LayerMask wallMask = 8;
    [SerializeField] private Rigidbody targetRigidbody;
    [SerializeField] private float minWindPitch = 0.5f;
    [SerializeField] private float maxWindPitch = 1.3f;
    [SerializeField] private float minWindVolume = 0.2f;
    [SerializeField] private float maxWindVolume = 0.7f;
    [SerializeField] private float maxTargetSpeed = 500f;
    [SerializeField] private float maxWallDistance = 100f;
    private SoundData soundData;
    private AudioSource audioSource;
    private Collider[] collidersInRange;
    private List<Vector3> closestPoints = new List<Vector3>();
    void Start()
    {
        soundData = Resources.Load<SoundData>(nameof(SoundData));
        audioSource = GetComponent<AudioSource>();

        audioSource.loop = true;
        audioSource.clip = soundData.AirWoosh;
        audioSource.outputAudioMixerGroup = soundData.SoundEffectsMixer;
        audioSource.Play();
    }

    void Update()
    {
        AdjustPitch();
    }
    void FixedUpdate()
    {
        AdjustVolume();
    }

    private void AdjustPitch()
    {
        float speedPercent = targetRigidbody.linearVelocity.magnitude / maxTargetSpeed;
        float range = maxWindPitch - minWindPitch;
        float pitch = (range * speedPercent) + minWindPitch;
        pitch = Mathf.Clamp(pitch, minWindPitch, maxWindPitch);
        audioSource.pitch = pitch;
    }

    private void AdjustVolume()
    {
        float currentWallDist = CheckDistanceToClosestWall();
        float distancePercent = Mathf.Clamp01(1f - (currentWallDist / maxWallDistance));
        Debug.Log(distancePercent);
        float range = maxWindVolume - minWindVolume;
        float volume = (range * distancePercent) + minWindVolume;
        volume = Mathf.Clamp(volume, minWindVolume, maxWindVolume);
        audioSource.volume = volume;
    }

    private float CheckDistanceToClosestWall()
    {
        float closestDist = maxWallDistance;

        foreach (Vector3 dir in rayDirections)
        {
            if (Physics.Raycast(transform.position, dir, out RaycastHit hit, maxWallDistance, wallMask, QueryTriggerInteraction.Ignore))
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
