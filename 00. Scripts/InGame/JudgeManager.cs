using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class JudgeManager : MonoBehaviour
{
    private const int LongNoteGimmick = 4;
    private const float PerfectWindow = 0.1f;
    private const float GreatWindow = 0.2f;
    private const float GoodWindow = 0.3f;
    private const float MissWindow = 0.4f;
    private const float ChordTimeTolerance = 0.03f;
    private const float ChordInputCollectWindow = 0.05f;
    
    private int nextJudge;
    private readonly List<int> judgingLongIndices = new();
    private readonly List<float> pendingChordInputTimes = new();
    private readonly Dictionary<int, JudgeType> pendingLongJudgeTypes = new();
    private int pendingChordStartIndex = -1;
    private int perfectCount;
    private int greatCount;
    private int goodCount;
    private int missCount;

    [SerializeField] private JudgeText particles;
    public Material[] materials;

    public static JudgeManager instance;

    public int PerfectCount => perfectCount;
    public int GreatCount => greatCount;
    public int GoodCount => goodCount;
    public int MissCount => missCount;
    public int TotalJudgedCount => perfectCount + greatCount + goodCount + missCount;
    public int MaxCombo => Combo.instance != null ? Combo.instance.MaxCombo : 0;

    public float AccuracyPercent
    {
        get
        {
            if (TotalJudgedCount <= 0) return 0f;

            float score = perfectCount * 1f +
                          greatCount * 0.8f +
                          goodCount * 0.5f;

            return score / TotalJudgedCount * 100f;
        }
    }

    private void Awake()
    {
        if (particles == null)
        {
            enabled = false;
            return;
        }

        if (instance != null && instance != this)
        {
            enabled = false;
            return;
        }

        instance = this;
    }
    
    private void Update()
    {
        if (ShouldSkipGameplayInputFrame())
        {
            ClearPendingChordInputs();
            return;
        }

        UpdateLongJudge();
        AdvancePastMissedNotes();

        if (nextJudge >= NoteManager.instance.noteList.Count) return;
        if (NoteManager.instance.noteList[nextJudge] == null) return;

        int pressedKeyCount = GetPressedKeyCountThisFrame();
        bool keyPressed = pressedKeyCount > 0;
        if (keyPressed) SoundManager.instance.Play("NoteHit");

        if (!NoteManager.instance.noteList[nextJudge].judged)
        {
            if (IsCurrentNoteChord(out int chordNoteCount))
            {
                if (keyPressed)
                    AddChordInputs(NoteManager.instance.CurrentTime, pressedKeyCount);

                TryJudgeChord(chordNoteCount);
            }
            else if (keyPressed)
            {
                ClearPendingChordInputs();
                TryJudge(NoteManager.instance.CurrentTime);
            }

            if (nextJudge >= NoteManager.instance.noteList.Count) return;
        }

        AdvancePastMissedNotes();
    }

    private void AdvancePastMissedNotes()
    {
        while (nextJudge < NoteManager.instance.noteList.Count)
        {
            NoteManager.NoteData note = NoteManager.instance.noteList[nextJudge];
            if (note == null || note.judged)
            {
                nextJudge++;
                continue;
            }

            if (!IsPastMissTiming(note))
                break;

            MissCurrentNote();
        }
    }

    private void TryJudge(float inputTime)
    {
        NoteManager.NoteData firstNote = NoteManager.instance.noteList[nextJudge];
        float chordHitBeat = firstNote.hitBeat;
        float chordBeatTolerance = GetChordBeatTolerance();

        if (!TryGetJudgeType(firstNote, inputTime, out JudgeType chordJudgeType, out float chordJudgeTime)) return;

        while (nextJudge < NoteManager.instance.noteList.Count)
        {
            NoteManager.NoteData note = NoteManager.instance.noteList[nextJudge];
            if (note == null) break;
            if (Mathf.Abs(note.hitBeat - chordHitBeat) > chordBeatTolerance) break;

            ApplyJudge(note, chordJudgeType, chordJudgeTime, nextJudge);
            nextJudge++;
        }
    }

    private void TryJudgeChord(int chordNoteCount)
    {
        NoteManager.NoteData firstNote = NoteManager.instance.noteList[nextJudge];
        float targetHitTime = GetTargetHitTime(firstNote);
        float currentTime = NoteManager.instance.CurrentTime;

        RemoveStaleChordInputs(targetHitTime);
        if (pendingChordInputTimes.Count <= 0) return;

        float bestInputTime = GetBestChordInputTime(targetHitTime);
        float bestJudgeTime = targetHitTime - bestInputTime;
        bool hasEnoughInputs = pendingChordInputTimes.Count >= chordNoteCount;
        bool hasPerfectInput = Mathf.Abs(bestJudgeTime) <= PerfectWindow;
        bool hasLateInput = bestInputTime >= targetHitTime;
        bool shouldJudge = hasEnoughInputs || hasPerfectInput || hasLateInput ||
                           currentTime >= targetHitTime + ChordInputCollectWindow;

        if (!shouldJudge) return;

        ClearPendingChordInputs();
        TryJudge(bestInputTime);
    }

    private bool TryGetJudgeType(NoteManager.NoteData note, float inputTime, out JudgeType judgeType, out float judgeTime)
    {
        judgeTime = GetJudgeTime(note, inputTime);
        float absJudgeTime = Mathf.Abs(judgeTime);
        judgeType = JudgeType.miss;

        if (absJudgeTime <= PerfectWindow)
        {
            judgeType = JudgeType.perfect;
        }
        else if (absJudgeTime <= GreatWindow)
        {
            judgeType = JudgeType.great;
        }
        else if (absJudgeTime <= GoodWindow)
        {
            judgeType = JudgeType.good;
        }
        else if (absJudgeTime <= MissWindow)
        {
            judgeType = JudgeType.miss;
        }
        else
        {
            return false;
        }

        return true;
    }

    private void ApplyJudge(NoteManager.NoteData note, JudgeType judgeType, float judgeTime, int noteIndex)
    {
        ShowJudge(note, judgeType);
        if (judgeType == JudgeType.miss)
            ResetCombo();
        else
            AddCombo();

        RecordJudge(judgeType);

        if (note.noteGimmick == LongNoteGimmick)
        {
            judgingLongIndices.Add(noteIndex);
            pendingLongJudgeTypes[noteIndex] = judgeType;
            return;
        }

        note.judged = true;
    }

    private void UpdateLongJudge()
    {
        if (judgingLongIndices.Count <= 0) return;

        if (!IsAnyKeyHeld())
        {
            for (int i = judgingLongIndices.Count - 1; i >= 0; i--)
            {
                NoteManager.NoteData note = NoteManager.instance.noteList[judgingLongIndices[i]];
                ShowJudge(note, JudgeType.miss);
                ResetCombo();
                ReplaceJudge(GetPendingLongJudgeType(judgingLongIndices[i]), JudgeType.miss);
                note.judged = true;
                pendingLongJudgeTypes.Remove(judgingLongIndices[i]);
                judgingLongIndices.RemoveAt(i);
            }

            return;
        }

        for (int i = judgingLongIndices.Count - 1; i >= 0; i--)
        {
            int noteIndex = judgingLongIndices[i];
            if (noteIndex < 0 || noteIndex >= NoteManager.instance.noteList.Count)
            {
                pendingLongJudgeTypes.Remove(noteIndex);
                judgingLongIndices.RemoveAt(i);
                continue;
            }

            NoteManager.NoteData note = NoteManager.instance.noteList[noteIndex];
            if (NoteManager.instance.CurrentBeat < note.longBeat) continue;

            note.judged = true;
            pendingLongJudgeTypes.Remove(noteIndex);
            judgingLongIndices.RemoveAt(i);
        }
    }

    private float GetJudgeTime(NoteManager.NoteData note, float inputTime)
    {
        return GetTargetHitTime(note) - inputTime;
    }
    

    private bool IsPastMissTiming(NoteManager.NoteData note)
    {
        float missWindowBeat = MissWindow / NoteManager.instance.BeatTime;
        return NoteManager.instance.CurrentBeat >= note.hitBeat + missWindowBeat;
    }

    private void MissCurrentNote()
    {
        ClearPendingChordInputs();

        float chordHitBeat = NoteManager.instance.noteList[nextJudge].hitBeat;
        float chordBeatTolerance = GetChordBeatTolerance();

        while (nextJudge < NoteManager.instance.noteList.Count)
        {
            NoteManager.NoteData note = NoteManager.instance.noteList[nextJudge];
            if (note == null) break;
            if (Mathf.Abs(note.hitBeat - chordHitBeat) > chordBeatTolerance) break;

            ShowJudge(note, JudgeType.miss);
            ResetCombo();
            RecordJudge(JudgeType.miss);
            note.judged = true;
            nextJudge++;
        }
    }

    private float GetChordBeatTolerance()
    {
        return ChordTimeTolerance / NoteManager.instance.BeatTime;
    }

    private bool IsCurrentNoteChord(out int chordNoteCount)
    {
        chordNoteCount = 0;
        if (nextJudge >= NoteManager.instance.noteList.Count) return false;

        float chordHitBeat = NoteManager.instance.noteList[nextJudge].hitBeat;
        float chordBeatTolerance = GetChordBeatTolerance();

        for (int i = nextJudge; i < NoteManager.instance.noteList.Count; i++)
        {
            NoteManager.NoteData note = NoteManager.instance.noteList[i];
            if (note == null) break;
            if (Mathf.Abs(note.hitBeat - chordHitBeat) > chordBeatTolerance) break;

            chordNoteCount++;
        }

        return chordNoteCount > 1;
    }

    private int GetPressedKeyCountThisFrame()
    {
        int pressedKeyCount = 0;
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            foreach (var key in keyboard.allKeys)
            {
                if (key.keyCode == Key.Escape)
                    continue;

                if (key.wasPressedThisFrame)
                    pressedKeyCount++;
            }
        }

        pressedKeyCount += GetPressedMouseButtonCountThisFrame();

        return pressedKeyCount;
    }

    private bool IsAnyKeyHeld()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            foreach (var key in keyboard.allKeys)
            {
                if (key.keyCode == Key.Escape)
                    continue;

                if (key.isPressed)
                    return true;
            }
        }

        return IsAnyMouseButtonPressed();
    }

    private bool ShouldSkipGameplayInputFrame()
    {
        if (InGameSetting.IsOpen)
            return true;

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            return true;

        return false;
    }

    private int GetPressedMouseButtonCountThisFrame()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null)
            return 0;

        int pressedButtonCount = 0;
        if (mouse.leftButton.wasPressedThisFrame) pressedButtonCount++;
        if (mouse.rightButton.wasPressedThisFrame) pressedButtonCount++;
        if (mouse.middleButton.wasPressedThisFrame) pressedButtonCount++;

        return pressedButtonCount;
    }

    private bool IsAnyMouseButtonPressed()
    {
        Mouse mouse = Mouse.current;
        return mouse != null
               && (mouse.leftButton.isPressed
                   || mouse.rightButton.isPressed
                   || mouse.middleButton.isPressed);
    }

    private void AddChordInputs(float inputTime, int pressedKeyCount)
    {
        if (pendingChordStartIndex != nextJudge)
        {
            pendingChordInputTimes.Clear();
            pendingChordStartIndex = nextJudge;
        }

        for (int i = 0; i < pressedKeyCount; i++)
            pendingChordInputTimes.Add(inputTime);
    }

    private void RemoveStaleChordInputs(float targetHitTime)
    {
        for (int i = pendingChordInputTimes.Count - 1; i >= 0; i--)
        {
            if (targetHitTime - pendingChordInputTimes[i] > MissWindow)
                pendingChordInputTimes.RemoveAt(i);
        }

        if (pendingChordInputTimes.Count <= 0)
            pendingChordStartIndex = -1;
    }

    private float GetBestChordInputTime(float targetHitTime)
    {
        float bestInputTime = pendingChordInputTimes[0];
        float bestAbsJudgeTime = Mathf.Abs(targetHitTime - bestInputTime);

        for (int i = 1; i < pendingChordInputTimes.Count; i++)
        {
            float inputTime = pendingChordInputTimes[i];
            float absJudgeTime = Mathf.Abs(targetHitTime - inputTime);
            if (absJudgeTime >= bestAbsJudgeTime) continue;

            bestInputTime = inputTime;
            bestAbsJudgeTime = absJudgeTime;
        }

        return bestInputTime;
    }

    private void ClearPendingChordInputs()
    {
        pendingChordInputTimes.Clear();
        pendingChordStartIndex = -1;
    }

    private float GetTargetHitTime(NoteManager.NoteData note)
    {
        return note.hitBeat * NoteManager.instance.BeatTime;
    }

    private void ShowJudge(NoteManager.NoteData note, JudgeType judgeType)
    {
        bool isBarNote = note.lane >= 4;
        particles.ShowText(note.lane % 4, isBarNote, judgeType);
    }

    private JudgeType GetPendingLongJudgeType(int noteIndex)
    {
        return pendingLongJudgeTypes.TryGetValue(noteIndex, out JudgeType judgeType)
            ? judgeType
            : JudgeType.miss;
    }

    private void RecordJudge(JudgeType judgeType)
    {
        switch (judgeType)
        {
            case JudgeType.perfect:
                perfectCount++;
                break;
            case JudgeType.great:
                greatCount++;
                break;
            case JudgeType.good:
                goodCount++;
                break;
            case JudgeType.miss:
                missCount++;
                break;
        }
    }

    private void RemoveJudge(JudgeType judgeType)
    {
        switch (judgeType)
        {
            case JudgeType.perfect:
                perfectCount = Mathf.Max(0, perfectCount - 1);
                break;
            case JudgeType.great:
                greatCount = Mathf.Max(0, greatCount - 1);
                break;
            case JudgeType.good:
                goodCount = Mathf.Max(0, goodCount - 1);
                break;
            case JudgeType.miss:
                missCount = Mathf.Max(0, missCount - 1);
                break;
        }
    }

    private void ReplaceJudge(JudgeType fromJudgeType, JudgeType toJudgeType)
    {
        RemoveJudge(fromJudgeType);
        RecordJudge(toJudgeType);
    }

    public float GetJudgePercent(JudgeType judgeType)
    {
        if (TotalJudgedCount <= 0) return 0f;

        int count = judgeType switch
        {
            JudgeType.perfect => perfectCount,
            JudgeType.great => greatCount,
            JudgeType.good => goodCount,
            JudgeType.miss => missCount,
            _ => 0
        };

        return count / (float)TotalJudgedCount * 100f;
    }

    public string GetResultSummary()
    {
        return
            $"Accuracy {AccuracyPercent:F2}%\n" +
            $"Max Combo {MaxCombo}\n" +
            $"Perfect {perfectCount} ({GetJudgePercent(JudgeType.perfect):F1}%)\n" +
            $"Great {greatCount} ({GetJudgePercent(JudgeType.great):F1}%)\n" +
            $"Good {goodCount} ({GetJudgePercent(JudgeType.good):F1}%)\n" +
            $"Miss {missCount} ({GetJudgePercent(JudgeType.miss):F1}%)";
    }

    public void FinalizePendingJudges()
    {
        UpdateLongJudge();

        for (int i = judgingLongIndices.Count - 1; i >= 0; i--)
        {
            int noteIndex = judgingLongIndices[i];
            if (noteIndex < 0 || noteIndex >= NoteManager.instance.noteList.Count)
            {
                pendingLongJudgeTypes.Remove(noteIndex);
                judgingLongIndices.RemoveAt(i);
                continue;
            }

            NoteManager.NoteData note = NoteManager.instance.noteList[noteIndex];
            if (!note.judged && NoteManager.instance.CurrentBeat < note.longBeat)
            {
                ShowJudge(note, JudgeType.miss);
                ResetCombo();
                ReplaceJudge(GetPendingLongJudgeType(noteIndex), JudgeType.miss);
            }

            note.judged = true;
            pendingLongJudgeTypes.Remove(noteIndex);
            judgingLongIndices.RemoveAt(i);
        }

        ClearPendingChordInputs();

        for (int i = nextJudge; i < NoteManager.instance.noteList.Count; i++)
        {
            NoteManager.NoteData note = NoteManager.instance.noteList[i];
            if (note == null || note.judged) continue;

            ShowJudge(note, JudgeType.miss);
            ResetCombo();
            RecordJudge(JudgeType.miss);
            note.judged = true;
        }

        nextJudge = NoteManager.instance.noteList.Count;
    }

    public void SaveResult()
    {
        SongSo songSo = GetCurrentSong();
        PlayerPrefs.SetFloat(ResultPrefs.Key(songSo, "LatestAccuracy"), AccuracyPercent);
        PlayerPrefs.SetInt(ResultPrefs.Key(songSo, "LatestMaxCombo"), MaxCombo);
        PlayerPrefs.SetInt(ResultPrefs.Key(songSo, "LatestPerfect"), perfectCount);
        PlayerPrefs.SetInt(ResultPrefs.Key(songSo, "LatestGreat"), greatCount);
        PlayerPrefs.SetInt(ResultPrefs.Key(songSo, "LatestGood"), goodCount);
        PlayerPrefs.SetInt(ResultPrefs.Key(songSo, "LatestMiss"), missCount);
        PlayerPrefs.SetInt(ResultPrefs.Key(songSo, "LatestTotalJudged"), TotalJudgedCount);
        PlayerPrefs.SetFloat(ResultPrefs.Key(songSo, "LatestPerfectPercent"), GetJudgePercent(JudgeType.perfect));
        PlayerPrefs.SetFloat(ResultPrefs.Key(songSo, "LatestGreatPercent"), GetJudgePercent(JudgeType.great));
        PlayerPrefs.SetFloat(ResultPrefs.Key(songSo, "LatestGoodPercent"), GetJudgePercent(JudgeType.good));
        PlayerPrefs.SetFloat(ResultPrefs.Key(songSo, "LatestMissPercent"), GetJudgePercent(JudgeType.miss));

        bool hasBestAccuracy = PlayerPrefs.HasKey(ResultPrefs.Key(songSo, "BestAccuracy"));
        bool hasBestCombo = PlayerPrefs.HasKey(ResultPrefs.Key(songSo, "BestMaxCombo"));
        float bestAccuracy = PlayerPrefs.GetFloat(ResultPrefs.Key(songSo, "BestAccuracy"), 0f);
        int bestCombo = PlayerPrefs.GetInt(ResultPrefs.Key(songSo, "BestMaxCombo"), 0);

        if (!hasBestAccuracy || AccuracyPercent > bestAccuracy)
            PlayerPrefs.SetFloat(ResultPrefs.Key(songSo, "BestAccuracy"), AccuracyPercent);

        if (!hasBestCombo || MaxCombo > bestCombo)
            PlayerPrefs.SetInt(ResultPrefs.Key(songSo, "BestMaxCombo"), MaxCombo);

        PlayerPrefs.Save();
    }

    private SongSo GetCurrentSong()
    {
        if (NoteManager.instance != null && NoteManager.instance.songSo != null)
            return NoteManager.instance.songSo;

        return SoundManager.instance != null ? SoundManager.instance.SongSo : null;
    }

    private void AddCombo()
    {
        if (Combo.instance != null)
            Combo.instance.AddCombo();
    }

    private void ResetCombo()
    {
        if (Combo.instance != null)
            Combo.instance.ResetCombo();
    }
}
