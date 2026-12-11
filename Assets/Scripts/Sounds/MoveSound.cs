using UnityEngine;

public class MoveSound : MonoBehaviour
{
    public AK.Wwise.Event MoveSoundEvent;
    public AK.Wwise.RTPC speedParameter;
    public float minSpeed = 0.5f;
    
    Vector3 lastPosition;
    float lastMoveTime;
    float smoothSpeed;
    bool isPlaying;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lastPosition = transform.position;
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.deltaTime == 0) return;
        
        float speed = Vector3.Distance(transform.position, lastPosition) / Time.deltaTime;
        lastPosition = transform.position;
        
        smoothSpeed = Mathf.Lerp(smoothSpeed, speed, 10  * Time.deltaTime);
        speedParameter.SetValue(gameObject,  smoothSpeed);
        
        if (speed>minSpeed) lastMoveTime = Time.time;
        
        bool isMoving = speed > minSpeed || (isPlaying && Time.time - lastMoveTime > minSpeed);
        
        if (isMoving && !isPlaying) MoveSoundEvent.Post(gameObject);
        if (!isMoving && isPlaying) MoveSoundEvent.Stop(gameObject);
        
        isPlaying = isMoving;
    }
}
