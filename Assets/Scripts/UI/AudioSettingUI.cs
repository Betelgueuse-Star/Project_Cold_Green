
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Volume Sliders")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider uiSlider;

    private const string MasterVolumeKey = "MasterVolume";
    private const string MusicVolumeKey = "MusicVolume";
    private const string SFXVolumeKey = "SFXVolume";
    private const string UIVolumeKey = "UIVolume";

    private const float MinVolume = -80f;
    private const float MaxVolume = 0f;

    private void Start()
    {
        LoadVolumeSettings();

        masterSlider.onValueChanged.AddListener(SetMasterVolume);
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        uiSlider.onValueChanged.AddListener(SetUIVolume);
    }

    private void OnDestroy()
    {
        if (masterSlider != null)
            masterSlider.onValueChanged.RemoveListener(SetMasterVolume);

        if (musicSlider != null)
            musicSlider.onValueChanged.RemoveListener(SetMusicVolume);

        if (sfxSlider != null)
            sfxSlider.onValueChanged.RemoveListener(SetSFXVolume);

        if (uiSlider != null)
            uiSlider.onValueChanged.RemoveListener(SetUIVolume);
    }

    private void LoadVolumeSettings()
    {
        float masterVolume = PlayerPrefs.GetFloat(MasterVolumeKey, 1f);
        float musicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, 0.5f);
        float sfxVolume = PlayerPrefs.GetFloat(SFXVolumeKey, 1f);
        float uiVolume = PlayerPrefs.GetFloat(UIVolumeKey, 1f);

        masterSlider.value = masterVolume;
        musicSlider.value = musicVolume;
        sfxSlider.value = sfxVolume;
        uiSlider.value = uiVolume;

        SetMasterVolume(masterVolume);
        SetMusicVolume(musicVolume);
        SetSFXVolume(sfxVolume);
        SetUIVolume(uiVolume);
    }

    private void SetMasterVolume(float value)
    {
        SetMixerVolume(MasterVolumeKey, value);
        PlayerPrefs.SetFloat(MasterVolumeKey, value);
    }

    private void SetMusicVolume(float value)
    {
        SetMixerVolume(MusicVolumeKey, value);
        PlayerPrefs.SetFloat(MusicVolumeKey, value);
    }

    private void SetSFXVolume(float value)
    {
        SetMixerVolume(SFXVolumeKey, value);
        PlayerPrefs.SetFloat(SFXVolumeKey, value);
    }

    private void SetUIVolume(float value)
    {
        SetMixerVolume(UIVolumeKey, value);
        PlayerPrefs.SetFloat(UIVolumeKey, value);
    }

    private void SetMixerVolume(string parameter, float value)
    {
        float decibels;

        if (value <= 0.0001f)
        {
            decibels = MinVolume;
        }
        else
        {
            decibels = Mathf.Log10(value) * 20f;
        }

        decibels = Mathf.Clamp(decibels, MinVolume, MaxVolume);

        audioMixer.SetFloat(parameter, decibels);
    }
}
