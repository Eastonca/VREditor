using UnityEngine;

/// <summary>
/// An audio manager that manages the audio aspect of this game
/// A basic singleton setup allows public functions to be called anywhere in other scripts
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    // Audio Clips Imports
    [Header("Audio Clips")]
    public AudioClip clickClip;
    public AudioClip deleteClip;
    public AudioClip backgroundMusic;

    // sfxSource used for clicks and delete sfx
    private AudioSource sfxSource;
    
    // musicSource used for background music
    private AudioSource musicSource;

    // Set up the manager once loaded
    void Awake()
    {
        // basic singleton setup, destroy the current one if one is present
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); return; }

        // create 2 audioSources: one for SFX, one for background music
        sfxSource = gameObject.AddComponent<AudioSource>();
        musicSource = gameObject.AddComponent<AudioSource>();
        
        // volumes customized 
        musicSource.volume = 0.15f;
        sfxSource.volume = 0.4f;
        PlayBGMusic();
        musicSource.loop = true;
    }
    
    // play BG music
    private void PlayBGMusic()
    {
        musicSource.clip = backgroundMusic;
        musicSource.Play();
    }
    
    // the following methods can be called anywhere with AudioManager.Instance.methodName
    public void PlayClick()
    {
        sfxSource.PlayOneShot(clickClip);
    }

    public void PlayDelete()
    {
        sfxSource.PlayOneShot(deleteClip);
    }
}