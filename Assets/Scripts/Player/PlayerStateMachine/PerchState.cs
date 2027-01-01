using System.Collections;
using UnityEngine;

public class PerchState : FlightState
{
    private Vector3 startPos;
    private float yOffset = 0.03f;
    private bool takeoffTriggered = false;
    private float takeoffDelay = 0.05f, takeoffDelayTimer;
    private GlobalEvents globalEvents;

    public PerchState(FlightStateMachineContext context, FlightStateMachine.EFlightState stateKey) : base(context , stateKey)
    {
        Context = context;
        globalEvents = Resources.Load<GlobalEvents>(nameof(GlobalEvents));
    }

    public override void EnterState()
    {
        base.EnterState();
        Context.PlayerVFX.EnergyExhaustedEffect();
        startPos = Context.PlayerTransform.position;
        takeoffTriggered = false;
        takeoffDelayTimer = 0f;

        globalEvents.PlayButtonPressed.AddListener(OnTakeoff);
    }
    public override void ExitState()
    {
        globalEvents.PlayButtonPressed.RemoveListener(OnTakeoff);
    }
    public override void UpdateState()
    {
        base.UpdateState();
        float time = 0.5f * Mathf.Sin(localTime * 3) + 0.5f;
        time = Mathf.Clamp01(time);
        Context.PlayerAnimation.IdleAnimation(time);

        float posY = startPos.y - time * yOffset;
        Context.PlayerTransform.position = new Vector3(startPos.x, posY, startPos.z);

        if (takeoffTriggered && takeoffDelayTimer < takeoffDelay)
        {
            takeoffDelayTimer += Time.deltaTime;
        }

        Context.PlayerAnimation.TryGroundLegs();
    }
    public override void FixedUpdateState(){}
    public override FlightStateMachine.EFlightState GetNextState()
    {
        if (takeoffDelayTimer >= takeoffDelay) return FlightStateMachine.EFlightState.Takeoff;
        return StateKey;
    }
    public override void OnTriggerEnter(Collider other){}
    public override void OnTriggerStay(Collider other){}
    public override void OnTriggerExit(Collider other){}

    private void OnTakeoff()
    {
        takeoffTriggered = true;
    }
}
