using UnityEngine;

public class BoostState : FlightState
{
    private PlayerData playerData;
    private float minDuration;
    private float flapDuration = 0.4f;
    private float wingFlapWeight = 1f;
    private float wingSpreadSpeed = 5f;
    private float currentTilt, tiltLerpValue;

    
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
        
        playerData = Resources.Load<PlayerData>(nameof(PlayerData));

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

        if (!Context.InputHandler.specialActionInput && localTime > minDuration)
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
        float currentSpeed = Context.CurrentVelocity.magnitude + Context.BoostAcceleration * Time.fixedDeltaTime;
        Context.CurrentVelocity = currentSpeed * Context.PlayerTransform.forward;
        Context.PlayerRigidbody.linearVelocity = Vector3.ClampMagnitude(Context.CurrentVelocity, Context.MaxSpeed);
    }

    private void GlideRotation()
    {
        float inputX = Context.InputHandler.inputX;
        currentTilt += inputX * Context.TiltStrength;
        currentTilt = Mathf.Clamp(currentTilt, -Context.MaxTilt, Context.MaxTilt);

        if (inputX == 0f)
        {
            currentTilt = Mathf.Lerp(currentTilt, 0f, tiltLerpValue);
            tiltLerpValue += Time.deltaTime;
        }
        else
        {
            tiltLerpValue = 0f;
        }

        Quaternion targetRotation = Quaternion.Euler(Context.InputHandler.rotationInput.x, Context.InputHandler.rotationInput.y, -currentTilt);

        float speedPercent = 1f - (Context.PlayerRigidbody.linearVelocity.magnitude / Context.MaxSpeed);
        float rotateSpeed = Context.MaxRotationChangeRate * speedPercent;
        rotateSpeed = Mathf.Clamp(rotateSpeed, Context.MinRotationChangeRate, Context.MaxRotationChangeRate);
        Context.PlayerTransform.rotation = Quaternion.Slerp(Context.PlayerTransform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
    }

    private void FlapWings()
    {
        float flapStartPercent = 0.3f;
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
