using Unity.GraphToolkit.Editor.GraphVisualization;
using UnityEngine;

public class GlideState : FlightState
{
    private float maxWingSpreadWeight = 1f;
    private float minWingSpreadWeight = 0f;
    private float wingSpreadSpeed = 5f;
    private float currentSpeed, roll, tiltLerpValue;
    private bool hasEnoughEnergy, hadEnoughEnergy;

    public GlideState(FlightStateMachineContext context, FlightStateMachine.EFlightState stateKey) : base(context , stateKey)
    {
        Context = context;

        Context.CurrentVelocity = Context.PlayerTransform.forward * Context.MinSpeed * 2;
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
        Vector3 thrustComponent = Vector3.Project(Context.CurrentVelocity, Context.PlayerTransform.forward);
        float thrustFactor = Vector3.Dot(Context.PlayerTransform.forward, Vector3.down);
        float thrustMagnitude = thrustFactor * Context.GlideAcceleration * Time.fixedDeltaTime;
        thrustComponent += thrustMagnitude * Context.PlayerTransform.forward;
        //thrustComponent = Vector3.Max(thrustComponent, Vector3.zero);
        

        // Gravitational acceleration
        Vector3 gravityComponent = Vector3.Project(Context.CurrentVelocity, Vector3.down);
        float gravityFactor = Mathf.Abs( Vector3.Dot(Context.PlayerTransform.forward, Vector3.down) );
        float gravityMagnitude = gravityFactor * Context.GravityAcceleration * Time.fixedDeltaTime;
        gravityComponent += gravityMagnitude * Vector3.down;

        // Net velocity
        Vector3 netVelocity = thrustComponent + gravityComponent;
        Context.CurrentVelocity = netVelocity;
        Context.CurrentVelocity = Vector3.ClampMagnitude(Context.CurrentVelocity, Context.MaxSpeed);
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

        // pitch follows velocity direction at low speeds
        float pitch;
        if (Context.CurrentVelocity.magnitude < Context.MinSpeed)
        {
            Quaternion velocityRotationDir = Quaternion.LookRotation(Context.CurrentVelocity);
            Context.InputHandler.rotationInput.x = velocityRotationDir.eulerAngles.x;
        }
        pitch = Context.InputHandler.rotationInput.x;

        float yaw = Context.InputHandler.rotationInput.y;

        Quaternion targetRotation = Quaternion.Euler(pitch, yaw, -roll);

        float speedPercent = 1f - (Context.PlayerRigidbody.linearVelocity.magnitude / Context.MaxSpeed);
        float rotateSpeed = Context.MaxRotationChangeRate * speedPercent;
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
