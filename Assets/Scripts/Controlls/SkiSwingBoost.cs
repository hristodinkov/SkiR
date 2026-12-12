using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// VR boost: grip both controllers and swing both hands downward to boost.
/// </summary>
[RequireComponent(typeof(PlayerController))]
public class SkiSwingBoost : MonoBehaviour
{
    [Header("Input Actions - VR")]
    [Space(5)]
    [Tooltip("Add an input action called Player/LeftGrabXR")]
    public InputActionReference leftGrabXR;
    [Tooltip("Add an input action called Player/RightGrabXR")]
    public InputActionReference rightGrabXR;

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

    private PlayerController controller;
    private float prevLeftRelY;
    private float prevRightRelY;
    private bool wasGripping;
    
    public AK.Wwise.Event boostSoundEvent;
    public float soundCooldown = 0.5f;
    private float nextSoundTime;

    private void Awake()
    {
        controller = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        leftGrabXR.action.Enable();
        rightGrabXR.action.Enable();
        wasGripping = false;
    }

    private void OnDisable()
    {
        leftGrabXR.action.Disable();
        rightGrabXR.action.Disable();
    }

    private void Update()
    {
        if (controller.VrBoostControlType == VRBoostControlTypes.PressButton)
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
                controller.Boost();
                
                if (Time.time > nextSoundTime)
                {
                    boostSoundEvent.Post(gameObject);
                    nextSoundTime = Time.time + soundCooldown;
                }
            }
        }

        prevLeftRelY = leftRelY;
        prevRightRelY = rightRelY;
        wasGripping = gripping;
    }
}
