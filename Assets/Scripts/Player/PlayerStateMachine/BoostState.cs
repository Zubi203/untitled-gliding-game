using UnityEngine;

public class BoostState : FlightState
{
    private float minDuration;
    private float flapDuration = 0.3f;
    private float wingFlapWeight = 1f;
    private float wingSpreadSpeed = 5f;
    private float roll, tiltLerpValue;

    
    public BoostState(FlightStateMachineContext context, FlightStateMachine.EFlightState stateKey) : base(context , stateKey)
    {
        Context = context;
    }

    public override void EnterState()
    {
        base.EnterState();
        Context.PlayerVFX.EnergyReleasedEffect();

        //GlobalEvents globalEvents = Resources.Load<GlobalEvents>(nameof(GlobalEvents)); 
        //globalEvents.ShakeCamera.Invoke(3f, 0.5f);

        float fps = 1f / Time.unscaledDeltaTime;
        float energyConsumedPerFrame = playerData.EnergyConsumptionRate * Time.unscaledDeltaTime;
        float energyConsumedPerSecond = fps * energyConsumedPerFrame;
        minDuration = playerData.minEnergyConsumed / energyConsumedPerSecond;
    }
    public override void ExitState()
    {
        Context.PlayerVFX.EnergyExhaustedEffect();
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
        float flapStartPercent = 0.7f;
        float flapEndPercent = 0.9f;

        float flapTimeElapsed = localTime % flapDuration;
        float lerpPercent = flapTimeElapsed / flapDuration;

        if (lerpPercent < flapStartPercent)
        {
            float newLerpPercent = lerpPercent / flapStartPercent;
            Context.PlayerAnimation.WingsToFlapStart(newLerpPercent);
        }
        else if(lerpPercent < flapEndPercent)
        {
            float newLerpPercent = (lerpPercent - flapStartPercent) / (flapEndPercent - flapStartPercent);
            Context.PlayerAnimation.WingsToFlapEnd(newLerpPercent);
        }
        else
        {
            Context.PlayerAnimation.WingsToIdle();
        }
        
        Context.PlayerAnimation.WingSpreadRig.weight = Mathf.Lerp(Context.PlayerAnimation.WingSpreadRig.weight, wingFlapWeight, wingSpreadSpeed * Time.deltaTime);
    }
}
