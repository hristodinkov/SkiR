
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;
/// <summary>
/// Core of the ski player: turning, button boost, speed info and the ground check.
/// Other components (SkiSwingBoost, SkiLeanBoost, SkiStabilizer) read shared state from here.
/// </summary>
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

    [Tooltip("Which type of input to use for VR boost")]
    [SerializeField]
    private VRBoostControlTypes vrBoostControlType = VRBoostControlTypes.Both;

    [Header("Breaking")]
    [Space(5)]
    [Tooltip("How strongly turning slows the ski")]
    [SerializeField]
    private float turnBrakeStrength = 0.5f;

    [Header("Ground Check")]
    [Space(5)]
    [Tooltip("How far below the player to look for ground")]
    [SerializeField]
    private float groundCheckDistance = 1f;

    [Tooltip("Which layers count as ground")]
    [SerializeField]
    private LayerMask groundLayers;

    [Header("Debug")]
    [Space(5)]
    public List<GameObject> skiPlaceholders;
   
    #endregion

    #region Private Fields

    private Rigidbody rb;
    private Vector3 originRaycastVector;
    private float turnInput;
    private float lastBoostTime = float.MinValue;
    private float speed;

    #endregion

    #region Shared State (read by the other components)

    public Rigidbody Rb => rb;
    public float MaxSpeed => maxSpeed;
    public float Speed => speed;
    public VRBoostControlTypes VrBoostControlType => vrBoostControlType;
    public float GroundCheckDistance => groundCheckDistance;
    public LayerMask GroundLayers => groundLayers;
    public Vector3 RaycastOrigin => originRaycastVector + transform.position;

    #endregion

    #region Unity Methods

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        originRaycastVector = Vector3.up * 0.1f;
        if(!XRSettings.isDeviceActive)
        {
            foreach(GameObject ski in skiPlaceholders)
            {
                ski.SetActive(true);
            }
        }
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
        speed = rb.linearVelocity.magnitude;
    }

    private void FixedUpdate()
    {
        ApplyTurn();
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
        if (vrBoostControlType == VRBoostControlTypes.PressButton || vrBoostControlType == VRBoostControlTypes.Both)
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

    /// <summary>Applies a boost impulse. Also called by SkiSwingBoost.</summary>
    public void Boost()
    {
        if (!rb || !IsGrounded()) return;
        if (Time.time < lastBoostTime + boostCooldown) return;
        if (rb.linearVelocity.magnitude > maxSpeed) return;

        lastBoostTime = Time.time;
        rb.AddForce(transform.forward * boostForce, ForceMode.Impulse);
    }

    private void MaxSpeedClamp()
    {
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }

    #endregion

    #region Ground Handling

    public bool IsGrounded()
    {
        return Physics.Raycast(RaycastOrigin, Vector3.down, groundCheckDistance + 0.1f, groundLayers);
    }

    #endregion
}

