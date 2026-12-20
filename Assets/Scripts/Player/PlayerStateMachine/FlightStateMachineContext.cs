using UnityEngine;
using UnityEngine.Assertions;

public class FlightStateMachineContext: MonoBehaviour
{

    [Header("Forces")]
    [SerializeField] private float maxTilt = 50f;
    [SerializeField] private float tiltStrength = 500f;
    [SerializeField] private float maxRotationChangeRate = 8f;
    [SerializeField] private float minRotationChangeRate = 2f;
    [SerializeField] private AnimationCurve rotationChangeRateCurve;
    [SerializeField] private AnimationCurve downwardThrustCurve;
    [SerializeField] private AnimationCurve upwardThrustCurve;
    [SerializeField] private AnimationCurve terminalVelocityCurve;
    [SerializeField] private AnimationCurve boostSoftCapCurve;

    [Header("Velocities")]
    [SerializeField] private float boostAcceleration = 200f;
    [SerializeField] private float glideAcceleration = 130f;
    [SerializeField] private float minSpeed = 30f;
    [SerializeField] private float maxSpeed = 300f;
    [SerializeField] private float boostedMaxSpeed = 500f;
    [SerializeField] private float gravityAcceleration = 30f;

    [Header("Object References")]
    [SerializeField] private Rigidbody playerRigidbody;
    [SerializeField] private PlayerInput inputHandler;
    [SerializeField] private FlightJuice flightJuice;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private PlayerProceduralAnimation playerAnimation;
    [SerializeField] private PlayerVisualEffects playerVFX;

    void Awake()
    {
        AssertReferences();

        flightJuice.maxPlayerSpeed = maxSpeed;
        playerRigidbody.useGravity = false;
        playerRigidbody.linearDamping = 0;

        CurrentSpeedCap = maxSpeed;
    }

    void AssertReferences()
    {
        Assert.IsNotNull(playerRigidbody, "Player Rigidbody has not been assigned");
        Assert.IsNotNull(inputHandler, "Player Input has not been assigned");
        Assert.IsNotNull(flightJuice, "Flight Juice has not been assigned");
        Assert.IsNotNull(playerTransform, "Player Transform has not been assigned");
        Assert.IsNotNull(playerAnimation, "Player Animation has not been assigned");
        Assert.IsNotNull(playerVFX, "Player Visual Effects has not been assigned");
    }

    [System.NonSerialized] public Vector3 CurrentVelocity;
    [System.NonSerialized] public float CurrentSpeedCap;

    // Read-only fields
    public Rigidbody PlayerRigidbody => playerRigidbody;
    public PlayerInput InputHandler => inputHandler;
    public FlightJuice FlightJuiceComponent => flightJuice;
    public PlayerProceduralAnimation PlayerAnimation => playerAnimation;
    public Transform PlayerTransform => playerTransform;
    public PlayerVisualEffects PlayerVFX => playerVFX;
    public float TiltStrength => tiltStrength;
    public float MaxTilt => maxTilt;
    public float MaxRotationChangeRate => maxRotationChangeRate;
    public float MinRotationChangeRate => minRotationChangeRate;
    public float GravityAcceleration => gravityAcceleration;
    public float MinSpeed => minSpeed;
    public float MaxSpeed => maxSpeed;
    public float BoostedMaxSpeed => boostedMaxSpeed;
    public float GlideAcceleration => glideAcceleration;
    public float BoostAcceleration => boostAcceleration;
    public AnimationCurve RotationChangeRateCurve => rotationChangeRateCurve;
    public AnimationCurve DownwardThrustCurve => downwardThrustCurve;
    public AnimationCurve UpwardThrustCurve => upwardThrustCurve;
    public AnimationCurve TerminalVelocityCurve => terminalVelocityCurve;
    public AnimationCurve BoostSoftCapCurve => boostSoftCapCurve;
}
