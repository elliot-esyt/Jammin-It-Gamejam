using UnityEngine;
using TMPro;

public class MainMenu : MonoBehaviour
{
    // variables
    public TMP_Text coinsText;
    public TMP_Text streakText;
    public GameObject settingsPanel;

    void Start()
    {
        Time.timeScale = 1f; // makes sure the game isnt left frozen from the pause menu
        coinsText.text = GameData.coins.ToString(); // sets the coins 
        streakText.text = GameData.bestStreak.ToString(); // sets the best streak 
    }

    public void Play() // clicks play
    {
        SoundManager.instance.PlayClick(); // sfx
        SceneTransition.instance.Load("MainScene"); // loads scene
    }

    public void OpenSettings() // opens settings ui
    {
        SoundManager.instance.PlayClick(); // sfx
        settingsPanel.SetActive(true); // opens ui
    }

    public void CloseSettings() // closes settings ui
    {
        SoundManager.instance.PlayClick(); // sfx
        settingsPanel.SetActive(false); // closes ui
    }

    public void QuitGame() // closes game
    {
        SoundManager.instance.PlayClick(); // sfx
        Application.Quit(); // does it
    }
}
