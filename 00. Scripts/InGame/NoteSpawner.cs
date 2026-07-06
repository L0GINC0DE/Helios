using UnityEngine;

public class NoteSpawner : MonoBehaviour
{
    private int index = 0;

    public Transform[] judgeLine;
    public Transform[] spawnPosition;

    [SerializeField] private float fallBeat = 4f;
    [SerializeField] private TutorialPresenter tutorialPresenter;
    [SerializeField] private float tutorialPopupDelayBeat = 0.2f;
    private Transform[] barJudgeLine;

    private void Awake()
    {
        if (tutorialPresenter == null)
            tutorialPresenter = FindFirstObjectByType<TutorialPresenter>();

        CacheBarJudgeLine();
    }
    
    void Update()
    {
        if (NoteManager.instance == null) return;

        float currentBeat = NoteManager.instance.CurrentBeat;
        while (index < NoteManager.instance.noteList.Count &&
               NoteManager.instance.noteList[index].hitBeat - fallBeat <= currentBeat)
        {
            if (!SpawnNote(index))
            {
                break;
            }

            index++;
            NoteManager.instance.index = index;
        }
    }

    private bool SpawnNote(int noteIndex)
    {
        NoteManager.NoteData noteData = NoteManager.instance.noteList[noteIndex];
        int lane = noteData.lane;

        if (lane < 0 || lane >= spawnPosition.Length || spawnPosition[lane] == null)
        {
            Debug.LogWarning($"Invalid note lane {lane} at note index {noteIndex}.");
            return true;
        }

        bool isCircleNote = lane <= 3;
        GameObject note = isCircleNote ? NoteManager.instance.GetCircleNote(noteData.noteGimmick) : NoteManager.instance.GetBarNote();
        if (note == null) return false;

        Note noteScr = note.GetComponent<Note>();
        if (noteScr == null)
        {
            Debug.LogWarning($"Note prefab is missing Note component at note index {noteIndex}.");
            return true;
        }

        noteScr.Init(judgeLine[0], barJudgeLine, noteIndex);
        note.transform.position = spawnPosition[lane].position;
        note.SetActive(true);
        tutorialPresenter?.ScheduleGimmickTutorial(noteData.noteGimmick, tutorialPopupDelayBeat);

        return true;
    }

    private void CacheBarJudgeLine()
    {
        int barJudgeCount = Mathf.Max(0, judgeLine.Length - 1);
        barJudgeLine = new Transform[barJudgeCount];
        for (int i = 0; i < barJudgeCount; i++)
        {
            barJudgeLine[i] = judgeLine[i + 1];
        }
    }
}
