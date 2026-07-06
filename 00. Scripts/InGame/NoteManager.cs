using System;
using System.Collections.Generic;
using UnityEngine;

public class NoteManager : MonoBehaviour
{
    [System.Serializable]
    public class NoteData
    {
        public int lane;
        public float hitBeat;
        public int noteGimmick;
        public bool judged;
        public float longBeat;
    }
    [System.Serializable]
    public class ChartNoteData
    {
        public int lane;
        public float hitBeat;
        public int noteGimmick;
        public float longBeat;
    }
    [System.Serializable]
    public class ChartData
    {
        public ChartNoteData[] notes;
    }
    public static NoteManager instance;
    public GameObject circleNotePrefab;
    public GameObject circleNotePurplePrefab;
    public GameObject circleNoteYellowPrefab;
    public GameObject barNotePrefab;

    public Stack<GameObject> circleNotePool = new Stack<GameObject>();
    public Stack<GameObject> circleNotePurplePool = new Stack<GameObject>();
    public Stack<GameObject> circleNoteYellowPool = new Stack<GameObject>();
    public Stack<GameObject> barNotePool = new Stack<GameObject>();
    public Queue<GameObject> activeNote = new Queue<GameObject>();

    public SongSo songSo;
    [SerializeField] private bool useMenuSelectedSong = true;
    public float BeatTime => 60f / songSo.bpm;
    public float CurrentTime => SoundManager.instance != null ? SoundManager.instance.GetChartTime() : Time.timeSinceLevelLoad;
    public float CurrentBeat => CurrentTime / BeatTime;

    public float currentBeat;
    
    public float songStartBeat;
    
    public int index = 0;
    
    public List<NoteData> noteList = new();
    [SerializeField] private TextAsset chartJson;
    private void Awake()
    {
        instance = this;
        ApplySelectedSong();
        
        CreateNote();
    }

    private void Start()
    {
        if (SoundManager.instance != null)
            songStartBeat = SoundManager.instance.GetStartBeat();

        LoadChart();
    }

    private void LoadChart()
    {
        TextAsset selectedChartJson = songSo != null && songSo.chartJson != null ? songSo.chartJson : chartJson;
        ChartData chartData = JsonUtility.FromJson<ChartData>(selectedChartJson.text);

        noteList.Clear();

        float songOffsetSeconds = songSo != null ? songSo.offset : 0f;
        float playerOffsetSeconds = PlayerPrefs.GetFloat("offset", 0f);
        float totalOffsetBeat = (songOffsetSeconds + playerOffsetSeconds) / BeatTime;

        bool longBeatValuesAreDurations = UsesDurationLongBeat(chartData.notes);

        foreach (ChartNoteData chartNote in chartData.notes)
        {
            float hitBeat = chartNote.hitBeat + songStartBeat + totalOffsetBeat;
            float longBeat = ResolveLongBeat(chartNote, hitBeat, songStartBeat + totalOffsetBeat, longBeatValuesAreDurations);

            noteList.Add(new NoteData()
            {
                lane = chartNote.lane,
                hitBeat = hitBeat,
                noteGimmick = chartNote.noteGimmick,
                judged = false,
                longBeat = longBeat
            });
        }

        noteList.Sort((a, b) =>
        {
            int hitBeatCompare = a.hitBeat.CompareTo(b.hitBeat);
            return hitBeatCompare != 0 ? hitBeatCompare : a.lane.CompareTo(b.lane);
        });
    }

    private void ApplySelectedSong()
    {
        if (useMenuSelectedSong && SongSelection.CurrentSong != null)
            songSo = SongSelection.CurrentSong;
    }

    private bool UsesDurationLongBeat(ChartNoteData[] notes)
    {
        foreach (ChartNoteData note in notes)
        {
            if (note.noteGimmick == 4 && note.longBeat > 0f && note.longBeat <= note.hitBeat)
            {
                return true;
            }
        }

        return false;
    }

    private float ResolveLongBeat(ChartNoteData chartNote, float hitBeat, float beatOffset, bool longBeatValuesAreDurations)
    {
        if (chartNote.noteGimmick != 4) return chartNote.longBeat + beatOffset;

        if (chartNote.longBeat <= 0f) return hitBeat;

        return longBeatValuesAreDurations ? hitBeat + chartNote.longBeat : chartNote.longBeat + beatOffset;
    }

    private void Update()
    {
        currentBeat = CurrentBeat;
    }


    private void CreateNote()
    {
        for (int i = 1; i <= 100; i++)
        {
            CreatePooledNote(circleNotePrefab, circleNotePool);
            CreatePooledNote(circleNotePurplePrefab != null ? circleNotePurplePrefab : circleNotePrefab, circleNotePurplePool);
            CreatePooledNote(circleNoteYellowPrefab != null ? circleNoteYellowPrefab : circleNotePrefab, circleNoteYellowPool);
            CreatePooledNote(barNotePrefab, barNotePool);
        }
    }

    private void CreatePooledNote(GameObject prefab, Stack<GameObject> pool)
    {
        GameObject note = Instantiate(prefab);
        pool.Push(note);
        note.SetActive(false);
    }

    public GameObject GetCircleNote(int noteGimmick)
    {
        Stack<GameObject> pool = GetCircleNotePool(noteGimmick);
        if (pool.Count <= 0) return null;

        GameObject note = pool.Pop();
        activeNote.Enqueue(note);

        return note;
    }

    public void ReturnCircleNote(GameObject note, int noteGimmick)
    {
        GetCircleNotePool(noteGimmick).Push(note);
    }

    public GameObject GetBarNote()
    {
        if (barNotePool.Count <= 0) return null;

        GameObject note = barNotePool.Pop();
        activeNote.Enqueue(note);

        return note;
    }

    private Stack<GameObject> GetCircleNotePool(int noteGimmick)
    {
        switch (noteGimmick)
        {
            case 1:
                return circleNotePurplePool;
            case 2:
                return circleNoteYellowPool;
            default:
                return circleNotePool;
        }
    }
}
