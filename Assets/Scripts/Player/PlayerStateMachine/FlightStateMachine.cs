using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(FlightStateMachineContext))]
public class FlightStateMachine : StateMachine<FlightStateMachine.EFlightState>
{
    public enum EFlightState
    {
        Glide, 
        Boost,
        Perch,
        TakeoffAnticipation,
        Takeoff
    }

    [SerializeField] private FlightStateMachineContext context;
    [SerializeField] private EFlightState startingState = EFlightState.Glide;

    void Awake()
    {
        InitializeStates();
    }

    void InitializeStates()
    {
        States.Add(EFlightState.Glide, new GlideState(context, EFlightState.Glide));
        States.Add(EFlightState.Boost, new BoostState(context, EFlightState.Boost));
        States.Add(EFlightState.Perch, new PerchState(context, EFlightState.Perch));
        States.Add(EFlightState.TakeoffAnticipation, new TakeoffAnticipationState(context, EFlightState.TakeoffAnticipation));
        States.Add(EFlightState.Takeoff, new TakeoffState(context, EFlightState.TakeoffAnticipation));

        currentState = States[startingState];
    }
}
