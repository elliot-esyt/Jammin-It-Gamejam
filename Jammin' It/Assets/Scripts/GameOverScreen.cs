using UnityEngine;
using TMPro;

public class GameOverScreen : MonoBehaviour
{
    // variable
    public GameObject[] rows;
    public TMP_Text[] values;
    public GameObject rankGroup;
    public TMP_Text rankText;
    public TMP_Text accuracyText;
    public TMP_Text bestAccuracyText;
    public GameObject newBestText;

    public float tickTime = 0.7f;
    public float stageDelay = 0.2f;
    public float tickInterval = 0.05f;
    public int maxPoints = 320;
    public float ssAccuracy = 97f;
    public float sAccuracy = 92f;
    public float aAccuracy = 80f;
    public float bAccuracy = 60f;

    int[] targets = new int[6];
    float accuracy;
    bool newBest;
    int stage;
    float timer;
    float tickTimer;
    int lastValue;
    float popTimer;

    void OnEnable() // when the panel appears
    {
        ScoreManager score = ScoreManager.instance; // gets the numbers
        
        // gets all the data 
        targets[0] = score.runGained;
        targets[1] = score.runLost;
        targets[2] = score.runGained - score.runLost;
        targets[3] = score.runBestCombo;
        targets[4] = GameData.bestStreak;

        accuracy = 0f; // defines accuracy

        if (score.runNotes > 0) 
        {
            accuracy = score.runPoints / (float)(score.runNotes * maxPoints) * 100f; // calculates accuracy as a percentage
        }

        bool newBestAccuracy = accuracy > GameData.bestAccuracy; // sees if its a best accuracy

        if (newBestAccuracy) // if it is
        {
            GameData.bestAccuracy = accuracy; // saves it as the new best
            bestAccuracyText.text = "NEW BEST " + accuracy.ToString("F1") + "%"; // F1 keeps one decimal place
            bestAccuracyText.color = new Color(1f, 0.84f, 0f); // gold
        }
        else
        {
            bestAccuracyText.text = "BEST " + GameData.bestAccuracy.ToString("F1") + "%"; // shows the old best
            bestAccuracyText.color = new Color(0.8f, 0.8f, 0.8f); // grey
        }

        newBest = targets[2] > GameData.bestRun; // sees if its a best run

        if (newBest) // if it is
        {
            GameData.bestRun = targets[2]; // saves it as the new best
        }

        targets[5] = GameData.bestRun; // best run row shows whatever the best is now

        // hides every row and sets the numbers back to 0
        for (int i = 0; i < rows.Length; i++)
        {
            rows[i].SetActive(false);
            ShowValue(i, 0f);
        }

        rankGroup.SetActive(false); // hides the rank stuff until the end
        rankText.gameObject.SetActive(false);
        bestAccuracyText.gameObject.SetActive(false); // hides the best accuracy until the rank shows
        newBestText.SetActive(false);
        accuracyText.text = "0.0%";

        rows[0].SetActive(true); // shows the first row
        stage = 0; // starts on the first row
        timer = -stageDelay; // small pause before it starts counting
        lastValue = 0; // resets the tick sound tracking
        tickTimer = 0f;
        popTimer = 10f; // stops the rank pop until its shown
    }

    void Update()
    {
        if (stage <= 6) // while its still counting
        {
            timer += Time.unscaledDeltaTime; // unscaled because the game is frozen
            float progress = Mathf.Clamp01(timer / tickTime); // goes from 0 to 1

            if (stage < 6) // number rows
            {
                ShowValue(stage, progress);
            }
            else // the accuracy
            {
                accuracyText.text = (accuracy * progress).ToString("F1") + "%";
            }

            tickTimer += Time.unscaledDeltaTime;

            int current = 0; // the number its showing right now

            if (stage < 6)
            {
                current = Mathf.RoundToInt(targets[stage] * progress);
            }
            else
            {
                current = Mathf.RoundToInt(accuracy * progress * 10f);
            }

            if (timer > 0f && current != lastValue && tickTimer >= tickInterval) // only ticks when the number changes
            {
                tickTimer = 0f;
                lastValue = current;
                SoundManager.instance.PlayTickUp(); // sfx
            }

            if (progress >= 1f) // when its done counting
            {
                NextStage();
            }
        }

        popTimer += Time.unscaledDeltaTime;
        float scale = Mathf.Lerp(2f, 1f, popTimer / 0.25f); // rank letter shrinks from big to normal
        rankText.transform.localScale = Vector3.one * scale;
    }

    void NextStage() // moves onto the next row
    {
        stage++;
        timer = -stageDelay;
        lastValue = 0;

        if (stage < 6) // still rows left
        {
            rows[stage].SetActive(true);
        }
        else if (stage == 6) // all rows done so show the accuracy
        {
            newBestText.SetActive(newBest); // only shows if its a new best
            rankGroup.SetActive(true);
        }
        else // accuracy done so show the rank
        {
            ShowRank();
        }
    }

    void ShowValue(int index, float progress) // writes the number into a row
    {
        string number = Mathf.RoundToInt(targets[index] * progress).ToString("N0"); // N0 adds the commas

        if (index == 0) // gained gets a +
        {
            number = "+" + number;
        }

        if (index == 1) // lost gets a -
        {
            number = "-" + number;
        }

        values[index].text = number;
    }

    void ShowRank() // works out the rank from the accuracy
    {
        if (accuracy >= ssAccuracy) // checks from best to worst
        {
            rankText.text = "SS";
            rankText.color = new Color(1f, 0.84f, 0f);
        }
        else if (accuracy >= sAccuracy)
        {
            rankText.text = "S";
            rankText.color = new Color(1f, 0.6f, 0.1f);
        }
        else if (accuracy >= aAccuracy)
        {
            rankText.text = "A";
            rankText.color = Color.green;
        }
        else if (accuracy >= bAccuracy)
        {
            rankText.text = "B";
            rankText.color = new Color(0.3f, 0.6f, 1f);
        }
        else
        {
            rankText.text = "C";
            rankText.color = new Color(0.7f, 0.7f, 0.7f);
        }

        rankText.gameObject.SetActive(true);
        bestAccuracyText.gameObject.SetActive(true); // shows the best accuracy with the rank
        popTimer = 0f; // starts the pop
    }
}
