using System;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;

public class AtmosphericParticles : MonoBehaviour
{
    [SerializeField] private Transform followTarget;
    [SerializeField] private float rotationSpeed = 50f;
    [SerializeField] private float maxTargetSpeed = 500f;
    [SerializeField] private List<ParticleSystem> atmosphereParticles = new List<ParticleSystem>();
    private List<Vector2> particleDefaultSpeeds = new List<Vector2>();

    void Start()
    {
        particleDefaultSpeeds.Clear();
        foreach(ParticleSystem particles in atmosphereParticles)
        {
            var main = particles.main;
            float min = main.startSpeed.constantMin;
            float max = main.startSpeed.constantMax;
            particleDefaultSpeeds.Add(new Vector2(min, max));
        }
    }
    void Update()
    {
        if (followTarget == null) return;

        AdjustParticleSpeeds();

        FollowTarget();
    }

    private void FollowTarget()
    {
        transform.position = followTarget.position;

        Vector3 targetEulerAngles = new Vector3(followTarget.eulerAngles.x, followTarget.eulerAngles.y, 0f);
        Quaternion targetRotation = Quaternion.Euler(targetEulerAngles);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
    }

    private void AdjustParticleSpeeds()
    {
        float minMultiplier = 0.2f;
        float maxMultiplier = 3f;
        Rigidbody targetRigidbody;

        if (!followTarget.TryGetComponent(out targetRigidbody)) return;

        float speedPercent = targetRigidbody.linearVelocity.magnitude / maxTargetSpeed;
        float range = maxMultiplier - minMultiplier;
        float currentMultiplier = (speedPercent * range) + minMultiplier;
        currentMultiplier = Mathf.Clamp(currentMultiplier, minMultiplier, maxMultiplier);

        for (int i = 0; i < atmosphereParticles.Count; i++)
        {
            var main = atmosphereParticles[i].main;
            float min = particleDefaultSpeeds[i].x * currentMultiplier;
            float max = particleDefaultSpeeds[i].y * currentMultiplier;
            main.startSpeed = new ParticleSystem.MinMaxCurve(min, max);
        }
    }
}
