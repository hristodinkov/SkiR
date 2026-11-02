using System;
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

    [Tooltip("Maximum tilt away from upright on the X-axis, in degrees")]
    [SerializeField]
    private float maxTiltOnXAxis = 30f;
    [Tooltip("Maximum tilt away from upright on the Z-axis, in degrees")]
    [SerializeField]
    private float maxTiltOnZAxis = 30f;

    [Tooltip("How far below the player to look for ground")]
    [SerializeField]
    private float groundCheckDistance = 1f;

    [Tooltip("Which layers count as ground")]
    [SerializeField]
    private LayerMask groundLayers;

    [Tooltip("The maximum speed of the ski in meters per second")]
    [SerializeField]
    private float maxSpeed = 20f;
    [Tooltip("Seconds between boosts")]
    [SerializeField]
    private float boostCooldown = 1f;

    private float lastBoostTime = float.MinValue;

    [Tooltip("How fast the player go back to base rotation of (0,y,0)")]
    [SerializeField]
    private float airLevelingSpeed = 3f;
    private Rigidbody rb;
    private Camera playerCamera;
    private Vector3 originRaycastVector;



    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerCamera = GetComponentInChildren<Camera>();
        originRaycastVector =  Vector3.up * 0.1f;
    }

    private void OnEnable()
    {
        Enable(boostAction);
        Enable(turnLeftAction);
        Enable(turnRightAction);
        Enable(turnLeftActionXR);
        Enable(turnRightActionXR);
        boostAction.action.performed += OnBoost;
    }

    private void OnDisable()
    {
        Disable(boostAction);
        Disable(turnLeftAction);
        Disable(turnRightAction);
        Disable(turnLeftActionXR);
        Disable(turnRightActionXR);
        boostAction.action.performed -= OnBoost;
    }

    private void Update()
    {
        SkiRotation();
        CameraRotatePC();
     
    }
    private void LateUpdate()
    {
        FlipPrevention();
    }
    private void FixedUpdate()
    {
        AirStabilization();
        MaxSpeed();
    }

    private void MaxSpeed()
    {
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }

    private void AirStabilization()
    {
        Color rayColor = Color.green;
        if (!IsGrounded())
        {
            Vector3 angles = transform.eulerAngles;
            Quaternion level = Quaternion.Euler(0f, angles.y, 0f);
            transform.rotation = Quaternion.Lerp(transform.rotation, level, airLevelingSpeed * Time.fixedDeltaTime);
            rayColor = Color.red;
        }
        Debug.DrawRay(originRaycastVector + transform.position, Vector3.down * (groundCheckDistance + 0.1f), rayColor);
    }

    private void SkiRotation()
    {
        PCSkiRotation();
        VRSkiRotation();
    }

    private void VRSkiRotation()
    {
        float left = turnLeftActionXR.action.ReadValue<float>();
        float right = turnRightActionXR.action.ReadValue<float>();
        float turn = right - left;

        if (Mathf.Abs(turn) > 0.05f)
        {
            transform.Rotate(Vector3.up, turn * skiTurnSpeed * Time.deltaTime);
        }
    }

    private void PCSkiRotation()
    {
        if (turnLeftAction.action.IsPressed())
        {
            OnTurnLeft();
        }
        if (turnRightAction.action.IsPressed())
        {
            OnTurnRight();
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
    

    private void FlipPrevention()
    {
        Vector3 angles = transform.eulerAngles;
        //Basically makes the angles go from -180 to 180 instead of 0 to 360, which is easier to work with
        float x = Mathf.DeltaAngle(0f, angles.x);
        float z = Mathf.DeltaAngle(0f, angles.z);

        // Cap each tilt to the limit
        x = Mathf.Clamp(x, -maxTiltOnXAxis, maxTiltOnXAxis);
        z = Mathf.Clamp(z, -maxTiltOnZAxis, maxTiltOnZAxis);

        transform.rotation = Quaternion.Euler(x, angles.y, z);

        if (Mathf.Abs(x) >= maxTiltOnXAxis || Mathf.Abs(z) >= maxTiltOnZAxis)
            rb.angularVelocity = Vector3.zero;
    }

    

    public void OnBoost(InputAction.CallbackContext context)
    {
        Boost(context);
    }
    private void Boost(in InputAction.CallbackContext context)
    {
        if (!IsGrounded() || !context.performed || !rb) return;
        if (Time.time < lastBoostTime + boostCooldown) return;

        lastBoostTime = Time.time;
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
    private bool IsGrounded()
    {
        return Physics.Raycast(originRaycastVector+transform.position, Vector3.down, groundCheckDistance + 0.1f, groundLayers);
    }
    private void Enable(InputActionReference inputAction)
    {
        inputAction.action.Enable();
    }
    private void Disable(InputActionReference inputAction)
    {
        inputAction.action.Disable();
    }
}
