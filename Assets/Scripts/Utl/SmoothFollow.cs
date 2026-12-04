using UnityEngine;

public class SmoothFollow : MonoBehaviour
{
    public Transform target;          
    public float smoothTimeY = 0.35f; 
    float velY;

    void LateUpdate()
    {
        Vector3 p = transform.position;
        p.x = target.position.x;
        p.z = target.position.z;
        p.y = Mathf.SmoothDamp(p.y, target.position.y, ref velY, smoothTimeY);
        transform.position = p;
    }
}
