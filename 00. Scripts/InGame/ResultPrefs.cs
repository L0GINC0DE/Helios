using UnityEngine;

public static class ResultPrefs
{
    private const string Prefix = "Result";

    public static string GetSongKey(SongSo songSo)
    {
        if (songSo == null)
            return "UnknownSong";

        string songName = string.IsNullOrWhiteSpace(songSo.songName)
            ? songSo.songEnum.ToString()
            : songSo.songName;

        return songName.Replace(" ", "_");
    }

    public static string Key(SongSo songSo, string statName)
    {
        return $"{Prefix}.{GetSongKey(songSo)}.{statName}";
    }

    public static bool HasResult(SongSo songSo)
    {
        return PlayerPrefs.HasKey(Key(songSo, "BestAccuracy"));
    }
}
