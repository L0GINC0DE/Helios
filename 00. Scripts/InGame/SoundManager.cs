using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;


[System.Serializable]
public class Sound
{
    public string name;

    public AudioClip clip;
    
    

    [Range(0f, 1f)]
    public float volume;
    [Range(.1f, 3f)]
    public float pitch;

    public bool loop;

    [HideInInspector]
    public AudioSource source;
}

public class SoundManager : MonoBehaviour
{
    private const float MinVolume = 0.001f;

    public AudioSource audioSource;
    public AudioMixerGroup sfxOutputGroup;

    public static SoundManager instance;

    public SongSo SongSo;
    [SerializeField] private bool useMenuSelectedSong = true;

    public Sound[] sounds;

    private float songStartBeat = 5f;
    private bool songStarted;

    [Header("InGame Bloom Flash")]
    [SerializeField] private Volume inGameVolume;
    [SerializeField] private float bloomFlashIntensity = 24f;
    [SerializeField] private float bloomFlashBeatDelay = 0.5f;
    [SerializeField] private float bloomFlashFadeDuration = 2.2f;
    [SerializeField] private float backgroundFlashMultiplier = 1.8f;

    private Bloom inGameBloom;
    private float normalBloomIntensity;
    private SpriteRenderer backgroundRenderer;
    private Color normalBackgroundColor = Color.white;
    private readonly List<float> bloomFlashBeats = new();
    private int nextBloomFlashIndex;
    private bool bloomFlashFading;
    private float bloomFlashFadeTimer;

    private void Awake()
    {
        instance = this;
        ApplySelectedSong();

        ResolveMixerGroups();
        ApplySavedMixerVolumes();

        foreach (Sound s in sounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.loop = s.loop;
            s.source.outputAudioMixerGroup = sfxOutputGroup;
        }

        if (SongSo != null)
            audioSource.clip = SongSo.clip;
        else
            Debug.LogWarning("SongSo is missing.");

        ApplySelectedBackground();
        CacheInGameBloom();
        PrepareBloomFlashTimes();
    }

    private void Start()
    {
        PrepareAudioClips();
        StartCoroutine(LatePlay());

    }

    private void Update()
    {
        TryPlayInGameBloomFlash();
        UpdateInGameBloomFlash();
    }

    public void Play(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);

