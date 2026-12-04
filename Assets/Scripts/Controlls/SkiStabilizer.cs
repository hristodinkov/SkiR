using UnityEngine;

/// <summary>
/// Keeps the ski upright: levels it in the air, caps tilt, and stops it clipping through the ground.
/// </summary>
[RequireComponent(typeof(PlayerController))]
public class SkiStabilizer : MonoBehaviour
{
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
    [Tooltip("Prevents player from clipping. WARNING: If you collide with trees, rocks and bushes you may be teleported to the top of the object")]
    [SerializeField]
    private bool preventCliping;

    private PlayerController controller;
    private Rigidbody rb;

    private void Awake()
    {
        controller = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        AirStabilization();
        KeepAboveGround();
    }

    private void LateUpdate()
    {
        FlipPrevention();
    }

    private void AirStabilization()
    {
        Color rayColor = Color.green;
        if (!controller.IsGrounded())
        {
            Vector3 angles = transform.eulerAngles;
            Quaternion level = Quaternion.Euler(0f, angles.y, 0f);
            rb.MoveRotation(Quaternion.Lerp(rb.rotation, level, airLevelingSpeed * Time.fixedDeltaTime));
            rayColor = Color.red;
        }
        Debug.DrawRay(controller.RaycastOrigin, Vector3.down * (controller.GroundCheckDistance + 0.1f), rayColor);
    }

    private void FlipPrevention()
    {
        Vector3 angles = transform.eulerAngles;
        // Makes the angles go from -180 to 180 instead of 0 to 360, which is easier to work with
        float x = Mathf.DeltaAngle(0f, angles.x);
        float z = Mathf.DeltaAngle(0f, angles.z);

        // Cap each tilt to the limit
        x = Mathf.Clamp(x, -maxTiltOnXAxis, maxTiltOnXAxis);
        z = Mathf.Clamp(z, -maxTiltOnZAxis, maxTiltOnZAxis);

        rb.MoveRotation(Quaternion.Euler(x, angles.y, z));

        if (Mathf.Abs(x) >= maxTiltOnXAxis || Mathf.Abs(z) >= maxTiltOnZAxis)
            rb.angularVelocity = Vector3.zero;
    }

    private void KeepAboveGround()
    {
        if (!preventCliping) return;
        Vector3 start = rb.position + Vector3.up * 50f;

        if (Physics.Raycast(start, Vector3.down, out RaycastHit hit, 200f, controller.GroundLayers))
        {
            if (rb.position.y < hit.point.y)
            {
                Vector3 pos = rb.position;
                pos.y = hit.point.y + 0.2f;
                rb.position = pos;
                rb.AddForce(Vector3.up * 10f, ForceMode.Impulse);
                print("Clip Prevented");
            }
        }
    }
}