using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Health : MonoBehaviour
{
    // variables
    public static Health instance;

    public Image healthFill;
    public GameObject gameOverPanel;
    public PauseMenu pauseMenu;
    public TMP_Text gameOverTitle;

    public float maxHealth = 100f;
    public float hitHeal = 2f;
    public float missDamage = 5f;
    public float extraDamagePerMiss = 3f;

    float health;
    int missStreak;
    bool failed;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        health = maxHealth; // sets health to max health
        healthFill.fillAmount = 1f; // sets fill amount
    }

    void Update() // handles moving the bar toward the real health value
    {
        float target = health / maxHealth;
        healthFill.fillAmount = Mathf.Lerp(healthFill.fillAmount, target, 10f * Time.unscaledDeltaTime);
    }

    public void Heal() 
    {
        if (failed) 
        {
            return;
        }

        missStreak = 0; // sets streak to 0 
        health = Mathf.Min(maxHealth, health + hitHeal); // heals and stops it going over max
    }

    public void Damage()
    {
        if (failed)
        {
            return;
        }

        missStreak++; // adds one to the misstreak
        health -= missDamage + (missStreak - 1) * extraDamagePerMiss; // pentaly for missing in a row

        if (health <= 0f) // if health is 0 
        {
            health = 0f; // set health to 0 
            Fail(); // fail them
        }
    }

    void Fail()
    {
        failed = true; // they have failed
        pauseMenu.enabled = false; // disables player being able to pause
        gameOverPanel.SetActive(true); // turns on the ui
        Time.timeScale = 0f; // stops the game
    }

    public void Finish() // when the song ends
    {
        if (failed)
        {
            return; // stops it if they already failed
        }

        failed = true; // stops health changing now its over
        gameOverTitle.text = "CLEARED!"; // changes the title from failed to cleared
        pauseMenu.enabled = false; // disables player being able to pause
        gameOverPanel.SetActive(true); // turns on the ui
        Time.timeScale = 0f; // stops the game
    }

    public void Retry() // if they click retry button
    {
        SoundManager.instance.PlayClick(); // sfx
        SceneTransition.instance.Load("MainScene"); // load game scene 
    }

    public void GoToMainMenu() // if they click main menu button
    {
        SoundManager.instance.PlayClick(); // sfx
        SceneTransition.instance.Load("MainMenu"); // load main menu 
    }
}
