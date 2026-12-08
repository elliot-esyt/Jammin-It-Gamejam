using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class HitZone : MonoBehaviour
{
    // variables
    public int lane;
    public Key key;
    public Transform collectionBox;
    public TMP_Text keyText;
    public Color normalColor = Color.yellow;
    public Color pressedColor = Color.white;

    Renderer myRenderer;
    Color flashColor;
    float flashTimer;

    void Start()
    {
        myRenderer = GetComponent<Renderer>();
    }

    void Update()
    {
        key = GameData.laneKeys[lane]; // get the keys

        if (keyText != null) 
        {
            keyText.text = key.ToString(); // make the keytext say smt
        }

        flashTimer -= Time.deltaTime; // vfx

        if (flashTimer > 0f) // if flash is meant to happen
        {
            myRenderer.material.color = flashColor; // make the material change colour based on score
        }
        else if (Keyboard.current[key].isPressed)  
        {
            myRenderer.material.color = pressedColor; // makes ti white
        }
        else
        {
            myRenderer.material.color = normalColor; // deafult version 
        }

        if (Keyboard.current[key].wasPressedThisFrame && Time.timeScale > 0f) // only when the game isnt paused or counting down
        {
            TryHit(); // make an attempt to hit
        }
    }

    void TryHit() // tries to hit
    {
        // finds the closest jam in this lane
        Jam[] jams = FindObjectsByType<Jam>(FindObjectsSortMode.None); // looks for jam
        Jam closestJam = null; // resets closes jam
        float closestTime = 100f; // starts really high so the first jam checked is always closer

        foreach (Jam jam in jams) // look at the jams in the array
        {
            if (jam.lane == lane && jam.missed == false && jam.flying == false) // if the lane the jame is and they didnt miss and its not in the air 
            {
                // measures how far the jam is from the button along the belt, in either direction
                float distance = Mathf.Abs(jam.transform.position.z - transform.position.z); 
                float time = distance / jam.speed; 

                if (time < closestTime) // keeps whichever jam is nearest to the button
                {
                    closestTime = time;
                    closestJam = jam;
                }
            }
        }

        if (closestJam == null || closestTime > ScoreManager.instance.missWindow) // if theres no jan in the lane, or the nearest one is too far
        {
            ScoreManager.instance.WrongPress(); // its a wrong press
            Flash(Color.red); // its red
            return; // stops 
        }

        int coins = ScoreManager.instance.Judge(closestTime); 
        Color color = ScoreManager.instance.lastColor; 
        Flash(color); // flahes the colour 
        Effects.instance.Burst(closestJam.transform.position + Vector3.up * 0.3f, color, 30); // plays vfx
        closestJam.Collect(collectionBox, coins); // sends the jam flying to the box, the coins get added when it lands
    }

    void Flash(Color color) // flahes colour
    {
        flashColor = Color.Lerp(color, Color.white, 0.5f);
        flashTimer = 0.15f;
    }
}
