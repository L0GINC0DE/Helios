using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicSource : MonoBehaviour
{
    private const string MusicVolumeKey = "MusicVolume";
    private const float MinVolume = 0.001f;

    private AudioSource audioSource;
    private static int lastSelectedSongIndex;
    private int lastSongIndex = -1;
    private Tween fadeTween;
    private float defaultVolume = 1f;

    public SongSo[] songSos;
    [SerializeField] private float previewStartSeconds = 30f;
    [SerializeField] private float songChangeFadeOutDuration = 0.5f;
    [SerializeField] private float selectedPreviewVolume = 0.35f;
    [SerializeField] private float selectedPreviewFadeDuration = 0.3f;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        defaultVolume = audioSource.volume;
        ApplySavedMuteState();
    }

    private void Start()
    {
        PlaySelectedSong();
    }

    private void Update()
    {
        PlaySelectedSong();
    }

    private void PlaySelectedSong()
    {
        if (songSos == null || songSos.Length == 0)
            return;

        int songIndex = GetCurrentSongIndex();
        if (songIndex == lastSongIndex)
            return;

        SongSo selectedSong = songSos[songIndex];
        if (selectedSong == null || selectedSong.clip == null)
            return;

        lastSelectedSongIndex = songIndex;
        lastSongIndex = songIndex;
        fadeTween?.Kill();

        if (audioSource.isPlaying && audioSource.clip != null)
        {
            fadeTween = audioSource
                .DOFade(0f, songChangeFadeOutDuration)
                .SetEase(Ease.OutQuad)
                .OnComplete(() => PlaySong(selectedSong));
            return;
        }

        PlaySong(selectedSong);
    }

    private void PlaySong(SongSo selectedSong)
    {
        audioSource.clip = selectedSong.clip;
        audioSource.time = Mathf.Clamp(previewStartSeconds, 0f, selectedSong.clip.length);
        audioSource.volume = defaultVolume;
        ApplySavedMuteState();
        audioSource.Play();
    }

    public void SetMuted(bool muted)
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        audioSource.mute = muted;
    }

    public void FadeOutCurrentSong()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        fadeTween?.Kill();
        fadeTween = audioSource
            .DOFade(0f, songChangeFadeOutDuration)
            .SetEase(Ease.OutQuad)
            .OnComplete(audioSource.Stop);
    }

    public void LowerCurrentSongVolume()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        fadeTween?.Kill();
        fadeTween = audioSource
            .DOFade(defaultVolume * selectedPreviewVolume, selectedPreviewFadeDuration)
            .SetEase(Ease.OutQuad);
    }

    public void RestoreCurrentSongVolume()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        fadeTween?.Kill();
        fadeTween = audioSource
            .DOFade(defaultVolume, selectedPreviewFadeDuration)
            .SetEase(Ease.OutQuad)
            .OnComplete(ApplySavedMuteState);
    }

    public SongSo GetCurrentSelectedSong()
    {
        if (songSos == null || songSos.Length == 0)
            return null;

        return songSos[GetCurrentSongIndex()];
    }

    private int GetCurrentSongIndex()
    {
        int currentIndex = Choose.instance != null ? Choose.instance.currentIndex : lastSelectedSongIndex;
        return Mathf.Clamp(currentIndex, 0, songSos.Length - 1);
    }

    private void ApplySavedMuteState()
    {
        SetMuted(PlayerPrefs.GetFloat(MusicVolumeKey, 1f) <= MinVolume);
    }
}
