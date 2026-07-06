using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class MainMenuSoundManager : MonoBehaviour
{
    private const string MusicVolumeKey = "MusicVolume";
    private const string SFXVolumeKey = "SFXVolume";
    private const float MinVolume = 0.001f;

    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;
    
    public AudioMixer audioMixer;

    private void Awake()
    {
        ResolveAudioMixer();

        if (musicVolumeSlider == null || sfxVolumeSlider == null)
        {
            Debug.LogWarning("MainMenuSoundManager: volume sliders are missing.");
            return;
        }

        musicVolumeSlider.onValueChanged.RemoveListener(SetMusicVolume);
        sfxVolumeSlider.onValueChanged.RemoveListener(SetSFXVolume);

        float musicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, 1f);
        float sfxVolume = PlayerPrefs.GetFloat(SFXVolumeKey, 1f);

        musicVolumeSlider.SetValueWithoutNotify(musicVolume);
        sfxVolumeSlider.SetValueWithoutNotify(sfxVolume);
        ApplyMusicVolume(musicVolume);
        ApplySFXVolume(sfxVolume);

        musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);
    }

    private void Start()
    {
        ResolveAudioMixer();
        ApplyMusicVolume(PlayerPrefs.GetFloat(MusicVolumeKey, 1f));
        ApplySFXVolume(PlayerPrefs.GetFloat(SFXVolumeKey, 1f));
    }

    private void OnDisable()
    {
        PlayerPrefs.Save();
    }
    
    public void SetMusicVolume(float volume)
    {
        volume = Mathf.Clamp(volume, musicVolumeSlider.minValue, musicVolumeSlider.maxValue);
        PlayerPrefs.SetFloat(MusicVolumeKey, volume);
        PlayerPrefs.Save();
        ApplyMusicVolume(volume);
    }
 
    public void SetSFXVolume(float volume)
    {
        volume = Mathf.Clamp(volume, sfxVolumeSlider.minValue, sfxVolumeSlider.maxValue);
        PlayerPrefs.SetFloat(SFXVolumeKey, volume);
        PlayerPrefs.Save();
        ApplySFXVolume(volume);
    }

    private void ApplyMusicVolume(float volume)
    {
        if (audioMixer == null)
            return;

        audioMixer.SetFloat("Music", ToDecibel(volume));
        ApplyMusicSourceVolume(volume);
    }

    private void ApplySFXVolume(float volume)
    {
        if (audioMixer == null)
            return;

        audioMixer.SetFloat("SFX", ToDecibel(volume));
    }

    private float ToDecibel(float volume)
    {
        return Mathf.Log10(Mathf.Max(volume, MinVolume)) * 10f;
    }

    private void ApplyMusicSourceVolume(float volume)
    {
        MusicSource[] musicSources = FindObjectsByType<MusicSource>(FindObjectsSortMode.None);

        foreach (MusicSource musicSource in musicSources)
        {
            musicSource.SetMuted(volume <= MinVolume);
        }
    }

    private void ResolveAudioMixer()
    {
        if (audioMixer != null)
            return;

        if (SoundManager.instance == null
            || SoundManager.instance.audioSource == null
            || SoundManager.instance.audioSource.outputAudioMixerGroup == null)
        {
            return;
        }

        audioMixer = SoundManager.instance.audioSource.outputAudioMixerGroup.audioMixer;
    }
}
