using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RythmGameScene : BaseScene
{
    Vector2[] Pos = new Vector2[4];
    GameObject noteContainer;

    enum KeyBoard
    {
        S,
        D,
        J,
        K
    }
    int numsOfNote = 0; 

    float delta = 0; //리듬게임 판정용 시간 데이터
    float requiredTiming = 1.5f; //노트가 바에 도착하는데 걸리는 시간

    List<NoteData> notes;
    String songName;

    bool isPlaying = false;

    public static Action QuitAction;

    #region 개발 편의를 위한 곡 선정 세팅
    //인스펙터 곡 선정 가능
    public static bool Test = true;
    public Songs DevSong = Songs.내꺼야;
    public enum Songs
    {
        내꺼야,
        세븐신스 //임시
    }
    #endregion

    protected override bool Init()
    {
        if (!base.Init())
            return false;

        SceneType = Define.Scene.RythmGameScene;

        Debug.Log("RythmGameScene 초기화--------------------------------------------------");

        //곡선정
        //1. 개발 모드 or 2.경연곡 선정 안되어 있는 경우=> 직접 고르기
        if(Test == true || String.IsNullOrEmpty(Managers.Game.SongName) )
            songName =  DevSong.ToString();
        else
            songName = Managers.Game.SongName;

        //입력 처리
        Managers.Input.KeyAction -= OnRhythmKeyInput;
        Managers.Input.KeyAction += OnRhythmKeyInput;

        QuitAction -= Clear;
        QuitAction += Clear;

        //로드
        StartCoroutine(CoWaitLoad());

        return true;
    }

    void Update()
    {
        Play();
    }

    IEnumerator CoWaitLoad()
    {
        //데이터 로드true 될때까지 대기
        while (Managers.Data.Loaded() == false)
            yield return null;

        Managers.UI.CloseAllPopupUI();
        Managers.UI.CloseSceneUI();
        Managers.UI.ShowSceneUI<UI_RythmGameScene>();

        #region 리듬 노트 로드

        RhythmChartData songData = Managers.Data.LoadSongNoteData(songName);
        notes = new List<NoteData>(songData.notes);
        #endregion

        yield return new WaitForSeconds(0.2f);

        Reset();
        PlaySong();

        yield break;
    }

    IEnumerator CoGameEnd()
    {
        yield return new WaitForSeconds(5f);

        Managers.Sound.StopBGM();

        Destroy(this);
        Managers.Game.RoutineExcute();
    }

    private void Reset()
    {
        string[] names = Enum.GetNames(typeof(KeyBoard));
        for(int i = 0; i < Pos.Length; i++)
            Pos[i] = GameObject.Find($"{names[i]}").transform.position;
        noteContainer = GameObject.Find("Notes");


        //데이터 리셋
        numsOfNote = 0;
        delta = 0;
        isPlaying = true;
    }

    private void PlaySong()
    {
        string path = $"Song/{songName}";
        bool success = Managers.Sound.Play(path, Define.Sound.Bgm);
        if (!success)
        {
            Debug.LogWarning($"곡 오디오클립이 없어서 기본곡(내꺼야)로 대체합니다.");
            Managers.Sound.Play($"Song/내꺼야", Define.Sound.Bgm);
        }


    }

    private void Play()
    {
        //종료 조건 체크
        if (notes.Count <= numsOfNote)
        {
            isPlaying = false;
            QuitAction.Invoke();


            return;
        }

        //정지 조건 체크
        if (isPlaying == false)
            return;

        delta += Time.deltaTime;
        NoteData note = notes[numsOfNote];



        //노트 생성
        if (delta + requiredTiming >= note.time)
        {
            Debug.Log($"노트 {numsOfNote}");
            GameObject go_Note = Managers.Resource.Instantiate("Notes");
            go_Note.transform.SetParent(noteContainer.transform);
            go_Note.transform.position = new Vector2(Pos[note.lane].x, noteContainer.transform.position.y);

            //notesQueue[note.lane].Enqueue(go_Note.GetComponent<NoteController>());
            ++numsOfNote;
        }


    }

    private void OnRhythmKeyInput()
    {
        // SDJK 키 입력 처리
        if (Input.GetKeyDown(KeyCode.S))
        {
            HandleNoteHit(0);  // 첫 번째 레인
        }
        else if (Input.GetKeyDown(KeyCode.D))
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
            if(isPlaying == false) 
                isPlaying = true;
            else
                isPlaying = false;
            
            //음악 재생 토글 기능 추가해야 함
            //Managers.Sound.
        }
    }

    private void HandleNoteHit(int lane)
    {
        Debug.Log($"레인 {lane} 노트 히트!");
        // 노트 판정 로직

       // if( lane == noteContainer[] )
    }
    
    
    public override void Clear()
    {

        //리듬 게임 종료
        Managers.Sound.StopBGM();
        Destroy(this);
        Managers.Game.RoutineExcute();

        //등록한 이벤트들 구독 해제
        Managers.Input.KeyAction -= OnRhythmKeyInput;
        QuitAction -= Clear;

    }


}
