using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    #region Inspector Fields

    [Header("Input Actions - PC")]
    [Space(5)]
    [Tooltip("Add an input action called Player/Boost")]
    public InputActionReference boostAction;
    [Tooltip("Add an input action called Player/TurnLeft")]
    public InputActionReference turnLeftAction;
    [Tooltip("Add an input action called Player/TurnRight")]
    public InputActionReference turnRightAction;

    [Header("Input Actions - VR")]
    [Space(5)]
    [Tooltip("Add an input action called Player/TurnLeftXR")]
    public InputActionReference turnLeftActionXR;
    [Tooltip("Add an input action called Player/TurnRightXR")]
    public InputActionReference turnRightActionXR;
    [Tooltip("Add an input action called Player/LeftGrabXR")]
    public InputActionReference leftGrabXR;
    [Tooltip("Add an input action called Player/RightGrabXR")]
    public InputActionReference rightGrabXR;

    [Header("Movement")]
    [Space(5)]
    [Tooltip("The speed at which the ski turns")]
    [SerializeField]
    private float skiTurnSpeed = 45f;

    [Tooltip("The maximum speed of the ski in meters per second")]
    [SerializeField]
    private float maxSpeed = 20f;

    [Header("Boost")]
    [Space(5)]
    [Tooltip("The force applied when boosting")]
    [SerializeField]
    private float boostForce = 100f;

    [Tooltip("Seconds between boosts")]
    [SerializeField]
    private float boostCooldown = 1f;

    [Header("VR Boost")]
    [Space(5)]
    [Tooltip("Left controller object from the XR Origin")]
    [SerializeField]
    private Transform leftHand;

    [Tooltip("Right controller object from the XR Origin")]
    [SerializeField]
    private Transform rightHand;

    [Tooltip("Main camera object from the XR Origin")]
    [SerializeField]
    private Transform head;

    [Tooltip("Minimum downward hand speed (m/s) for both hands to count as a boost swing")]
    [SerializeField]
    private float swingSpeedThreshold = 1f;
    [Tooltip("Which type of input to use for VR boost")]
    [SerializeField]
    private VRBoostControlTypes vrBoostControlType = VRBoostControlTypes.Both;

    [Header("Breaking")]
    [Space(5)]
    [Tooltip("How strongly turning slows the ski")]
    [SerializeField]
    private float turnBrakeStrength = 0.5f;

    [Header("Stabilization")]
    [Space(5)]
    [Tooltip("Maximum tilt away from upright on the X-axis, in degrees")]
    [SerializeField]
    private float maxTiltOnXAxis = 30f;

    [Tooltip("Maximum tilt away from upright on the Z-axis, in degrees")]
    [SerializeField]
    private float maxTiltOnZAxis = 30f;

    [Tooltip("How fast the player go back to base rotation of (0,y,0)")]
    [SerializeField]
    private float airLevelingSpeed = 3f;

    [Header("Ground Check")]
    [Space(5)]
    [Tooltip("How far below the player to look for ground")]
    [SerializeField]
    private float groundCheckDistance = 1f;

    [Tooltip("Which layers count as ground")]
    [SerializeField]
    private LayerMask groundLayers;

    [Header("Debug / Testing")]
    [Space(5)]
    [Tooltip("The sensitivity of the camera while testing")]
    [SerializeField]
    private float cameraSensitivity = 10f;

    #endregion

    #region Private Fields

    private Rigidbody rb;
    private Camera playerCamera;
    private Vector3 originRaycastVector;
    private float turnInput;
    private float lastBoostTime = float.MinValue;
    private float prevLeftRelY;
    private float prevRightRelY;
    private bool wasGripping;

    #endregion

    #region Unity Methods

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerCamera = GetComponentInChildren<Camera>();
        originRaycastVector = Vector3.up * 0.1f;
    }

    private void OnEnable()
    {
        Enable(boostAction);
        Enable(turnLeftAction);
        Enable(turnRightAction);
        Enable(turnLeftActionXR);
        Enable(turnRightActionXR);
        Enable(leftGrabXR);
        Enable(rightGrabXR);
        boostAction.action.performed += OnBoost;
    }

    private void OnDisable()
    {
        Disable(boostAction);
        Disable(turnLeftAction);
        Disable(turnRightAction);
        Disable(turnLeftActionXR);
        Disable(turnRightActionXR);
        Disable(leftGrabXR);
        Disable(rightGrabXR);
        boostAction.action.performed -= OnBoost;
    }

    private void Update()
    {
        SkiRotation();
        SkiBoostVR();
        CameraRotatePC();
    }

    private void FixedUpdate()
    {
        AirStabilization();
        ApplyTurn();
        //MaxSpeed();
        KeepAboveGround();
    }

    private void LateUpdate()
    {
        FlipPrevention();
    }

    #endregion

    #region Input Handling

    private void SkiRotation()
    {
        float pc = 0f;
        if (turnLeftAction.action.IsPressed()) pc -= 1f;
        if (turnRightAction.action.IsPressed()) pc += 1f;

        float vr = turnRightActionXR.action.ReadValue<float>() - turnLeftActionXR.action.ReadValue<float>();
        if (Mathf.Abs(vr) < 0.05f)
        {
            vr = 0f;
        }

        turnInput = Mathf.Clamp(pc + vr, -1f, 1f);
    }
    public void OnBoost(InputAction.CallbackContext context)
    {
        if(vrBoostControlType == VRBoostControlTypes.PressButton||vrBoostControlType==VRBoostControlTypes.Both)
        {
            Boost();
        }
   
    }

    private void Enable(InputActionReference inputAction)
    {
        inputAction.action.Enable();
    }

    private void Disable(InputActionReference inputAction)
    {
        inputAction.action.Disable();
    }

    #endregion

    #region Movement

    private void ApplyTurn()
    {
        if (turnInput == 0f) return;
        Quaternion turn = Quaternion.Euler(0f, turnInput * skiTurnSpeed * Time.fixedDeltaTime, 0f);
        rb.MoveRotation(rb.rotation * turn);
        Vector3 newDirectionSkiVector = turn * rb.linearVelocity;
        rb.AddForce(newDirectionSkiVector - rb.linearVelocity, ForceMode.VelocityChange);
        if (!IsGrounded()) return;

        Vector3 flatVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (flatVelocity.sqrMagnitude < 0.01f) return;

        rb.AddForce(-flatVelocity * turnBrakeStrength * Mathf.Abs(turnInput), ForceMode.Acceleration);

    }

    private void Boost()
    {
        if (!IsGrounded() || !rb) return;
        if (Time.time < lastBoostTime + boostCooldown) return;
        if (rb.linearVelocity.magnitude > maxSpeed) return;

        lastBoostTime = Time.time;
        rb.AddForce(transform.forward * boostForce, ForceMode.Impulse);
    }
    private void SkiBoostVR()
    {
        if(vrBoostControlType == VRBoostControlTypes.PressButton)
        {
            return;
        }
        float leftGrab = leftGrabXR.action.ReadValue<float>();
        float rightGrab = rightGrabXR.action.ReadValue<float>();
        bool gripping = leftGrab > 0.5f && rightGrab > 0.5f;
       
        float leftRelY = leftHand.localPosition.y - head.localPosition.y;
        float rightRelY = rightHand.localPosition.y - head.localPosition.y;

        if (gripping && wasGripping && Time.deltaTime > 0f)
        {
            float leftDownSpeed = (prevLeftRelY - leftRelY) / Time.deltaTime;
            float rightDownSpeed = (prevRightRelY - rightRelY) / Time.deltaTime;

            if (leftDownSpeed > swingSpeedThreshold && rightDownSpeed > swingSpeedThreshold)
            {
                Boost();
            }
        }

        prevLeftRelY = leftRelY;
        prevRightRelY = rightRelY;
        wasGripping = gripping;
    }
    private void MaxSpeed()
    {
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }

    #endregion

    #region Stabilization

    private void AirStabilization()
    {
        Color rayColor = Color.green;
        if (!IsGrounded())
        {
            Vector3 angles = transform.eulerAngles;
            Quaternion level = Quaternion.Euler(0f, angles.y, 0f);
            rb.MoveRotation(Quaternion.Lerp(rb.rotation, level, airLevelingSpeed * Time.fixedDeltaTime));
            //transform.rotation = Quaternion.Lerp(transform.rotation, level, airLevelingSpeed * Time.fixedDeltaTime);
            rayColor = Color.red;
        }
        Debug.DrawRay(originRaycastVector + transform.position, Vector3.down * (groundCheckDistance + 0.1f), rayColor);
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

        rb.MoveRotation(Quaternion.Euler(x, angles.y, z));

        if (Mathf.Abs(x) >= maxTiltOnXAxis || Mathf.Abs(z) >= maxTiltOnZAxis)
            rb.angularVelocity = Vector3.zero;
    }

    #endregion

    #region Ground Handling

    private bool IsGrounded()
    {
        return Physics.Raycast(originRaycastVector + transform.position, Vector3.down, groundCheckDistance + 0.1f, groundLayers);
    }

    private void KeepAboveGround()
    {
        Vector3 start = rb.position + Vector3.up * 50f;

        if (Physics.Raycast(start, Vector3.down, out RaycastHit hit, 200f, groundLayers))
        {
            if (rb.position.y < hit.point.y)
            {
                Vector3 pos = rb.position;
                pos.y = hit.point.y + 0.2f;
                rb.position = pos;
                rb.AddForce(Vector3.up * 10f, ForceMode.Impulse);
                //rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
                print("Clip Prevented");
            }
        }
    }

    #endregion

    #region Camera

    private void CameraRotatePC()
    {
        if (Mouse.current is not null && Mouse.current.rightButton.isPressed)
        {
            float mouseInput = Mouse.current.delta.ReadValue().x;
            playerCamera.transform.Rotate(Vector3.up, mouseInput * cameraSensitivity * Time.deltaTime, Space.Self);
        }
    }

    #endregion
}
