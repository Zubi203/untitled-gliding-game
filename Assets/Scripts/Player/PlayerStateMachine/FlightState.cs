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
        playerData.UpdateSpeed(Context.PlayerRigidbody.linearVelocity);
        
    }

    public override void FixedUpdateState()
    {
        fixedLocalTime += Time.deltaTime;
    }

    protected void MoveTailWithInput()
    {
        if(Context.InputHandler.inputX > 0)
        {
            Context.PlayerAnimation.MoveTail(ProceduralTail.Directions.Left);
            return;
        }
        else if (Context.InputHandler.inputX < 0)
        {
            Context.PlayerAnimation.MoveTail(ProceduralTail.Directions.Right);
            return;
        }

        if(Context.InputHandler.inputY > 0)
        {
            Context.PlayerAnimation.MoveTail(ProceduralTail.Directions.Up);
            return;
        }
        else if (Context.InputHandler.inputY < 0)
        {
            Context.PlayerAnimation.MoveTail(ProceduralTail.Directions.Down);
            return;
        }

        Context.PlayerAnimation.MoveTail(ProceduralTail.Directions.Neutral);
    }
}
