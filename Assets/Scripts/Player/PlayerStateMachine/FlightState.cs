using UnityEngine;

public abstract class FlightState : BaseState<FlightStateMachine.EFlightState>
{
    protected float localTime = 0f;
    protected float fixedLocalTime = 0f;
    protected PlayerData playerData;

    protected FlightStateMachineContext Context;
    public FlightState(FlightStateMachineContext context, FlightStateMachine.EFlightState stateKey) : base(stateKey)
    {
        Context = context;
        playerData = Resources.Load<PlayerData>(nameof(PlayerData));
    }

    public override void EnterState()
    {
        localTime = 0f;
        fixedLocalTime = 0f;
    }

    public override void UpdateState()
    {
        localTime += Time.deltaTime;
        playerData.UpdateSpeed((int)Context.PlayerRigidbody.linearVelocity.magnitude);
    }

    public override void FixedUpdateState()
    {
        fixedLocalTime += Time.deltaTime;
    }
}
