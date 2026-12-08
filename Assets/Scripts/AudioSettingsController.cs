
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettingsController : MonoBehaviour
{
    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Volume Sliders")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;

    private void Start()
    {
        // Check required references
        if (audioMixer == null)
        {
            Debug.LogError("Audio Mixer is not assigned!");
            return;
        }

        if (masterVolumeSlider == null ||
            musicVolumeSlider == null ||
            sfxVolumeSlider == null)
        {
            Debug.LogError("One or more volume sliders are missing!");
            return;
        }

        // Load saved volume settings
        float masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        float musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);

        // Register slider listeners
        masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);

        // Set slider positions
        masterVolumeSlider.value = masterVolume;
        musicVolumeSlider.value = musicVolume;
        sfxVolumeSlider.value = sfxVolume;

        // Apply saved values to the Audio Mixer immediately
        SetMasterVolume(masterVolume);
        SetMusicVolume(musicVolume);
        SetSFXVolume(sfxVolume);

        Debug.Log("Audio Settings initialized successfully!");
    }

    public void SetMasterVolume(float volume)
    {
        SetMixerVolume("MasterVolume", volume);
        PlayerPrefs.SetFloat("MasterVolume", volume);

        Debug.Log("Master Volume: " + volume);
    }

    public void SetMusicVolume(float volume)
    {
        SetMixerVolume("MusicVolume", volume);
        PlayerPrefs.SetFloat("MusicVolume", volume);

        Debug.Log("Music Volume: " + volume);
    }

    public void SetSFXVolume(float volume)
    {
        SetMixerVolume("SFXVolume", volume);
        PlayerPrefs.SetFloat("SFXVolume", volume);

        Debug.Log("SFX Volume: " + volume);
    }

    private void SetMixerVolume(string parameterName, float volume)
    {
        float decibels = ConvertToDecibels(volume);

        bool success = audioMixer.SetFloat(parameterName, decibels);

        if (!success)
        {
            Debug.LogError("Could not set Audio Mixer parameter: " + parameterName);
        }
    }

    private float ConvertToDecibels(float volume)
    {
        return volume > 0.0001f
            ? Mathf.Log10(volume) * 20f
            : -80f;
    }

    private void OnDisable()
    {
        PlayerPrefs.Save();
    }
}
