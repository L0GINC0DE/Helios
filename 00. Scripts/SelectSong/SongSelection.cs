public static class SongSelection
{
    public static SongSo CurrentSong { get; private set; }

    public static void Select(SongSo songSo)
    {
        CurrentSong = songSo;
    }
}
