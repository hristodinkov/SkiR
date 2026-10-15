using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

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
    [SerializeField]
    private float boostForce = 10f;

    [SerializeField]
    private float turnSpeed = 45f;
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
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
    }

    public void OnBoost()
    {
        if (rb != null)
            rb.AddForce(transform.forward * boostForce, ForceMode.Impulse);
    }

    private void OnTurnLeft() 
    {
        transform.Rotate(Vector3.up, -turnSpeed * Time.deltaTime);
    }
    private void OnTurnRight()
    {
        transform.Rotate(Vector3.up, turnSpeed * Time.deltaTime);
    }
}
