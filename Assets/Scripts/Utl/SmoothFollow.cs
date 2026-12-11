using UnityEngine;

public class SmoothFollow : MonoBehaviour
{
    public Transform target;          
    public float smoothTimeY = 0.35f; 
    float velY;

    [Header("Rotation")]
    public bool followYaw = true;
    [Tooltip("0 = instant, higher = softer turn. Keep small so the view stays matched to the skis.")]
    public float yawSmoothTime = 0.05f;
    float yawVel;
    private void Awake()
    {
        target = FindAnyObjectByType<PlayerController>().transform;
    }

    void LateUpdate()
    {
        Vector3 p = transform.position;
        p.x = target.position.x;
        p.z = target.position.z;
        p.y = Mathf.SmoothDamp(p.y, target.position.y, ref velY, smoothTimeY);
        transform.position = p;

        if (followYaw)
        {
            float currentYaw = transform.eulerAngles.y;
            float targetYaw = target.eulerAngles.y;
            float newYaw; 
            if(yawSmoothTime > 0f)
            {
                newYaw = Mathf.SmoothDampAngle(currentYaw, targetYaw, ref yawVel, yawSmoothTime);
            }
            else
            {
                newYaw = targetYaw;
            }
            transform.rotation = Quaternion.Euler(0f, newYaw, 0f);
        }
       
    }
}
