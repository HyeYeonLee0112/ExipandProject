using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameScene : BaseScene
{
    #region 리듬게임씬 관련 필드
    Vector2[] Pos = new Vector2[Define.numsOfComboType]; //라인 별 노트 생성 위치 저장 
    GameObject noteContainer; //노트 모음(하이어라키 상 구조 정리용)
    GameObject judgmentBar; //판정선 게임 오브젝트

    List<NoteData> notes; //노트 생성을 위한 리듬 노트 데이터
    public static Queue<NoteController>[] noteQ; //리듬 판정을 위한 노트 관리용 큐

    public bool didInitalize = false; //리듬게임 시작(로딩)이 완료되었는지
    bool didFinalize = false; //리듬게임 끝날 때, 종료effect 처리를 했는지
    bool isEnd = false; //리듬게임 끝났는지

    public int preComboType = -1; //이전 콤보 유형
    public int numsOfCombo = 1; // 연속 콤보 누적

    public static int[] comboArr = new int[Define.numsOfComboType];//점수 데이터 저장 
    static int score;
    static public int Score
    {
        get { return score; }
        set { score = value; }
    }


    enum KeyBoard
    {
        D,
        F,
        J,
        K
    }

    float endTime = 0; //리듬게임 종료시간
    static float time = 0; //리듬게임 판정용 시간 데이터
    public static float GameTime
    {
        get { return time; }
    }
    float noteSpeed = 6f; //노트 이동 속도 (NoteController와 동일)
    float requiredTiming = 1.425f; //노트가 바에 도착하는데 걸리는 시간 (한 번만 계산)

    static int songID = 0;
    static String songName;
    static public String SongName
    {
        get {

            //테스트 모드
            if (Managers.Instance.리듬게임_테스트 == true)
                songName = Enum.GetName(typeof(Define.Songs), Managers.Instance.테스트곡);

            songName = Enum.GetNames(typeof(Define.Songs))[songID];

            return songName; }
        set { songName = value; }
    }

    static SongData song;
    public static SongData Song
    {
        get
        {
            Managers.Data.Songs.TryGetValue(songID , out song);
            return song;
        }
    }

    bool isPlaying = false;
    int numsOfNote = 0;  //현재 노트 개수

    public static Action<int> MissNoteAction; //노트 입력 놓친 경우 처리, 매개변수: lane

    public static Action RythmInitAction; //리듬 게임 시작(초기화) 처리
    public static Action QuitAction; //리듬 게임 종료 처리

    #endregion

    protected override bool Init()
    {
        if(!base.Init())
            return false;

        StartCoroutine(CoWaitLoad());

        RythmInitAction -= RythmGameReset;
        RythmInitAction += RythmGameReset;

        if (Managers.Instance.리듬게임_테스트 == true)
        {
            isEnd = false;
            RythmInitAction.Invoke();

            return true;
        }

        return true;
    }

    private void Update()
    {
        if ( Managers.Instance.리듬게임_테스트 != true &&
            (Managers.Game.Routine != (int)Define.Routine.RythmGame 
            && isEnd == true) )
            return;

        //로드 끝날때까지 대기
        while (didInitalize == false)
            return;

        //리듬게임 플레이
        PlayRythmGame();
    }

    IEnumerator CoWaitLoad()
    {
        //데이터 로드true 될때까지 대기
        while (Managers.Data.Loaded() == false)
            yield return null;

        //UI: 시작 화면
        Managers.UI.CloseAllPopupUI();

        if (Managers.Instance.리듬게임_테스트 == true)
        {
            isEnd = false;

            yield break;
        }

        if ( Managers.Game.didStart == false 
            && Managers.Instance.인트로_스킵 == false  )
        {
            //Managers.UI.ShowSceneUI<UI_TitleScene>();
            Managers.Game.didStart = true;
        }
        else
            Managers.UI.ShowSceneUI<UI_Home>();

        yield return new WaitForSeconds(0.5f);
    }

    #region 리듬게임용 함수

    void RythmGameReset()
    {
        StartCoroutine(CoRythmGameLoad());

    }

    IEnumerator CoRythmGameLoad()
    {
        Debug.Log("리듬게임RythmGameReset--------------------------------------------");

        Managers.UI.ShowSceneUI<UI_Loading>();

        Managers.Input.KeyAction -= OnRhythmKeyInput;
        Managers.Input.KeyAction += OnRhythmKeyInput;

        QuitAction -= RhthmGameEnd;
        QuitAction += RhthmGameEnd;

        MissNoteAction -= MissNote;
        MissNoteAction += MissNote;

        //데이터 로드true 될때까지 대기
        while (Managers.Data.Loaded() == false)
            yield return null;

        Managers.UI.CloseSceneUI();
        Managers.UI.ShowSceneUI<UI_RythmGameScene>();


        noteQ = new Queue<NoteController>[4];
        for (int i = 0; i < noteQ.Length; i++)
            noteQ[i] = new Queue<NoteController>();

        #region 플레이할 노래의 리듬 노트 데이터 로드
        RhythmChartData songData = Managers.Data.LoadSongNoteData(SongName);
        if (songData != null && songData.notes != null)
        {
            notes = new List<NoteData>(songData.notes);
            Debug.Log($"노트 로드 완료: {songData.notes.Length}개");
            endTime = notes[notes.Count - 1].time;
        }
        else
        {
            Debug.LogWarning($"노트 데이터 로드 실패: {songName}");
            notes = new List<NoteData>();
        }
        #endregion

        #region 게임 오브젝트 찾기
        //1. 노트 컨테이너 & 판정선 찾기
        while (judgmentBar == null || noteContainer == null)
        {
            noteContainer = GameObject.Find("Notes"); //노트 컨테이너를 담당하는 오브젝트 찾기
            judgmentBar = GameObject.Find("JudgeBar"); // 판정선 게임 오브젝트 찾기

            yield return null;
        }

        //sdjk위치
        string[] names = Enum.GetNames(typeof(KeyBoard));
        for (int i = 0; i < Pos.Length; i++)
        {
            GameObject go = GameObject.Find($"{names[i]}");
            Pos[i] = go.transform.position;
        }

/*        // 노트 생성 위치에서 판정선까지의 거리 계산
        if (noteContainer != null && judgmentBar != null)
        {
            float noteSpawnY = noteContainer.transform.position.y;
            float judgmentLineY = judgmentBar.transform.position.y;
            float distanceToJudgment = noteSpawnY - judgmentLineY;
            requiredTiming = distanceToJudgment / noteSpeed;
            Debug.Log($"노트 이동 거리: {distanceToJudgment:F2}, 계산된 소요시간: {requiredTiming:F2}초, 판정선 Y: {judgmentLineY:F2}");
            
            // 실제 측정값으로 조정 (로그에서 확인된 실제 소요시간)
            requiredTiming = 1.34f; // 실제 측정된 값으로 설정
            Debug.Log($"조정된 requiredTiming: {requiredTiming:F2}초");
        }
        else
        {
            Debug.LogError("노트 컨테이너 또는 판정선을 찾을 수 없습니다!");
            requiredTiming = 1.5f; // 기본값 설정
        }*/
        #endregion

        #region 개발 모드 시 개발 모드 적용
        if (Managers.Instance.리듬게임_테스트 == true)
        {

            //1. 리듬게임 모드
            Managers.Game.Routine = (int)Define.Routine.RythmGame;
            //2. 경연곡 직접 고르기
            songName = Managers.Instance.테스트곡.ToString();

        }
        else
            songName = Managers.Game.SongName;

        #endregion

        #region 데이터 초기화
        numsOfNote = 0;
        time = 0; //플레이타임
        isPlaying = true; //정지 여부
        didFinalize = false; //종료처리 여부
        isEnd = false; //게임 종료인지 
        #endregion
        
        //노래 재생
        PlaySong();

        didInitalize = true;

        yield break;
    }


    IEnumerator CoRythmGameEnd()
    {
        float delaytime = 1f;

        Managers.Sound.StopBGM(delaytime);

        yield return new WaitForSeconds(delaytime);

        //이 경연무대로 얻은 베네핏 적립
        Managers.Game.Benefit += (int) Managers.Game.CalculateBenefit();

        Managers.UI.CloseSceneUI();
        Managers.UI.ShowSceneUI<UI_RGResult>();

}

    void PlaySong()
    {
        string path = $"Song/{songName}";
        bool success = Managers.Sound.Play(path, Define.Sound.Bgm);
        if (!success)
        {
            Debug.LogWarning($"곡 오디오클립이 없어서 기본곡(내꺼야)로 대체합니다.");
            Managers.Sound.Play($"Song/내꺼야", Define.Sound.Bgm);
        }

        Debug.Log($"{songName} 재생: {success}");


    }

    void PlayRythmGame()
    {
        #region 플레이 여집합 조건
        //종료 조건 체크
        if(time >= endTime)
            RhthmGameEnd();

        // 정지 조건
        if(isPlaying == false)
            return;

        #endregion

        time += Time.deltaTime;

        // 모든 노트가 생성되었으면 더 이상 진행하지 않음
        if (numsOfNote >= notes.Count)
            return;

        NoteData note = notes[numsOfNote];

        if (time >= note.time - requiredTiming)
        {
            //1. 노트 생성
            GameObject go_Note = Managers.Resource.Instantiate("Notes");
            go_Note.transform.position = new Vector2(Pos[note.lane].x, noteContainer.transform.position.y);
            go_Note.transform.SetParent(noteContainer.transform);

            //2. 컴포넌트 추출 후 큐에 넣기
            NoteController nc = go_Note.GetComponent<NoteController>();
            noteQ[note.lane].Enqueue(nc);

            //3. 컴포넌트에 접근해, 노트 기본 설정 세팅
            nc.lane = note.lane;
            nc.JudgmentTime = note.time;
            nc.speed = noteSpeed;

            //노트 개수 집계 & 다음 노트
            ++numsOfNote;
        }



    }

    //키 입력했을 때 처리
    void OnRhythmKeyInput()
    {
        // FDJK 키 입력 처리
        if (Input.GetKeyDown(KeyCode.D))
        {
            HandleNoteHit(0);  // 첫 번째 레인
        }
        else if (Input.GetKeyDown(KeyCode.F))
        {
            HandleNoteHit(1);  // 두 번째 레인
        }
        else if (Input.GetKeyDown(KeyCode.J))
        {
            HandleNoteHit(2);  // 세 번째 레인
        }
        else if (Input.GetKeyDown(KeyCode.K))
        {
            HandleNoteHit(3);  // 네 번째 레인
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            //정지 여부 토글 기능
            if (isPlaying == false)
                isPlaying = true;
            else
                isPlaying = false;


        }
    }

    //노트를 hit했을때, 실행되는 함수 (매개변수 lane )
    void HandleNoteHit(int lane)
    {
        //Debug.Log($"레인 {lane} 노트 히트!");

        //1. 큐에서 노트 컨트롤러 추출
        NoteController nc;
        if (noteQ[lane].TryPeek(out nc) == false)
            return;

        //2. 노트 활성화 판정
        if (nc.isInJudgmentZone == false)
            return;

        //3.1. 리듬 점수 판정
        float diff = Math.Abs(nc.JudgmentTime - time);
        //Debug.Log($"원래 시간 {nc.JudgmentTime}, 오차: {diff} ");

        int curComboType;
        if (diff < Managers.Data.Valance.PerfectDiff)
            curComboType = (int)Define.ComboType.Perfect;
        else if (diff < Managers.Data.Valance.GoodDiff)
            curComboType = (int)Define.ComboType.Good;
        else
            curComboType = (int)Define.ComboType.Bad;

        ++comboArr[curComboType];
        Score += Managers.Data.Valance.ComboScore[curComboType];

        //3.2. 연속 콤보
        JudgeCombo(curComboType);

        //4. UI갱신
        UI_RythmGameScene.UpdateScoreAction.Invoke(curComboType, numsOfCombo);

        // 노트를 큐에서 제거하고 삭제 (Perfect/Good 판정)
        noteQ[lane].Dequeue();
        nc.isRemovedFromQueue = true; // 플래그 설정
        Destroy(nc.gameObject);

        

    }

    void MissNote(int lane)
    {
        NoteController nc = noteQ[lane].Dequeue();
        Destroy(nc.gameObject, 0.2f);
        nc.isRemovedFromQueue = true; // 플래그 설정

        //Miss판정 집계
        ++comboArr[(int)Define.ComboType.Miss];

        JudgeCombo((int)Define.ComboType.Miss);

        // UI가 존재할 때만 점수 업데이트 호출
        UI_RythmGameScene.UpdateScoreAction.Invoke((int)Define.ComboType.Miss, numsOfCombo);

    }

    void JudgeCombo(int curComboType)
    {
        if (curComboType == preComboType)
            ++numsOfCombo;
        else
        {
            numsOfCombo = 1;
            preComboType = curComboType;
        }
    }

    void RhthmGameEnd()
    {
        Debug.Log("리듬게임 종료 시도");

        //중복 실행 방지(코루틴 때문에)
        if (didFinalize == true) 
            return;
        didFinalize = true;

        Debug.Log("리듬게임 종료");
        isEnd = true;
        didInitalize = false;
        isPlaying = false;

        // 모든 노트 즉시 파괴
        if (noteContainer != null)
        {
            NoteController[] allNotes = noteContainer.GetComponentsInChildren<NoteController>();
            foreach (NoteController note in allNotes)
            {
                if (note != null)
                    DestroyImmediate(note.gameObject);
            }
        }

        // 모든 큐 비우기
        for (int i = 0; i < noteQ.Length; i++)
        {
            if (noteQ[i] != null)
                noteQ[i].Clear();
        }

        //등록한 이벤트들 구독 해제
        Managers.Input.KeyAction -= OnRhythmKeyInput;
        MissNoteAction -= MissNote;
        UI_RythmGameScene.UpdateScoreAction = null;

        StartCoroutine(CoRythmGameEnd());


    }


    #endregion

    public override void Clear()
    {
        //종료됐을 때 날라가는 부분
        Debug.Log("GameScene Clear!");

        Destroy(this);
    }


}
