using UnityEngine;

public class TakeoffAnticipationState : FlightState
{
    public TakeoffAnticipationState(FlightStateMachineContext context, FlightStateMachine.EFlightState stateKey) : base(context , stateKey)
    {
        Context = context;
    }

    public override void EnterState(){}
    public override void ExitState(){}
    public override void UpdateState(){}
    public override void FixedUpdateState(){}
    public override FlightStateMachine.EFlightState GetNextState()
    {
        throw new System.NotImplementedException();
    }
    public override void OnTriggerEnter(Collider other){}
    public override void OnTriggerStay(Collider other){}
    public override void OnTriggerExit(Collider other){}
}
