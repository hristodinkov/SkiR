using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class SkiController : MonoBehaviour
{
    public InputActionReference boostAction;
    public InputActionReference turnLeftAction;
    public InputActionReference turnRightAction;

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
        if (turnLeftAction.action.IsPressed()) OnTurnLeft();
        if (turnRightAction.action.IsPressed()) OnTurnRight();
    }

    public void OnBoost()
    {
        if (rb != null)
            rb.AddForce(transform.forward * 10f, ForceMode.Impulse);
    }

    private void OnTurnLeft() => transform.Rotate(Vector3.up, -45f * Time.deltaTime);
    private void OnTurnRight() => transform.Rotate(Vector3.up, 45f * Time.deltaTime);
}
