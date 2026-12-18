
using UnityEngine;

public class GlideState : FlightState
{
    private float maxWingSpreadWeight = 1f;
    private float minWingSpreadWeight = 0f;
    private float wingSpreadSpeed = 5f;
    private float roll, tiltLerpValue;
    private bool hasEnoughEnergy, hadEnoughEnergy;

    public GlideState(FlightStateMachineContext context, FlightStateMachine.EFlightState stateKey) : base(context , stateKey)
    {
        Context = context;

        PlayerData playerData = Resources.Load<PlayerData>(nameof(PlayerData));
        if (playerData.CurrentVelocity == Vector3.zero)
        {
            Context.CurrentVelocity = Context.PlayerTransform.forward * Context.MinSpeed * 2;
        }
        else
        {
            Context.PlayerRigidbody.linearVelocity = Context.PlayerTransform.forward * playerData.CurrentVelocity.magnitude;
        }
    }

    public override void EnterState()
    {
        base.EnterState();
    }
    public override void ExitState(){}
    public override void UpdateState()
    {
        base.UpdateState();
        GlideRotation();
        Context.PlayerAnimation.LookAtRotationDirection();
        SpreadWings();

        // emit energy charged effect when enough energy is avaiable
        // check if energy was available previous frame so effect doesnt repeat
        hasEnoughEnergy = playerData.CurrentEnergy >= playerData.minEnergyConsumed;
        if (hasEnoughEnergy && !hadEnoughEnergy)
        {
            Context.PlayerVFX.EnergyChargedEffect();
        }
        hadEnoughEnergy = hasEnoughEnergy;
    }
    public override void FixedUpdateState()
    {
        base.FixedUpdateState();
        GlideMovement();
    }
    public override FlightStateMachine.EFlightState GetNextState()
    {
        hasEnoughEnergy = playerData.CurrentEnergy >= playerData.minEnergyConsumed;
        if (Context.InputHandler.specialActionInput && hasEnoughEnergy)
        {
            return FlightStateMachine.EFlightState.Boost;
        }

        return StateKey;
    }
    public override void OnTriggerEnter(Collider other){}
    public override void OnTriggerStay(Collider other){}
    public override void OnTriggerExit(Collider other){}

    private void GlideMovement()
    {
        // Forward acceleration
        float thrustFactor = Vector3.Dot(Context.PlayerTransform.forward, Vector3.down);
        thrustFactor *= (thrustFactor < 0) ? 0.5f : 1f;
        float thrustMagnitude = Context.CurrentVelocity.magnitude + thrustFactor * Context.GlideAcceleration * Time.fixedDeltaTime;
        if (thrustMagnitude < Context.CurrentSpeedCap && Context.CurrentSpeedCap > Context.MaxSpeed)
        {
            Context.CurrentSpeedCap = thrustMagnitude;
        }
        thrustMagnitude = Mathf.Clamp(thrustMagnitude, 1f, Context.CurrentSpeedCap);
        Vector3 thrust = thrustMagnitude * Context.PlayerTransform.forward;
        

        // Gravitational acceleration
        Vector3 gravity = Context.GravityAcceleration * Vector3.down;

        // Net velocity
        Context.CurrentVelocity = thrust;
        Context.PlayerRigidbody.linearVelocity = Context.CurrentVelocity + gravity;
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

        // pitch follows velocity direction at low speeds
        float pitch;
        if (Context.CurrentVelocity.magnitude < Context.MinSpeed)
        {
            Context.InputHandler.overrideRotationX = true;
            Quaternion velocityRotationDir = Quaternion.LookRotation(Context.PlayerRigidbody.linearVelocity);
            Context.InputHandler.rotationInput.x = velocityRotationDir.eulerAngles.x;
        }
        else
        {
            Context.InputHandler.overrideRotationX = false;
        }
        pitch = Context.InputHandler.rotationInput.x;

        float yaw = Context.InputHandler.rotationInput.y;

        Quaternion targetRotation = Quaternion.Euler(pitch, yaw, -roll);

        float rotateSpeed;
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
    }

    private void SpreadWings()
    {
        Context.PlayerAnimation.WingsToIdle();

        float weightRange = maxWingSpreadWeight - minWingSpreadWeight;
        float pitchFactor = Vector3.Dot(Context.PlayerTransform.forward, Vector3.down);
        pitchFactor = 1f - pitchFactor;
        float targetWeight = (weightRange * pitchFactor) + minWingSpreadWeight;
        Context.PlayerAnimation.WingSpreadRig.weight = Mathf.Lerp(Context.PlayerAnimation.WingSpreadRig.weight, targetWeight, wingSpreadSpeed * Time.deltaTime);
    }



}
