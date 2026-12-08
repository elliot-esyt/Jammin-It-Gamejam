using UnityEngine;

public class CameraShake : MonoBehaviour
{
    // variables
    public static CameraShake instance;

    public float duration = 0.25f;

    Vector3 startPosition;
    float strength;
    float timer;

    void Awake() 
    {
        instance = this;
        startPosition = transform.position;
    }

    void Update()
    {
        if (timer > 0f) // if timer has anything
        {
            timer -= Time.deltaTime; // reduce timer 

            float fade = Mathf.Clamp01(timer / duration);  // how strong the shake still is
            fade = fade * fade; // easing

            transform.position = startPosition + transform.forward * strength * fade; // movement
        }
        else
        {
            transform.position = startPosition; // default pos
        }
    }

    public void Shake(float amount) // handle shaking
    {
        strength = amount;
        timer = duration;
    }
}
