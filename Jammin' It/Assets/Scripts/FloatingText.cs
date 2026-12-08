using UnityEngine;
using TMPro;

public class FloatingText : MonoBehaviour
{
    // variables
    public TMP_Text text;
    public float riseSpeed = 2f;
    public float lifeTime = 0.8f;

    float timer;

    public void Setup(string message, Color color) // makes the text have something in it
    {
        text.text = message;
        text.color = color;
    }

    void Update()
    {
        timer += Time.deltaTime;
        transform.position += transform.up * riseSpeed * Time.deltaTime; // makes it go up

        Color color = text.color; // gets the colour so only the transpranet part changes 
        color.a = 1f - timer / lifeTime; // gets more transparent as it gets older
        text.color = color;

        if (timer >= lifeTime) 
        {
            Destroy(gameObject); // delete it after a bit
        }
    }
}