        if (s == null) return;
        s.source.Play();
    }

    private void PrepareAudioClips()
    {
        LoadClip(audioSource.clip);

        foreach (Sound s in sounds)
        {
            LoadClip(s.clip);
        }
    }

    private void LoadClip(AudioClip clip)
    {
        if (clip == null || clip.loadState == AudioDataLoadState.Loaded) return;
        clip.LoadAudioData();
    }

    private void ResolveMixerGroups()
    {
        if (audioSource == null || audioSource.outputAudioMixerGroup == null || sfxOutputGroup != null)
            return;

        AudioMixer mixer = audioSource.outputAudioMixerGroup.audioMixer;
        AudioMixerGroup[] sfxGroups = mixer.FindMatchingGroups("SFX");

        if (sfxGroups.Length > 0)
            sfxOutputGroup = sfxGroups[0];
    }

    private void ApplySavedMixerVolumes()
    {
        if (audioSource == null || audioSource.outputAudioMixerGroup == null)
            return;

        AudioMixer mixer = audioSource.outputAudioMixerGroup.audioMixer;
        float musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);

        mixer.SetFloat("Music", ToDecibel(musicVolume));
        mixer.SetFloat("SFX", ToDecibel(sfxVolume));
        audioSource.mute = musicVolume <= MinVolume;
    }

    private float ToDecibel(float volume)
    {
        return Mathf.Log10(Mathf.Max(volume, MinVolume)) * 20f;
    }

    private void ApplySelectedSong()
    {
        if (useMenuSelectedSong && SongSelection.CurrentSong != null)
            SongSo = SongSelection.CurrentSong;
    }

    private void ApplySelectedBackground()
    {
        if (SongSo == null || SongSo.background == null)
            return;

        GameObject backgroundObject = GameObject.Find("BackGround");
        if (backgroundObject == null)
            return;

        SpriteRenderer backgroundRenderer = backgroundObject.GetComponent<SpriteRenderer>();
        if (backgroundRenderer == null)
            return;

        this.backgroundRenderer = backgroundRenderer;
        this.backgroundRenderer.sprite = SongSo.background;
        normalBackgroundColor = this.backgroundRenderer.color;
    }

    public float GetStartBeat()
    {
        return songStartBeat / NoteManager.instance.BeatTime;
    }

    public float GetChartTime()
    {
        if (audioSource != null && songStarted)
            return songStartBeat + audioSource.time;

        return Time.timeSinceLevelLoad;
    }

    private IEnumerator LatePlay()
    {
        yield return new WaitForSeconds(songStartBeat);
        audioSource.Play();
        songStarted = true;
    }

    private void CacheInGameBloom()
    {
        if (inGameVolume == null)
        {
            GameObject volumeObject = GameObject.Find("VolumeManager");
            if (volumeObject != null)
                inGameVolume = volumeObject.GetComponent<Volume>();
        }

        if (inGameVolume == null || !inGameVolume.profile.TryGet(out inGameBloom))
            return;

        inGameBloom.intensity.overrideState = true;
        normalBloomIntensity = inGameBloom.intensity.value;
    }

    private void TryPlayInGameBloomFlash()
    {
        if (!songStarted || SongSo == null || SongSo.bpm <= 0f || audioSource == null)
            return;

        if (nextBloomFlashIndex >= bloomFlashBeats.Count)
            return;

        float songBeat = audioSource.time / (60f / SongSo.bpm);
        while (nextBloomFlashIndex < bloomFlashBeats.Count &&
               songBeat >= bloomFlashBeats[nextBloomFlashIndex])
        {
            nextBloomFlashIndex++;
            PlayInGameBloomFlash();
        }
    }

    private void PlayInGameBloomFlash()
    {
        if (inGameBloom == null)
            return;

        inGameBloom.intensity.value = bloomFlashIntensity;
        FlashBackground();
        bloomFlashFadeTimer = 0f;
        bloomFlashFading = true;
    }

    private void UpdateInGameBloomFlash()
    {
        if (!bloomFlashFading || inGameBloom == null)
            return;

        float fadeDuration = Mathf.Max(0.01f, bloomFlashFadeDuration);
        bloomFlashFadeTimer += Time.deltaTime;
        float t = Mathf.Clamp01(bloomFlashFadeTimer / fadeDuration);
        float easedT = 1f - Mathf.Cos(t * Mathf.PI * 0.5f);
        inGameBloom.intensity.value = Mathf.Lerp(bloomFlashIntensity, normalBloomIntensity, easedT);
        FadeBackground(easedT);

        if (t < 1f)
            return;

        inGameBloom.intensity.value = normalBloomIntensity;
        RestoreBackground();
        bloomFlashFading = false;
    }

    private void PrepareBloomFlashTimes()
    {
        bloomFlashBeats.Clear();
        nextBloomFlashIndex = 0;

        if (SongSo == null || SongSo.inGameBloomFlashBeats == null)
            return;

        foreach (float flashBeat in SongSo.inGameBloomFlashBeats)
        {
            if (flashBeat >= 0f)
                bloomFlashBeats.Add(flashBeat + bloomFlashBeatDelay);
        }

        bloomFlashBeats.Sort();
    }

    private void OnDisable()
    {
        RestoreInGameBloom();
    }

    private void OnDestroy()
    {
        RestoreInGameBloom();
    }

    private void RestoreInGameBloom()
    {
        bloomFlashFading = false;

        if (inGameBloom != null)
            inGameBloom.intensity.value = normalBloomIntensity;

        RestoreBackground();
    }

    private void FlashBackground()
    {
        if (backgroundRenderer == null)
            return;

        backgroundRenderer.color = new Color(
            normalBackgroundColor.r * backgroundFlashMultiplier,
            normalBackgroundColor.g * backgroundFlashMultiplier,
            normalBackgroundColor.b * backgroundFlashMultiplier,
            normalBackgroundColor.a);
    }

    private void FadeBackground(float t)
    {
        if (backgroundRenderer == null)
            return;

        Color flashColor = new Color(
            normalBackgroundColor.r * backgroundFlashMultiplier,
            normalBackgroundColor.g * backgroundFlashMultiplier,
            normalBackgroundColor.b * backgroundFlashMultiplier,
            normalBackgroundColor.a);

        backgroundRenderer.color = Color.Lerp(flashColor, normalBackgroundColor, t);
    }

    private void RestoreBackground()
    {
        if (backgroundRenderer != null)
            backgroundRenderer.color = normalBackgroundColor;
    }
}
