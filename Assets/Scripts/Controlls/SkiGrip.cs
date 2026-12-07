using UnityEngine;

/// <summary>
/// Stops the ski from sliding sideways, like real ski edges.
/// Grip: the edges push against sideways movement, up to a limit.
/// Skid: the more the skis point away from the travel direction, the more speed you lose.
/// </summary>
[RequireComponent(typeof(PlayerController))]
public class SkiGrip : MonoBehaviour
{
    [Header("Edge Grip")]
    [Tooltip("How quickly sideways speed is killed. Higher = less slide.")]
    [SerializeField] private float gripStiffness = 8f;

    [Tooltip("Strongest sideways push the edges can make (m/s²). About 10 = 1g.")]
    [SerializeField] private float maxGripAcceleration = 20f;

    [Header("Skidding")]
    [Tooltip("Braking (m/s²) when fully sideways, like a hockey stop")]
    [SerializeField] private float skidBrake = 6f;

    private PlayerController controller;
    private Rigidbody rb;

    private void Awake()
    {
        controller = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (!TryGetGroundNormal(out Vector3 groundNormal)) return;

        // Cross products give the ski's sideways and forward directions along the slope
        Vector3 skiRight = Vector3.Cross(groundNormal, transform.forward).normalized;
        Vector3 skiForward = Vector3.Cross(skiRight, groundNormal);

        ApplyGrip(skiRight);
        ApplySkidBrake(skiForward);
    }

    // Edges push against sideways speed, but only up to a limit
    private void ApplyGrip(Vector3 skiRight)
    {
        float sideSpeed = Vector3.Dot(rb.linearVelocity, skiRight);
        float push = Mathf.Clamp(-sideSpeed * gripStiffness, -maxGripAcceleration, maxGripAcceleration);
        rb.AddForce(skiRight * push, ForceMode.Acceleration);
    }

    // Dot = 1 when skis point where you travel, 0 when fully sideways
    private void ApplySkidBrake(Vector3 skiForward)
    {
        Vector3 travelDirection = rb.linearVelocity.normalized;
        float alignment = Mathf.Abs(Vector3.Dot(travelDirection, skiForward));
        float skidAmount = 1f - alignment;

        rb.AddForce(-travelDirection * skidBrake * skidAmount, ForceMode.Acceleration);
    }

    // Looks at the ground below so this also works on slopes
    private bool TryGetGroundNormal(out Vector3 normal)
    {
        bool hitGround = Physics.Raycast(controller.RaycastOrigin, Vector3.down, out RaycastHit hit,
            controller.GroundCheckDistance + 0.1f, controller.GroundLayers);

        normal = hit.normal;
        return hitGround;
    }
}