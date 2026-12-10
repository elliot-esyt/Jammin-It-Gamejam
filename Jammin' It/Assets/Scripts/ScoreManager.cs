using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    // variables
    public static ScoreManager instance;

    public TMP_Text coinsText;
    public TMP_Text comboText;
    public TMP_Text judgementText;
    public TMP_Text multiplierText;
    public Image multiplierFill;

    public float perfectWindow = 0.018f;
    public float marvelousWindow = 0.043f;
    public float greatWindow = 0.076f;
    public float goodWindow = 0.106f;
    public float okayWindow = 0.127f;
    public float missWindow = 0.164f;
    public int wrongPressPenalty = 50;
    public int combosPerMultiplier = 10;
    public int maxMultiplier = 4;

    public Color lastColor = Color.white;

    public int runGained;
    public int runLost;
    public int runBestCombo;
    public int runPoints;
    public int runNotes;

    int combo;
    float popTimer = 10f;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UpdateText();
        judgementText.text = ""; // blanks the text on start (so in edit view i can redesign the ui)
    }

    void Update() 
    {
        popTimer += Time.deltaTime; // time of the pop fx

        multiplierFill.fillAmount = Mathf.Lerp(multiplierFill.fillAmount, GetProgress(), 10f * Time.deltaTime); // smoothly moves the ring to the right amount

        float scale = Mathf.Lerp(1.6f, 1f, popTimer / 0.15f); // handles scaling it
        judgementText.transform.localScale = Vector3.one * scale; // makes it scale

        float alpha = 1f - Mathf.Clamp01((popTimer - 0.4f) / 0.4f); // stays solid for 0.4s then fades out over the next 0.4s
        Color color = judgementText.color; // defines colour
        color.a = alpha;
        judgementText.color = color; // sets it 
    }

    public int Judge(float timeDifference) // handles time differences based oin when they clicked it, defines the name and the colour
    {
        if (timeDifference <= perfectWindow)
        {
            return Hit(320, "Perfect", new Color(1f, 0.84f, 0f));
        }
        else if (timeDifference <= marvelousWindow)
        {
            return Hit(300, "Marvelous", new Color(0.7f, 0.3f, 1f));
        }
        else if (timeDifference <= greatWindow)
        {
            return Hit(200, "Great", Color.green);
        }
        else if (timeDifference <= goodWindow)
        {
            return Hit(100, "Good", Color.green);
        }
        else if (timeDifference <= okayWindow)
        {
            return Hit(50, "Okay", new Color(0.3f, 0.5f, 1f));
        }

        Miss(); 
        return 0;
    }

    int Hit(int points, string result, Color color) // if something was hit
    {
        combo++; // add 1 to combo count
        runPoints += points;
        runNotes++;

        if (combo > runBestCombo)
        {
            runBestCombo = combo;
        }

        if (combo > GameData.bestStreak) 
        {
            GameData.bestStreak = combo; // sets best streak for main menu
        }

        UpdateText(); 
        ShowJudgement(result, color); // calls showjudgement with the data
        SoundManager.instance.PlayHit(); // sfx
        Health.instance.Heal();
        return points * GetMultiplier(); // coins are multiplied but the accuracy points arent
    }

    float GetProgress() // works out how full the ring is
    {
        if (GetMultiplier() == maxMultiplier) // if its already maxed
        {
            return 1f; // keeps the ring full
        }

        return (combo % combosPerMultiplier) / (float)combosPerMultiplier; // how far through the current multiplier they are, 0 to 1
    }

    int GetMultiplier() // works out the multiplier from the combo
    {
        return Mathf.Min(maxMultiplier, 1 + combo / combosPerMultiplier); // goes up every 10 combo and stops at the max
    }

    public void Miss() // if they miss
    {
        runLost += Mathf.Min(GameData.coins, wrongPressPenalty);
        GameData.coins = Mathf.Max(0, GameData.coins - wrongPressPenalty); // gives a pentaly for missing
        combo = 0; // reset combo
        UpdateText(); 
        ShowJudgement("Miss", Color.red); // feeds data to showjudgement
        runNotes++;
        SoundManager.instance.PlayError(); // sfx
        Health.instance.Damage();
    }

    public void WrongPress() // if they press a key when theres no jam close enough to hit
    {
        runLost += Mathf.Min(GameData.coins, wrongPressPenalty);
        GameData.coins = Mathf.Max(0, GameData.coins - wrongPressPenalty); // gives a pentaly for missing
        combo = 0; // resets comvbo
        UpdateText();
        ShowJudgement("Miss", Color.red);// feeds data to showjudgement
        SoundManager.instance.PlayError(); // sfx
        Health.instance.Damage();
    }

    public void AddCoins(int amount) // adds coins to the total
    {
        runGained += amount;
        GameData.coins += amount; // adds the amount 
        UpdateText(); // updatesx txt
    }

    void ShowJudgement(string result, Color color) // shows the judegement
    {
        judgementText.text = result; // sets the text to the result
        judgementText.color = color; // and the colour to the thing defined earlier
        lastColor = color; 
        popTimer = 0f; // sets timer to 0f
    }

    void UpdateText() // updates text on hud
    {
        coinsText.text = GameData.coins.ToString(); // coin updates
        comboText.text = combo.ToString(); // combo updatess
        multiplierText.text = "x" + GetMultiplier(); // multiplier updates
    }
}
