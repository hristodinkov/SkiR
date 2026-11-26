using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// PC testing only: hold the right mouse button and move the mouse to rotate the camera.
/// </summary>
public class DebugCameraRotate : MonoBehaviour
{
    [Header("Debug / Testing")]
    [Space(5)]
    [Tooltip("The sensitivity of the camera while testing")]
    [SerializeField]
    private float cameraSensitivity = 10f;

    private Camera playerCamera;

    private void Awake()
    {
        playerCamera = GetComponentInChildren<Camera>();
    }

    private void Update()
    {
        if (Mouse.current is not null && Mouse.current.rightButton.isPressed)
        {
            float mouseInput = Mouse.current.delta.ReadValue().x;
            playerCamera.transform.Rotate(Vector3.up, mouseInput * cameraSensitivity * Time.deltaTime, Space.Self);
        }
    }
}