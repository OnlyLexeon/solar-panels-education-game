using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance; // Singleton

    [Header("Audio Sources")]
    public AudioSource musicSource;  // For background music
    public AudioSource sfxSource;    // For sound effects
    public AudioSource loopSfxSource;

    [Header("Audio Clips")]
    public AudioClip[] musicClips;   // Assign in Inspector
    public AudioClip[] sfxClips;     // Assign in Inspector

    private Dictionary<string, AudioClip> musicDict = new Dictionary<string, AudioClip>();
    private Dictionary<string, AudioClip> sfxDict = new Dictionary<string, AudioClip>();

    private void Awake()
    {
        // Singleton setup
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitDictionaries();
            SceneManager.sceneLoaded += OnSceneLoaded;
            PlaySceneMusic(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void InitDictionaries()
    {
        foreach (AudioClip clip in musicClips)
        {
            if (!musicDict.ContainsKey(clip.name))
                musicDict.Add(clip.name, clip);
        }

        foreach (AudioClip clip in sfxClips)
        {
            if (!sfxDict.ContainsKey(clip.name))
                sfxDict.Add(clip.name, clip);
        }
    }

    public void PlayMusic(string clipName, bool loop = true)
    {
        if (musicDict.TryGetValue(clipName, out AudioClip clip))
        {
            if (musicSource.clip == clip) return; // already playing
            musicSource.clip = clip;
            musicSource.loop = loop;
            musicSource.Play();
        }
        else
        {
            Debug.LogWarning($"Music clip {clipName} not found!");
        }
    }

    public void PlaySFX(string clipName)
    {
        if (sfxDict.TryGetValue(clipName, out AudioClip clip))
        {
            sfxSource.PlayOneShot(clip);
        }
        else
        {
            Debug.LogWarning($"SFX clip {clipName} not found!");
        }
    }

    public void PlayLoopSFX(string clipName)
    {
        if (sfxDict.TryGetValue(clipName, out AudioClip clip))
        {
            if (loopSfxSource.clip == clip && loopSfxSource.isPlaying) return;
            loopSfxSource.clip = clip;
            loopSfxSource.loop = true;
            loopSfxSource.Play();
        }
    }

    public void StopLoopSFX()
    {
        loopSfxSource.Stop();
        loopSfxSource.clip = null;
    }

    public void SetMusicVolume(float volume)
    {
        musicSource.volume = Mathf.Clamp01(volume);
    }

    public void SetSFXVolume(float v)
    {
        sfxSource.volume = Mathf.Clamp01(v);
        loopSfxSource.volume = Mathf.Clamp01(v);
    }
    public void StopMusic()
    {
        musicSource.Stop();
    }
    public void StopSFX()
    {
        sfxSource.Stop();
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StopLoopSFX();
        PlaySceneMusic(scene.name);
    }
    private void PlaySceneMusic(string sceneName)
    {
        switch (sceneName)
        {
            case "gameScene":
                PlayMusic("Game");
                break;
            case "main menu":
                PlayMusic("MainMenu");
                break;
            default:
                StopMusic();
                break;
        }
    }
}