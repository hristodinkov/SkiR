using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class SkiController : MonoBehaviour
{

    [Header("Input Actions")]
    [Space(5)]
    [Tooltip("Add an input action called Player/Boost")]
    public InputActionReference boostAction;
    [Tooltip("Add an input action called Player/TurnLeft")]
    public InputActionReference turnLeftAction;
    [Tooltip("Add an input action called Player/TurnRight")]
    public InputActionReference turnRightAction;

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

    private Rigidbody rb;
    private Camera playerCamera;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerCamera = GetComponentInChildren<Camera>();
    }

    private void OnEnable()
    {
        turnLeftAction.action.Enable();
        turnRightAction.action.Enable();
  
    }

    private void OnDisable()
    {
        turnLeftAction.action.Disable();
        turnRightAction.action.Disable();
    }

    private void Update()
    {
        if (turnLeftAction.action.IsPressed()) 
        { 
            OnTurnLeft(); 
        }
        if (turnRightAction.action.IsPressed()) 
        { 
            OnTurnRight(); 
        }
        if (Mouse.current is not null && Mouse.current.rightButton.isPressed)
        {
            float turnInput = Mouse.current.delta.ReadValue().x;
            playerCamera.transform.Rotate(Vector3.up, turnInput * cameraSensitivity * Time.deltaTime, Space.Self);
        }
    }

    public void OnBoost()
    {
        if (rb != null)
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
