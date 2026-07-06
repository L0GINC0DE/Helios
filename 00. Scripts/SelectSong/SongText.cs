using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

public enum SongType
{
    Phoenix,
    Jackpot,
    Unity
}

public class SongText : MonoBehaviour
{
    public SongSo[] songSo;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descriptionText;
    public SongType songType = SongType.Phoenix;

    private int lastSongIndex = -1;
    private Tween titleFadeTween;
    private Tween descriptionFadeTween;

    private void Start()
    {
        RefreshSong(Choose.instance != null ? Choose.instance.currentIndex : (int)songType, true);
    }

    private void Update()
    {
        if (Choose.instance == null)
            return;

        if (Choose.instance.currentIndex != lastSongIndex)
            RefreshSong(Choose.instance.currentIndex, false);
    }

    private void RefreshSong(int songIndex, bool instant)
    {
        if (songSo == null || songSo.Length == 0 || titleText == null || descriptionText == null)
            return;

        songIndex = Mathf.Clamp(songIndex, 0, songSo.Length - 1);
        SongSo selectedSong = songSo[songIndex];
        if (selectedSong == null)
            return;

        lastSongIndex = songIndex;

        int songTypeCount = Enum.GetValues(typeof(SongType)).Length;
        songType = (SongType)Mathf.Clamp(songIndex, 0, songTypeCount - 1);

        titleText.gameObject.SetActive(true);
        descriptionText.gameObject.SetActive(true);
        titleText.text = selectedSong.songName;
        descriptionText.text = $"bpm : {selectedSong.bpm}\n{FormatRate(selectedSong)}\n{FormatCombo(selectedSong)}";

        FadeText(instant);
    }

    private void FadeText(bool instant)
    {
        titleFadeTween?.Kill();
        descriptionFadeTween?.Kill();

        if (instant)
        {
            titleText.alpha = 1;
            descriptionText.alpha = 1;
            return;
        }

        titleText.alpha = 0;
        descriptionText.alpha = 0;
        titleFadeTween = titleText.DOFade(1f, 0.25f);
        descriptionFadeTween = descriptionText.DOFade(1f, 0.25f);
    }

    private string FormatRate(SongSo song)
    {
        if (ResultPrefs.HasResult(song))
            return $"Rate: {PlayerPrefs.GetFloat(ResultPrefs.Key(song, "BestAccuracy"), 0f):F2}%";

        string rate = song != null ? song.rate : string.Empty;
        if (string.IsNullOrWhiteSpace(rate))
            return "Rate: -";

        return rate.StartsWith("Rate", StringComparison.OrdinalIgnoreCase) ? rate : $"Rate: {rate}%";
    }

    private string FormatCombo(SongSo song)
    {
        if (ResultPrefs.HasResult(song))
            return $"Combo: {PlayerPrefs.GetInt(ResultPrefs.Key(song, "BestMaxCombo"), 0)}";

        string combo = song != null ? song.combo : string.Empty;
        if (string.IsNullOrWhiteSpace(combo))
            return "Combo: -";

        return combo.StartsWith("Combo", StringComparison.OrdinalIgnoreCase) ? combo : $"Combo: {combo}";
    }
}
