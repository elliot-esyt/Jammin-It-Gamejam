using UnityEngine;

public class Effects : MonoBehaviour
{
    // variabkes
    public static Effects instance;

    public ParticleSystem burstPrefab;
    public FloatingText floatingTextPrefab;

    void Awake()
    {
        instance = this;
    }

    public void Burst(Vector3 position, Color color, int count) // burst effect
    {
        ParticleSystem burst = Instantiate(burstPrefab, position, Quaternion.identity); // get the particle emmiter
        ParticleSystem.MainModule main = burst.main; 
        main.startColor = color; // set it to the colour thats needed
        burst.Emit(count); // emit it
        Destroy(burst.gameObject, 2f); // destroy it
    }

    public void ShowText(Vector3 position, string message, Color color) // effects for on the boxes
    {
        FloatingText text = Instantiate(floatingTextPrefab, position, Camera.main.transform.rotation); // instantiats the text 
        text.Setup(message, color); // updates the text to the new text   
    }
}
