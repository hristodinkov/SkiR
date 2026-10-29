using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{

    [Header("Input Actions")]
    [Space(5)]
    [Tooltip("Add an input action called Player/Boost")]
    public InputActionReference boostAction;
    [Tooltip("Add an input action called Player/TurnLeft")]
    public InputActionReference turnLeftAction;
    [Tooltip("Add an input action called Player/TurnRight")]
    public InputActionReference turnRightAction;
    [Tooltip("Add an input action called Player/TurnLeftXR")]
    public InputActionReference turnLeftActionXR;
    [Tooltip("Add an input action called Player/TurnRightXR")]
    public InputActionReference turnRightActionXR;
    [Tooltip("Add an input action called Player/LeftGrabXR")]
    public InputActionReference leftGrabXR;
    [Tooltip("Add an input action called Player/RightGrabXR")]
    public InputActionReference rightGrabXR;

    [Header("Ski Settings")]
    [Space(5)]
    [Tooltip("The force applied when boosting")]
    [SerializeField]
    private float boostForce = 100f;

    [Tooltip("The speed at which the ski turns")]
    [SerializeField]
    private float skiTurnSpeed = 45f;
    
    [Tooltip("The sensitivity of the camera while testing")]
    [SerializeField]
    private float cameraSensitivity = 10f;

    [Tooltip("Maximum tilt away from upright, in degrees")]
    [SerializeField]
    private float maxTilt = 50f;

    [Tooltip("How far below the player to look for ground")]
    [SerializeField]
    private float groundCheckDistance = 1f;

    [Tooltip("Which layers count as ground")]
    [SerializeField]
    private LayerMask groundLayers;

    [Tooltip("How fast the player go back to base rotation of (0,y,0)")]
    [SerializeField]
    private float airLevelSpeed = 3f;

    private bool isGrounded;


    private Rigidbody rb;
    private Camera playerCamera;

   

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerCamera = GetComponentInChildren<Camera>();
    }

    private void OnEnable()
    {
        boostAction.action.Enable();
        turnLeftAction.action.Enable();
        turnRightAction.action.Enable();
        turnLeftActionXR.action.Enable();
        turnRightActionXR.action.Enable();

        boostAction.action.performed += OnBoost;

    }

    private void OnDisable()
    {
        boostAction.action.Disable();
        turnLeftAction.action.Disable();
        turnRightAction.action.Disable();
        turnLeftActionXR.action.Disable();
        turnRightActionXR.action.Disable();

        boostAction.action.performed -= OnBoost;
    }

    private void Update()
    {
        SkiRotation();

        CameraRotatePC();
    }

    private void SkiRotation()
    {
        if (turnLeftAction.action.IsPressed())
        {
            OnTurnLeft();
        }
        if (turnRightAction.action.IsPressed())
        {
            OnTurnRight();
        }
        float left = turnLeftActionXR.action.ReadValue<float>();
        float right = turnRightActionXR.action.ReadValue<float>();
        float turn = right - left;

        if (Mathf.Abs(turn) > 0.05f)
        {
            transform.Rotate(Vector3.up, turn * skiTurnSpeed * Time.deltaTime);
        }
    }

    private void CameraRotatePC()
    {
        if (Mouse.current is not null && Mouse.current.rightButton.isPressed)
        {
            float turnInput = Mouse.current.delta.ReadValue().x;
            playerCamera.transform.Rotate(Vector3.up, turnInput * cameraSensitivity * Time.deltaTime, Space.Self);
        }
    }

    private void LateUpdate()
    {
        Vector3 angles = transform.eulerAngles;
        //Basically makes the angles go from -180 to 180 instead of 0 to 360, which is easier to work with
        float x = Mathf.DeltaAngle(0f, angles.x);
        float z = Mathf.DeltaAngle(0f, angles.z);

        // Cap each tilt to the limit
        x = Mathf.Clamp(x, -maxTilt, maxTilt);
        z = Mathf.Clamp(z, -maxTilt, maxTilt);

        transform.rotation = Quaternion.Euler(x, angles.y, z);

        if (Mathf.Abs(x) >= maxTilt || Mathf.Abs(z) >= maxTilt)
            rb.angularVelocity = Vector3.zero;
    }

    private void FixedUpdate()
    {
        Vector3 origin = transform.position + Vector3.up * 0.1f;
        isGrounded = Physics.Raycast(origin, Vector3.down, groundCheckDistance + 0.1f, groundLayers);
        Color rayColor = Color.green;

        if (!isGrounded)
        {
            Vector3 angles = transform.eulerAngles;
            Quaternion level = Quaternion.Euler(0f, angles.y, 0f);
            transform.rotation = Quaternion.Lerp(transform.rotation, level, airLevelSpeed * Time.fixedDeltaTime);
            rayColor = Color.red;
        }

        Debug.DrawRay(origin, Vector3.down * (groundCheckDistance + 0.1f), rayColor);
    }

    public void OnBoost(InputAction.CallbackContext context)
    {
        Boost(context);
    }
    private void Boost(in InputAction.CallbackContext context)
    {
        if (!isGrounded || !context.performed || !rb) return;
        rb.AddForce(transform.forward * boostForce, ForceMode.Impulse);
    }
    private void OnTurnLeft() 
    {
        transform.Rotate(Vector3.up, -skiTurnSpeed * Time.deltaTime);
    }
    private void OnTurnRight()
    {
        transform.Rotate(Vector3.up, skiTurnSpeed * Time.deltaTime);
    }

}
