using UnityEngine;
using TMPro;

public class Countdown : MonoBehaviour
{
    // variables
    public TMP_Text countdownText;
    public float countdownTime = 3f;
    public bool counting;

    float timer;
    int lastNumber;

    void Start()
    {
        StartCountdown(); // starts counting as soon as the scene loads
    }

    void Update()
    {
        if (counting) // if we are counting
        {
            timer -= Time.unscaledDeltaTime; // reduce timer

            if (timer > 0f) // if timer has time left
            {
                int number = Mathf.CeilToInt(timer); // rounds the time up to a whole number 

                if (number != lastNumber) // if its not the same as the last number then
                {
                    lastNumber = number; // update it
                    countdownText.text = number.ToString(); // change text to corret number
                    SoundManager.instance.PlayCountdownTick(); // sfx
                }
            }
            else // if its 0 
            {
                counting = false; // it isnt counting
                countdownText.gameObject.SetActive(false); // remove countdown txt
                Time.timeScale = 1f; // unfreezes the game
                SoundManager.instance.PlayCountdownGo(); // sfx
            }
        }
    }

    public void StartCountdown() // runs when called
    {
        timer = countdownTime; // sets it to countdown time
        lastNumber = 0;
        counting = true; // is is counting
        Time.timeScale = 0f; // freezes the game while it counts down
        countdownText.gameObject.SetActive(true); // get the text up in there
    }
}
