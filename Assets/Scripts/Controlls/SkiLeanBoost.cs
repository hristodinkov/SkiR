using UnityEngine;

/// <summary>
/// VR lean boost: leaning the head forward while going downhill adds a small forward acceleration.
/// </summary>
[RequireComponent(typeof(PlayerController))]
public class SkiLeanBoost : MonoBehaviour
{
    [Header("References")]
    [Space(5)]
    [Tooltip("Main camera object from the XR Origin")]
    [SerializeField] private Transform head;

    [Header("Lean Boost")]
    [Space(5)]
    [Tooltip("How far (meters) the head must move forward before the lean counts")]
    [SerializeField] private float leanThreshold = 0.08f;

    [Tooltip("Lean distance (meters) that gives the full boost")]
    [SerializeField] private float maxLean = 0.25f;

    [Tooltip("Forward acceleration at full lean (m/s²). Keep it small.")]
    [SerializeField] private float leanBoostAcceleration = 2f;

    [Tooltip("Minimum downhill speed (m/s) before leaning gives a boost")]
    [SerializeField] private float minDownhillSpeed = 1f;

    [Tooltip("How fast the neutral position follows a forward lean (per second)")]
    [SerializeField] private float baselineFollowForward = 0.1f;

    [Tooltip("How fast the neutral position follows the head moving back (per second)")]
    [SerializeField] private float baselineFollowBack = 2f;

    [Tooltip("The most (meters) the neutral position may creep forward past your real neutral. Keep it below Lean Threshold")]
    [SerializeField] private float baselineFollowForwardMaximum = 0.05f;

    private PlayerController controller;
    private Rigidbody rb;
    private float leanBaseline;
    private bool hasLeanBaseline;
    private float leanAnchor;

    private void Awake()
    {
        controller = GetComponent<PlayerController>();
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        UpdateLeanBaseline();
        ApplyLeanBoost();
    }

    private float GetHeadForwardOffset()
    {
        return head.localPosition.z;
    }

    private void UpdateLeanBaseline()
    {
        if (head == null) return;

        float offset = GetHeadForwardOffset();

        if (!hasLeanBaseline)
        {
            leanBaseline = offset;
            leanAnchor = offset;
            hasLeanBaseline = true;
            return;
        }

        if (offset < leanAnchor)
        {
            leanAnchor = offset;
        }

        float rate;
        if (offset < leanBaseline)
        {
            rate = baselineFollowBack;
        }
        else
        {
            rate = baselineFollowForward;
        }

        leanBaseline = Mathf.Lerp(leanBaseline, offset, rate * Time.fixedDeltaTime);

        leanBaseline = Mathf.Min(leanBaseline, leanAnchor + baselineFollowForwardMaximum);
    }

    private void ApplyLeanBoost()
    {
        if (head == null || !hasLeanBaseline) return;
        if (!controller.IsGrounded()) return;
        if (rb.linearVelocity.y > -minDownhillSpeed) return;
        if (rb.linearVelocity.magnitude > controller.MaxSpeed) return;

        float lean = GetHeadForwardOffset() - leanBaseline;
        float amount = Mathf.InverseLerp(leanThreshold, maxLean, lean); // 0 to 1
        if (amount <= 0f) return;

        print($"Lean boost applied: {amount}");
        Vector3 flatForward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        rb.AddForce(flatForward * amount * leanBoostAcceleration, ForceMode.Acceleration);
    }
}
