using UnityEngine;

public class SoundManager : MonoBehaviour
{
    // variables
    public static SoundManager instance;

    public AudioSource audioSource;
    public AudioSource tickSource;

    public AudioClip hitSound;
    public AudioClip errorSound;
    public AudioClip landSound;
    public float landVolume = 0.5f;
    public AudioClip countdownTickSound;
    public AudioClip countdownGoSound;
    public AudioClip buttonClickSound;
    public AudioClip hoverSound;

    void Awake()
    {
        instance = this;
    }

    void Play(AudioClip clip) // play it
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip, GameData.sfxVolume);
        }
    }

    // these are called when needed
    public void PlayHit()
    {
        Play(hitSound);
    }

    public void PlayError()
    {
        Play(errorSound);
    }

    public void PlayLand()
    {
        if (landSound != null)
        {
            audioSource.PlayOneShot(landSound, GameData.sfxVolume * landVolume);
        }
    }

    public void PlayCountdownTick()
    {
        Play(countdownTickSound);
    }

    public void PlayTickUp()
    {
        if (countdownTickSound != null)
        {
            tickSource.PlayOneShot(countdownTickSound, GameData.sfxVolume);
        }
    }

    public void PlayCountdownGo()
    {
        Play(countdownGoSound);
    }

    public void PlayClick()
    {
        Play(buttonClickSound);
    }

    public void PlayHover()
    {
        Play(hoverSound);
    }
}
