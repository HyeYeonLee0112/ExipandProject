using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RythmGameScene : BaseScene
{


    protected override bool Init()
    {
        if (!base.Init())
            return false;

        SceneType = Define.Scene.RythmGameScene;

        Debug.Log("RythmGameScene 초기화--------------------------------------------------");

        Managers.UI.CloseAllPopupUI();
        Managers.UI.CloseSceneUI();
        Managers.UI.ShowSceneUI<UI_RythmGameScene>();
        
        PlaySong();

        return true;
    }

    private void PlaySong()
    {
        // 곡 데이터가 없으면 기본곡(내꺼야) 재생
        string songName = Managers.Game.Song != null && !string.IsNullOrEmpty(Managers.Game.Song.Name)
            ? Managers.Game.Song.Name
            : "내꺼야";

        string path = $"Song/{songName}";
        bool success = Managers.Sound.Play(path, Define.Sound.Bgm);
        if (!success)
        {
            Debug.LogWarning($"곡 오디오클립이 없어서 기본곡(내꺼야)로 대체합니다.");
            Managers.Sound.Play("Song/내꺼야", Define.Sound.Bgm);
        }
    }

    public override void Clear()
    {
        // 리듬게임 클리어 시 호출
        Managers.Sound.StopBGM();

        Destroy(this); 
    }
 
    
}
