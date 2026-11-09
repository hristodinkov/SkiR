using UnityEngine;

public class KeepUpright : MonoBehaviour
{
    private void FixedUpdate()
    {
        Quaternion targetRotation = Quaternion.Euler(0f, transform.rotation.eulerAngles.y, 0f);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.fixedDeltaTime * 5f);
    }
}
