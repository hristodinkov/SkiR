using UnityEngine;

public class ArmSteering : MonoBehaviour
{
    [SerializeField] Transform leftHand;
    [SerializeField] Transform rightHand;

    [SerializeField] float deadZone = 0.05f;        
    [SerializeField] float fullTurnOffset = 0.30f;  
    [SerializeField] float maxTurnRate = 60f;       
    [SerializeField] float smoothing = 8f;

    Rigidbody rb;
    float steer; // -1 (left) to 1 (right)
    public float Steer => steer;

    [SerializeField] float minSpeed = 2f;   
    [SerializeField] float fullSpeed = 10f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float offset = Vector3.Dot(leftHand.position - rightHand.position, transform.forward);

        float target = 0f;
        if (Mathf.Abs(offset) > deadZone)
        {
            target = Mathf.Clamp((offset - Mathf.Sign(offset) * deadZone) / (fullTurnOffset - deadZone), -1f, 1f);
        }

        steer = Mathf.Lerp(steer, target, smoothing * Time.fixedDeltaTime);

        float speedFactor = Mathf.InverseLerp(minSpeed, fullSpeed, rb.linearVelocity.magnitude);
        rb.MoveRotation(Quaternion.AngleAxis(steer * maxTurnRate * speedFactor * Time.fixedDeltaTime, Vector3.up) * rb.rotation);
    }
}
