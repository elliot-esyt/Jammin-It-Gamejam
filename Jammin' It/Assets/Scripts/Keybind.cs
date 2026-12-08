using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class Keybind : MonoBehaviour
{
    // variables
    public HitZone hitZone;
    public Image background;
    public TMP_Text letter;
    public Color normalBackground = new Color(0f, 0f, 0f, 0.5f);
    public Color pressedBackground = new Color(1f, 1f, 1f, 0.8f);
    public Color normalLetter = Color.white;
    public Color pressedLetter = Color.black;
    public float pressedScale = 1.15f;

    void Update()
    {
        if (Keyboard.current[hitZone.key].isPressed) // if the button is pressed
        {
            background.color = pressedBackground; // change bg colour 
            letter.color = pressedLetter; // change txt colour
            transform.localScale = Vector3.one * pressedScale; // feedback
        }
        else
        {
            background.color = normalBackground; // set it back to normal
            letter.color = normalLetter; // normal colour
            transform.localScale = Vector3.one; // normal scale
        }
    }
}
