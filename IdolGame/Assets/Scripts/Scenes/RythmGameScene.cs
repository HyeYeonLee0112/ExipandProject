using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.VisualScripting;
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
    float requiredTiming = 2.5f; //노트가 바에 도착하는데 걸리는 시간
    float Velocity = 1f;
    List<NoteData> notes;
    String songName;

    bool isPlaying = false;

    #region 개발 편의를 위한 곡 선정 세팅
    public bool Test = true;
    public Songs DevSong = Songs.내꺼야;
    public enum Songs
    {
        내꺼야,
        으르렁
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
        delta += Time.deltaTime;
        NoteData note = notes[numsOfNote];

        if(note == null)
        {
            isPlaying = false;
            return;
        }

        if (delta + requiredTiming >= note.time)
        {
            Debug.Log($"노트 {numsOfNote}");

            GameObject go_Note = Managers.Resource.Instantiate("Notes");
            go_Note.transform.SetParent(noteContainer.transform);
            go_Note.transform.position = new Vector2(Pos[note.lane].x, noteContainer.transform.position.y);

            ++numsOfNote;
        }


    }

    public override void Clear()
    {
        // 리듬게임 클리어 시 호출
        Managers.Sound.StopBGM();

        Destroy(this); 
    }
 
    
}
