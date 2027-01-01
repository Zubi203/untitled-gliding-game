using UnityEngine;
using PooledAudioSystem;

public class TakeoffState : FlightState
{
    float flapDuration = 0.7f;
    bool flapSoundPlayed = false;
    private float upwardSpeed = 10f;
    private AudioManager audioManager => ServiceLocator.Instance.GetService<AudioManager>();
    private SoundData soundData => Resources.Load<SoundData>(nameof(SoundData));
    private bool visualEffectPlayed = false;
    private Vector3 startPos;

    public TakeoffState(FlightStateMachineContext context, FlightStateMachine.EFlightState stateKey) : base(context , stateKey)
    {
        Context = context;
    }

    public override void EnterState()
    {
        base.EnterState();
        startPos = Context.PlayerTransform.position;
        flapSoundPlayed = false;
        visualEffectPlayed = false;
        Context.PlayerAnimation.MoveTail(ProceduralTail.Directions.Up);
    }
    public override void ExitState(){}
    public override void UpdateState()
    {
        base.UpdateState();
        Context.PlayerAnimation.LookAtRotationDirection(true);
        FlapWings();
    }
    public override void FixedUpdateState(){}
    public override FlightStateMachine.EFlightState GetNextState()
    {
        return StateKey;
    }
    public override void OnTriggerEnter(Collider other){}
    public override void OnTriggerStay(Collider other){}
    public override void OnTriggerExit(Collider other){}

    private void FlapWings()
    {
        float flapStartPercent = 0.6f;

        float flapTimeElapsed = localTime;
        float lerpPercent = flapTimeElapsed / flapDuration;

        Context.PlayerAnimation.WingSpreadWeight = Mathf.Lerp(Context.PlayerAnimation.WingSpreadWeight, 0.0f, Time.deltaTime * 10f);

        if (lerpPercent < flapStartPercent)
        {
            flapSoundPlayed = false;

            float newLerpPercent = lerpPercent / flapStartPercent;
            Context.PlayerAnimation.WingsToFlapStart(newLerpPercent);
            if (newLerpPercent > 0.7f)
            {
                Context.PlayerAnimation.MoveTail(ProceduralTail.Directions.Down);
            }
            else
            {
                Context.PlayerAnimation.MoveTail(ProceduralTail.Directions.Up);
            }

            float offset = newLerpPercent * 0.08f;
            Context.PlayerTransform.position = new Vector3(startPos.x + offset, startPos.y - offset, startPos.z);
            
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
            if (newLerpPercent > 0.9f)
            {
                if (!visualEffectPlayed)
                {
                    Context.PlayerVFX.OnFlapEffect();
                    Resources.Load<GlobalEvents>(nameof(GlobalEvents)).ShakeCamera?.Invoke(0.8f, 0.2f);
                    visualEffectPlayed = true;
                }
                Context.PlayerRigidbody.linearVelocity = (Vector3.up * 2 + Context.PlayerTransform.forward).normalized * upwardSpeed;
            }

            Context.PlayerAnimation.WingsToFlapEnd(newLerpPercent);
            Context.PlayerAnimation.MoveTail(ProceduralTail.Directions.Down);
        }
    }
}
