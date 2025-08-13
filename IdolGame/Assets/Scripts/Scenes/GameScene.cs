using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameScene : BaseScene
{

    protected override bool Init()
    {
        if(!base.Init())
            return false;

        SceneType = Define.Scene.GameScene;

        StartCoroutine(CoWaitLoad());

        return true;
    }

    IEnumerator CoWaitLoad()
    {
        //데이터 로드true 될때까지 대기
        while (Managers.Data.Loaded() == false)
            yield return null;


        //UI: 시작 화면
        Managers.UI.CloseAllPopupUI();
        if (Managers.Instance.skipIntro == false 
            && Managers.Game.didStart == false)
        {
            Managers.UI.ShowSceneUI<UI_TitleScene>();
            Managers.Game.didStart = true;
        }
        else
            Managers.UI.ShowSceneUI<UI_Home>();


        //Managers.Sound.Play($"Song/{Define.RythmGameSongs[Managers.Game.Stage]}", Define.Sound.Bgm);

        yield return new WaitForSeconds(0.5f);
    }
    public override void Clear()
    {
        //종료됐을 때 날라가는 부분
        Debug.Log("GameScene Clear!");

        Destroy(this);
    }


}
