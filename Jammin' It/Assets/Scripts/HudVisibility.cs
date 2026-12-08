using UnityEngine;

public class HudVisibility : MonoBehaviour
{
    // variables
    public CanvasGroup hud; 
    public GameObject pausePanel;
    public GameObject settingsPanel;
    public GameObject gameOverPanel;

    void Update()
    {
        if (pausePanel.activeSelf || settingsPanel.activeSelf || gameOverPanel.activeSelf) // if any of the full screen uis are open
        {
            hud.alpha = 0f; // hide the hud
        }
        else // if none of them are open
        {
            hud.alpha = 1f; // show the hud
        }
    }
}
