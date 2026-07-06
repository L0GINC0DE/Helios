using UnityEngine;

public class Note : MonoBehaviour
{
    private Rigidbody2D rb;
    private float timer;
    
    
    private float firstMoveDistance = 3.1f;
    private float secondMoveDistance = 1.5f;
    
    public Vector3 middlePosition;
    public Vector3 goBackPos;

    public Transform circleJudgePos;
    public Transform[] barJudgePos;

    private int index = 0;
    private bool isBarNote;
    
    public Vector3 spawnPosition;
    
    private bool initialized = false;
    private bool longNoteArrived = false;
    private float longNoteTimer;

    private enum NoteGimmick1
    {
        Spawn,
        Stop,
        Arrive
    }

    private enum NoteGimmick2
    {
        Spawn,
        Stop,
        GoBack,
        StopArrive,
        Arrive
    }
    
    private NoteGimmick1 noteGimmick1;
    private NoteGimmick2 noteGimmick2;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Init(Transform circleJudge,Transform[] barJudge, int noteIndex)
    {
        circleJudgePos = circleJudge;
        barJudgePos = barJudge;
        index = noteIndex;
        isBarNote = NoteManager.instance.noteList[index].lane >= 4;
    }

    private void OnEnable()
    {
        if (NoteManager.instance.noteList[index].lane <= 3)
        {
            initialized = false;
            timer = 0f;
            noteGimmick1 = NoteGimmick1.Spawn;
            noteGimmick2 = NoteGimmick2.Spawn;
            if (circleJudgePos == null) return;
            Vector2 dir = GetCircleDirection();

            float rotZ = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, rotZ);
        }
        else if (NoteManager.instance.noteList[index].lane >= 4)
        {
            initialized = false;
            longNoteArrived = false;
            longNoteTimer = 0f;
            timer = 0f;

            TailSizer tailScript = GetComponentInChildren<TailSizer>();
            if (tailScript != null)
            {
                tailScript.Size(0f);
            }

            if (barJudgePos == null) return;
            Vector2 dir = GetBarDirection();

            float rotZ = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, rotZ);
        }

    }

    private void FixedUpdate()
    {
        switch (NoteManager.instance.noteList[index].noteGimmick)
        {
            case 0:
                Gimmick0Note();
                break;
            case 1:
                Gimmick1Note();
                break;
            case 2:
                Gimmick2Note();
                break;
            case 3:
                Gimmick3Note();
                break;
            case 4:
                Gimmick4Note();
                break;
        }
    }

    #region 노트 기믹

    private void Gimmick0Note()
    {
        if (!initialized)
        {
            spawnPosition = transform.position;
            initialized = true;
        }
        
        timer += Time.fixedDeltaTime;
        float beat = NoteManager.instance.BeatTime;
        float arriveBeat = 4f * beat;
        float t  = Mathf.Clamp01(timer / arriveBeat);
        Vector3 judgePos = circleJudgePos.position;
        
        if (t < 1f)
        {
            rb.MovePosition(Vector3.Lerp(spawnPosition, judgePos, t));
            return;
        }

        rb.MovePosition(judgePos);
        ReturnToPool();
    }
    
    private void Gimmick1Note()
    {
        if (!initialized)
        {
            spawnPosition = transform.position;
            middlePosition = spawnPosition + GetCircleDirection() * firstMoveDistance;
            initialized = true;
        }

        timer += Time.fixedDeltaTime;

        float beat = NoteManager.instance.BeatTime;
        float t = Mathf.Clamp01(timer / beat);
        float easedT = 1f - Mathf.Pow(1f - t, 3f);

        switch (noteGimmick1)
        {
            case NoteGimmick1.Spawn:
            {
                rb.MovePosition(Vector3.Lerp(spawnPosition, middlePosition, easedT));

                if (t >= 1f)
                {
                    timer = 0f;
                    noteGimmick1 = NoteGimmick1.Stop;
                }

                break;
            }

            case NoteGimmick1.Stop:
            {
                rb.MovePosition(middlePosition);
                
                if (timer >= beat * 2f)
                {
                    timer = 0f;
                    noteGimmick1 = NoteGimmick1.Arrive;
                }

                break;
            }

            case NoteGimmick1.Arrive:
            {
                rb.MovePosition(Vector2.Lerp(
                    middlePosition,
                    circleJudgePos.position,
                    easedT
                ));

                if (t >= 1f)
                {
                    ReturnToPool();
                }

                break;
            }
        }
    }

    private void Gimmick2Note()
    {
        if (!initialized)
        {
            spawnPosition = transform.position;
            middlePosition = spawnPosition + GetCircleDirection() * firstMoveDistance;
            initialized = true;
        }
        
        timer += Time.fixedDeltaTime;
        float beat = NoteManager.instance.BeatTime;
        float t  = Mathf.Clamp01(timer / beat);
        float easedT = 1f - Mathf.Pow(1f - t, 3f);
        goBackPos = middlePosition + GetCircleDirection() * -secondMoveDistance;
        
        switch (noteGimmick2)
        {
            case NoteGimmick2.Spawn:

                rb.MovePosition(Vector3.Lerp(spawnPosition, middlePosition, easedT));

                if (t >= 1f)
                {
                    timer = 0f;
                    noteGimmick2 = NoteGimmick2.Stop;
                }

                break;
            
            case NoteGimmick2.Stop:
                if (t >= 1f)
                {
                    timer = 0f;
                    noteGimmick2 = NoteGimmick2.GoBack;
                }
                break;
            
            case NoteGimmick2.GoBack:
                rb.MovePosition(Vector3.Lerp(middlePosition, goBackPos, 1f - Mathf.Pow(1f - t, 3f)));
                
                if (t >= 1f)
                {
                    timer = 0f;
                    noteGimmick2 = NoteGimmick2.Arrive;
                }
                break;
            
            case NoteGimmick2.Arrive:
                float arriveBeat = 1f * beat;
                float a = Mathf.Clamp01(timer / arriveBeat);
                float easedA = 1f - Mathf.Pow(1f - a, 3f);

                Vector2 targetPos = Vector2.Lerp(
                    goBackPos,
                    circleJudgePos.position,
                    easedA
                );

                rb.MovePosition(targetPos);

                if (a >= 1f)
                {
                    ReturnToPool();
                }
                break;
        }
    }

    private void Gimmick3Note()
    {
        if (!initialized)
        {
            spawnPosition = transform.position;
            initialized = true;
        }
        
        timer += Time.fixedDeltaTime;
        float beat = NoteManager.instance.BeatTime;
        float arriveBeat = 4f * beat;
        float t  = Mathf.Clamp01(timer / arriveBeat);
        Vector3 judgePos = barJudgePos[NoteManager.instance.noteList[index].lane % 4].position;
        BarJudge.instance.FadeInBarJudge(NoteManager.instance.noteList[index].lane % 4);
        
        if (t < 1f)
        {
            rb.MovePosition(Vector3.Lerp(spawnPosition, judgePos, t));
            return;
        }

        rb.MovePosition(judgePos);
        
        if (NoteManager.instance.currentBeat < NoteManager.instance.noteList[index].longBeat) return;
        
        BarJudge.instance.FadeOutBarJudge(NoteManager.instance.noteList[index].lane % 4);
        ReturnToPool();
    }
    
    private void Gimmick4Note()
    {
        if (!initialized)
        {
            spawnPosition = transform.position;
            initialized = true;
        }
        
        TailSizer tailScript = GetComponentInChildren<TailSizer>();
        
        float durationBeat = NoteManager.instance.noteList[index].longBeat -
                             NoteManager.instance.noteList[index].hitBeat;
        
        float distance = Vector3.Distance(spawnPosition,
            barJudgePos[NoteManager.instance.noteList[index].lane % 4].position);
        timer += Time.fixedDeltaTime;
        float beat = NoteManager.instance.BeatTime;
        float fallBeat = 4f;
        float arriveTime = fallBeat * beat;
        float holdTime = Mathf.Max(0f, durationBeat * beat);
        float longNoteLength = distance * (durationBeat / fallBeat);
        float t  = Mathf.Clamp01(timer / arriveTime);
        Vector3 judgePos = barJudgePos[NoteManager.instance.noteList[index].lane % 4].position;
        BarJudge.instance.FadeInBarJudge(NoteManager.instance.noteList[index].lane % 4);
        
        if (!longNoteArrived)
        {
            tailScript.Size(longNoteLength);
            rb.MovePosition(Vector3.Lerp(spawnPosition, judgePos, t));

            if (t < 1f) return;

            longNoteArrived = true;
            longNoteTimer = 0f;
        }

        rb.MovePosition(judgePos);
        longNoteTimer += Time.fixedDeltaTime;

        float elapsedHoldBeat = longNoteTimer / beat;
        float remainingBeat = Mathf.Max(0f, durationBeat - elapsedHoldBeat);
        float remainingLength = distance * (remainingBeat / fallBeat);
        tailScript.Size(remainingLength);
        
        if (longNoteTimer < holdTime) return;

        BarJudge.instance.FadeOutBarJudge(NoteManager.instance.noteList[index].lane % 4);
        ReturnToPool();
    }
    
    #endregion


    
    //------------------------------------------------------------------------------------------------------------------
    #region 자잘한 메서드들

    private void OnDisable()
    {
        rb.linearVelocity = Vector2.zero;
    }

    private void ReturnToPool()
    {
        gameObject.SetActive(false);

        if (isBarNote)
            NoteManager.instance.barNotePool.Push(gameObject);
        else
            NoteManager.instance.ReturnCircleNote(gameObject, NoteManager.instance.noteList[index].noteGimmick);
    }

    private Vector3 GetCircleDirection()
    {
        return (circleJudgePos.position - transform.position).normalized;;
    }
    
    private Vector3 GetBarDirection() 
    {
        return (barJudgePos[NoteManager.instance.noteList[index].lane % barJudgePos.Length].position - transform.position).normalized;;
    }
    

    #endregion 
    //------------------------------------------------------------------------------------------------------------------
    
}
