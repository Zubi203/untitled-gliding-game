using PooledAudioSystem;
using UnityEngine;

public class BoostState : FlightState
{
    private float flapDuration = 0.5f;
    private float roll, tiltLerpValue;
    private AudioManager audioManager => ServiceLocator.Instance.GetService<AudioManager>();
    private SoundData soundData => Resources.Load<SoundData>(nameof(SoundData));
    private bool flapSoundPlayed = true;
    
    public BoostState(FlightStateMachineContext context, FlightStateMachine.EFlightState stateKey) : base(context , stateKey)
    {
        Context = context;
    }

    public override void EnterState()
    {
        base.EnterState();
        Context.PlayerVFX.EnergyReleasedEffect();

        GlobalEvents globalEvents = Resources.Load<GlobalEvents>(nameof(GlobalEvents)); 
        globalEvents.ShakeCamera?.Invoke(2f, 0.5f);

        if(audioManager != null && soundData != null)
        {
            audioManager.CreateSound(soundData.BoostBoom)
                        .WithRandomPitch()
                        .SetMixerGroup(soundData.SoundEffectsMixer)
                        .WithPosition(Context.PlayerTransform.position)
                        .Play();
        }
    }
    public override void ExitState()
    {
        if(playerData.CurrentEnergy >= playerData.minEnergyConsumed)
        {
            Context.PlayerVFX.EnergyChargedEffect();
        }
        else
        {
            Context.PlayerVFX.EnergyExhaustedEffect();
        }
        
    }
    public override void UpdateState()
    {
        base.UpdateState(); 
        playerData.ConsumeEnergy();

        GlideRotation();
        Context.PlayerAnimation.LookAtRotationDirection();
        FlapWings();
    }
    public override void FixedUpdateState()
    {
        base.FixedUpdateState();
        BoostedMovement();
    }
    public override FlightStateMachine.EFlightState GetNextState()
    {
        if (playerData.CurrentEnergy <= 0f)
        {
            return FlightStateMachine.EFlightState.Glide;
        }

        if (!Context.InputHandler.specialActionInput && localTime > flapDuration)
        {
            return FlightStateMachine.EFlightState.Glide;
        }

        return StateKey;
    }
    public override void OnTriggerEnter(Collider other){}
    public override void OnTriggerStay(Collider other){}
    public override void OnTriggerExit(Collider other){}

    private void BoostedMovement()
    {
        float currentSpeed = Context.CurrentVelocity.magnitude;
        float boostAccelerationMultiplier;
        if (currentSpeed < Context.CurrentSpeedCap)
        {
            boostAccelerationMultiplier = 1.0f;
        }
        else
        {
            float speedPercent = currentSpeed / Context.BoostedMaxSpeed;
            boostAccelerationMultiplier = Context.BoostSoftCapCurve.Evaluate(speedPercent) * 0.2f;
        }
        currentSpeed += Context.BoostAcceleration * boostAccelerationMultiplier * Time.fixedDeltaTime;
        if (currentSpeed > Context.CurrentSpeedCap) Context.CurrentSpeedCap = currentSpeed;
        Context.CurrentSpeedCap = Mathf.Clamp(Context.CurrentSpeedCap, Context.MaxSpeed, Context.BoostedMaxSpeed);


        currentSpeed = Mathf.Clamp(currentSpeed, 1f, Context.CurrentSpeedCap);
        Context.CurrentVelocity = currentSpeed * Context.PlayerTransform.forward;
        Context.PlayerRigidbody.linearVelocity = Context.CurrentVelocity;
    }

    private void GlideRotation()
    {
        float inputX = Context.InputHandler.inputX;
        roll += inputX * Context.TiltStrength;
        roll = Mathf.Clamp(roll, -Context.MaxTilt, Context.MaxTilt);

        if (inputX == 0f)
        {
            roll = Mathf.Lerp(roll, 0f, tiltLerpValue);
            tiltLerpValue += Time.deltaTime;
        }
        else
        {
            tiltLerpValue = 0f;
        }

 
        float pitch = Context.InputHandler.rotationInput.x;

        float yaw = Context.InputHandler.rotationInput.y;

        //separate pitch + yaw and roll rotations so roll is unaffected by turn speed multipliers
        Quaternion targetRotation = Quaternion.Euler(pitch, yaw, Context.PlayerTransform.eulerAngles.z);
        Quaternion rollRotation = Quaternion.Euler(Context.PlayerTransform.eulerAngles.x, Context.PlayerTransform.eulerAngles.y, -roll);

        // slower turn rate when moving at higher speeds
        float rotateSpeed;
        float rollSpeed = Context.MaxRotationChangeRate;
        if (Context.CurrentVelocity.magnitude < Context.MinSpeed)
        {
            rotateSpeed = Context.MinRotationChangeRate;
        }
        else
        {
            float speedPercent = Context.PlayerRigidbody.linearVelocity.magnitude / Context.MaxSpeed;
            rotateSpeed = Context.MaxRotationChangeRate * Context.RotationChangeRateCurve.Evaluate(speedPercent);
        }
        
        rotateSpeed = Mathf.Clamp(rotateSpeed, Context.MinRotationChangeRate, Context.MaxRotationChangeRate);
        Context.PlayerTransform.rotation = Quaternion.Slerp(Context.PlayerTransform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
        Context.PlayerTransform.rotation = Quaternion.Slerp(Context.PlayerTransform.rotation, rollRotation, rollSpeed * Time.deltaTime);
    }

    private void FlapWings()
    {
        float flapStartPercent = 0.6f;

        float flapTimeElapsed = localTime % flapDuration;
        float lerpPercent = flapTimeElapsed / flapDuration;

        Context.PlayerAnimation.WingSpreadWeight = Mathf.Lerp(Context.PlayerAnimation.WingSpreadWeight, 0.0f, Time.deltaTime * 10f);

        if (lerpPercent < flapStartPercent)
        {
            flapSoundPlayed = false;

            float newLerpPercent = lerpPercent / flapStartPercent;
            Context.PlayerAnimation.WingsToFlapStart(newLerpPercent);
            Context.PlayerAnimation.MoveTail(ProceduralTail.Directions.Up);
        }
        else
        {
            if(!flapSoundPlayed && lerpPercent > 0.7f)
            {
                if(audioManager != null && soundData != null)
                {
                    audioManager.CreateSound(soundData.Flap)
                                .WithCustomVolume(0.5f)
                                .WithRandomPitch(0.1f)
                                .SetMixerGroup(soundData.SoundEffectsMixer)
                                .WithPosition(Context.PlayerTransform.position)
                                .Play();
                }
                flapSoundPlayed = true;
            }

            float newLerpPercent = (lerpPercent - flapStartPercent) / (1.0f - flapStartPercent);
            Context.PlayerAnimation.WingsToFlapEnd(newLerpPercent);
            Context.PlayerAnimation.MoveTail(ProceduralTail.Directions.Down);
        }
    }
}
