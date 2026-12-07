using UnityEngine;
using UnityEngine.InputSystem;

public class MenuToggle : MonoBehaviour
{
    [SerializeField] private InputActionReference menuAction;
    [SerializeField] private GameObject worldCanvas;
    [SerializeField] private Transform head;
    [SerializeField] private float distance = 1.5f;
    [SerializeField] private bool pauseGame = true;

    private void onEnable()
    {
        menuAction.action.Enable();
        menuAction.action.performed += OnMenuPressed;
    }

    private void OnDisable()
    {
        menuAction.action.performed -= OnMenuPressed;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetMenu(false);
    }

    private void OnMenuPressed(InputAction.CallbackContext context)
    {
        SetMenu(!worldCanvas.activeSelf);
    }

    private void SetMenu(bool open)
    {
        if (open)
        {
            Vector3 forward = head.forward;
            forward.y = 0;
            forward.Normalize();
            
            worldCanvas.transform.position = head.position + forward * distance;
            worldCanvas.transform.rotation = Quaternion.LookRotation(forward);
        }
        worldCanvas.SetActive(open);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
