using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    // variables
    public GameObject pausePanel;
    public GameObject settingsPanel;
    public Countdown countdown;

    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame && countdown.counting == false && settingsPanel.activeSelf == false) // if esc is pressed, its not counting down and settings isnt open
        {
            if (pausePanel.activeSelf) // if pause is active
            {
                Resume(); // call resume 
            }
            else // if pause isnt active
            {
                Pause(); // then pause
            }
        }
    }

    public void Pause() // pause the game
    {
        pausePanel.SetActive(true); // show UI
        Time.timeScale = 0f;
    }

    public void Resume() // go backl to game
    {
        SoundManager.instance.PlayClick(); // sfx
        pausePanel.SetActive(false); // close ui
        settingsPanel.SetActive(false); // close ui
        countdown.StartCountdown(); // countdown 
    }

    public void OpenSettings() // open settings ui
    {
        SoundManager.instance.PlayClick(); // sfx
        settingsPanel.SetActive(true); // open stetings ui
    }

    public void CloseSettings() // close settings ui
    {
        SoundManager.instance.PlayClick();
        settingsPanel.SetActive(false);
    }

    public void GoToMainMenu() // main menu 
    {
        SoundManager.instance.PlayClick();
        SceneTransition.instance.Load("MainMenu"); // load
    }

    public void QuitGame()
    {
        SoundManager.instance.PlayClick();
        Application.Quit(); // close game
    }
}
