using UnityEngine;
using UnityEngine.InputSystem;

public class CarvingSound : MonoBehaviour
{
    public AK.Wwise.Event CarvingSoundEvent;
    public InputActionReference buttonXR;
    public InputActionReference button2XR;
    public InputActionReference button;
    public InputActionReference button2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (button.action.WasPressedThisFrame() || button2.action.WasPressedThisFrame() || buttonXR.action.WasPressedThisFrame() || button2XR.action.WasPressedThisFrame())
            CarvingSoundEvent.Post(gameObject);
        if (button.action.WasReleasedThisFrame() || button2.action.WasReleasedThisFrame() || buttonXR.action.WasReleasedThisFrame() || button2XR.action.WasReleasedThisFrame())
            CarvingSoundEvent.Stop(gameObject);
    }
}
