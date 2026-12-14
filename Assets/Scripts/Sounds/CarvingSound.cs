using UnityEngine;

public class CarvingSound : MonoBehaviour
{
    public ArmSteering steering;
    public AK.Wwise.Event carvingSoundEvent;

    public float startThreshold = 0.3f;  
    public float stopThreshold = 0.15f;  
    public float minSpeed = 2f;          

    Rigidbody rb;
    bool isPlaying;

    void Awake() => rb = steering.GetComponent<Rigidbody>();

    void Update()
    {
        float amount = Mathf.Abs(steering.Steer);
        bool fastEnough = rb.linearVelocity.magnitude > minSpeed;

        if (!isPlaying && amount > startThreshold && fastEnough)
        {
            carvingSoundEvent.Post(gameObject);
            isPlaying = true;
        }
        else if (isPlaying && (amount < stopThreshold || !fastEnough))
        {
            carvingSoundEvent.Stop(gameObject, 200);
            isPlaying = false;
        }
    }
}