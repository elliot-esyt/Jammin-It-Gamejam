using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneTransition : MonoBehaviour
{
    // variables
    public static SceneTransition instance;
    static bool cameFromTransition;

    public Image fadePanel;
    public float fadeTime = 0.2f;

    string nextScene;
    bool fadingOut;
    bool fadingIn;
    float alpha;

    void Awake()
    {
        instance = this;
    }

    void Start() // fade in 
    {
        if (cameFromTransition) // but only after a transition
        {
            cameFromTransition = false; // ok its done now
            fadePanel.gameObject.SetActive(true); // make it active
            fadePanel.raycastTarget = false; // doesnt block mouse clicks when it fades 
            alpha = 1f; // sets alpha
            SetAlpha(alpha); // sets it 
            fadingIn = true; // starts fading it in 
        }
    }

    void Update()
    {
        float step = Mathf.Min(Time.unscaledDeltaTime, 0.05f) / fadeTime; // works oiut how miuch to change the alpha in that frame

        if (fadingIn) // if the game view is fading in (so turning the ui transparnet)
        {
            alpha = Mathf.Clamp01(alpha - step); // decreases for the fade fx
            SetAlpha(alpha); // set alpha to the new alpha value

            if (alpha <= 0f) // if its fully transparent
            {
                fadingIn = false; // its not fading anymnore
                fadePanel.gameObject.SetActive(false); // not active anymore
            }
        }

        if (fadingOut) // starts to make the ui solid to fade out the gameplay
        {
            alpha = Mathf.Clamp01(alpha + step); // increases the alpha towards solid
            SetAlpha(alpha); // sets it to that

            if (alpha >= 1f) // if its fully solid
            {
                fadingOut = false; // stop it
                cameFromTransition = true; // tells the next scene to fade in
                SceneManager.LoadScene(nextScene); // load the scene now its not there
            }
        }
    }

    public void Load(string sceneName) // called by the buttons, fades to black then loads the scene
    {
        Time.timeScale = 0f;
        nextScene = sceneName;
        fadingIn = false; 
        fadingOut = true;
        fadePanel.raycastTarget = true;
        fadePanel.gameObject.SetActive(true);
    }

    void SetAlpha(float value) // sets it to the given alpha
    {
        fadePanel.color = new Color(0f, 0f, 0f, value);
    }
}
