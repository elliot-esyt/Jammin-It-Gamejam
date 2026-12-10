using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using TMPro;

public class SettingsPanel : MonoBehaviour
{
    // variables
    public Slider masterSlider;
    public Slider sfxSlider;
    public Slider musicSlider;
    public Slider offsetSlider;
    public TMP_Text offsetText;
    public TMP_Text[] keyTexts;

    int waitingLane = -1;

    void OnEnable() // when it opens
    {
        // changes sliders to the setting thats saved
        masterSlider.value = GameData.masterVolume; 
        sfxSlider.value = GameData.sfxVolume;
        musicSlider.value = GameData.musicVolume;
        offsetSlider.value = GameData.audioOffset * 1000f;
        ShowOffset();
        waitingLane = -1;
        ShowKeys(); // shows the keys that are current
    }

    void Update()
    {
        if (waitingLane >= 0 && Keyboard.current.anyKey.wasPressedThisFrame) // makes sure the loop only runs when needed
        {
            foreach (KeyControl keyControl in Keyboard.current.allKeys)
            {
                if (keyControl.wasPressedThisFrame) // if something was pressed this frame
                {
                    ChangeKey(keyControl.keyCode); // then passes it to change the key
                    break;
                }
            }
        }
    }

    public void StartRebind(int lane) // a key button was clicked
    {
        SoundManager.instance.PlayClick(); // sfx
        waitingLane = lane; 
        ShowKeys(); // updates
    }

    void ChangeKey(Key newKey) 
    {
        if (newKey != Key.Escape) // escape cancels it 
        {
            for (int i = 0; i < GameData.laneKeys.Length; i++) // handles only one lane having one input
            {
                if (GameData.laneKeys[i] == newKey)
                {
                    GameData.laneKeys[i] = GameData.laneKeys[waitingLane];
                }
            }

            GameData.laneKeys[waitingLane] = newKey; // changes key
        }

        waitingLane = -1;
        ShowKeys(); // refreshes buttons
    }

    void ShowKeys() // updates the text 
    {
        for (int i = 0; i < keyTexts.Length; i++)
        {
            keyTexts[i].text = GameData.laneKeys[i].ToString();

            if (i == waitingLane)
            {
                keyTexts[i].text = "..."; // lane that is waiting for new input changes to "..."
            }
        }
    }

    // all of these handle setting the volume to what u set the slider to
    public void SetMaster(float value) 
    {
        GameData.masterVolume = value;
        AudioListener.volume = value;
    }

    public void SetSfx(float value)
    {
        GameData.sfxVolume = value;
    }

    public void SetMusic(float value)
    {
        GameData.musicVolume = value;
    }

    public void SetOffset(float value)
    {
        GameData.audioOffset = value / 1000f;
        ShowOffset();
    }

    void ShowOffset()
    {
        float milliseconds = Mathf.Round(GameData.audioOffset * 1000f);
        string sign = "";

        if (milliseconds > 0f)
        {
            sign = "+";
        }

        offsetText.text = sign + milliseconds + " ms";
    }
}
