using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Assertions;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private float sensitivity = 1f;
    [SerializeField] private float maxPitchRange = 90f;
    [SerializeField] private float rotationSpeed = 500f;
    [SerializeField] private Rigidbody playerRigidbody;

    [System.NonSerialized] public Vector3 rotationInput;
    [System.NonSerialized] public float inputX, inputY;
    [System.NonSerialized] public bool specialActionInput;
    private InputAction moveAction, specialAction;
    private float rotationInputX, rotationInputY;
    [System.NonSerialized] public bool overrideRotationX = false;
    private bool inputDisabled = false;

    void Awake()
    {
        inputDisabled = false;
        Assert.IsNotNull(inputActions, "Input Actions Asset has not been assigned");
        Resources.Load<GlobalEvents>(nameof(GlobalEvents)).PlayerCrashed.AddListener(OnPlayerCrashed);
    }

    void OnEnable()
    {
        inputActions.FindActionMap("Player").Enable();
    }

    void OnDisable()
    {
        inputActions.FindActionMap("Player").Disable();
    }

    private void OnPlayerCrashed()
    {
        inputDisabled = true;
    }

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        specialAction = InputSystem.actions.FindAction("Special");
        rotationInput = transform.rotation.eulerAngles;
    }

    void FixedUpdate()
    {
        if (inputDisabled) return;

        GetRotationInputX();
        GetRotationInputY();
        rotationInput = new Vector3(rotationInputX, rotationInputY, transform.eulerAngles.z);
    }

    void Update()
    {
        if (inputDisabled) return;
        specialActionInput = specialAction.IsPressed();
    }

    void GetRotationInputX()
    {
        
        Vector2 input = moveAction.ReadValue<Vector2>();
        inputY = input.y;
        
        if (overrideRotationX) 
        {
            rotationInputX = rotationInput.x;
            return;
        }

        if (inputY == 0) return;

        rotationInputX += inputY * sensitivity;
        rotationInputX = Mathf.Clamp(rotationInputX, -maxPitchRange, maxPitchRange);
    }

    void GetRotationInputY()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();
        inputX = input.x;

        if (inputX == 0) return;

        rotationInputY += inputX * sensitivity;
    }
}
