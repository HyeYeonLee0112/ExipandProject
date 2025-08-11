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

        /*        Managers.UI.ShowSceneUI<UI_Title>();
        Managers.UI.ShowPopupUI<UI_TitlePopup>(); */
        Managers.UI.CloseAllPopupUI();
        Managers.UI.CloseSceneUI();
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
