using UnityEngine;
using UnityEngine.InputSystem;

public class CarvingSound : MonoBehaviour
{
    public AK.Wwise.Event CarvingSoundEvent;
    public InputActionReference button;
    public InputActionReference button2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (button.action.WasPressedThisFrame() || button2.action.WasPressedThisFrame())
            CarvingSoundEvent.Post(gameObject);
        if (button.action.WasReleasedThisFrame() || button2.action.WasReleasedThisFrame())
            CarvingSoundEvent.Stop(gameObject);
    }
}
