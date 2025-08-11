using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RythmGameScene : BaseScene
{

    Vector2[] Pos = new Vector2[4];
    enum KeyBoard
    {
        S,
        D,
        J,
        K
    }
    float Velocity = 1f;
    List<NoteData> notes;

    protected override bool Init()
    {
        if (!base.Init())
            return false;

        SceneType = Define.Scene.RythmGameScene;

        Debug.Log("RythmGameScene 초기화--------------------------------------------------");
        StartCoroutine(CoWaitLoad());
        Play();

        return true;
    }

    IEnumerator CoWaitLoad()
    {
        //데이터 로드true 될때까지 대기
        while (Managers.Data.Loaded() == false)
            yield return null;

        Managers.UI.CloseAllPopupUI();
        Managers.UI.CloseSceneUI();
        Managers.UI.ShowSceneUI<UI_RythmGameScene>();

/*        
        int songId = Managers.Data.GetSongIdByName(Managers.Game.SongName);
        RhythmChartData songData = null;
        
        if (songId != -1)
        {
            songData = Managers.Data.GetSongNoteData(songId);
        }
        
        if (songData != null)
        {
            notes = new List<NoteData>(songData.notes);
            Debug.Log($"노트 데이터 로드 완료: {songData.notes.Length}개 노트");
        }
        else
        {
            Debug.LogWarning($"노트 데이터를 로드할 수 없습니다: {Managers.Game.SongName}");
            notes = new List<NoteData>();
        }
*/

        yield return new WaitForSeconds(0.2f);

        Reset();
        PlaySong();

        yield break;
    }

    private void Reset()
    {
        string[] names = Enum.GetNames(typeof(KeyBoard));
        for(int i = 0; i < Pos.Length; i++)
        {
            Pos[i] = GameObject.Find($"{names[i]}").transform.position;
        }
    }

    private void PlaySong()
    {
        // 곡 데이터가 없으면 기본곡(내꺼야) 재생
        /*        
        
        string songName = !string.IsNullOrEmpty(Managers.Game.SongName)
            ? Managers.Game.SongName
            : "내꺼야";

        string path = $"Song/{songName}";
        bool success = Managers.Sound.Play(path, Define.Sound.Bgm);
        if (!success)
        {
            Debug.LogWarning($"곡 오디오클립이 없어서 기본곡(내꺼야)로 대체합니다.");
            Managers.Sound.Play("Song/내꺼야", Define.Sound.Bgm);
        }

        */
    }

    private void Play()
    {
        Debug.Log("플레이");
    }

    public override void Clear()
    {
        // 리듬게임 클리어 시 호출
        Managers.Sound.StopBGM();

        Destroy(this); 
    }
 
    
}
