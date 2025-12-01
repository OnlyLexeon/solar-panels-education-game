using UnityEngine;
using UnityEngine.UI;
public class AudioSettingsUI : MonoBehaviour
{
    public Slider musicSlider;
    public Slider sfxSlider;

    void Start()
    {
        // Load saved values (or default to 1)
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float sfxVol = PlayerPrefs.GetFloat("SFXVolume", 1f);

        musicSlider.value = musicVol;
        sfxSlider.value = sfxVol;

        musicSlider.onValueChanged.AddListener((v) =>
        {
            AudioManager.Instance.SetMusicVolume(v);
            PlayerPrefs.SetFloat("MusicVolume", v);
            PlayerPrefs.Save();
        });

        sfxSlider.onValueChanged.AddListener((v) =>
        {
            AudioManager.Instance.SetSFXVolume(v);
            PlayerPrefs.SetFloat("SFXVolume", v);
            PlayerPrefs.Save();
        });
    }
}
