using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameScene : BaseScene
{

    protected override bool Init()
    {
        if(!base.Init())
            return false;

        SceneType = Define.Scene.Game;

        StartCoroutine(CoWaitLoad());





        return true;
    }

    IEnumerator CoWaitLoad()
    {
        Debug.Log("로드 대기중");

        //데이터 로드true 될때까지 대기
        while (Managers.Data.Loaded() == false)
            yield return null;

        Debug.Log("로드 완료");
        /*        Managers.UI.ShowSceneUI<UI_Title>();
        Managers.UI.ShowPopupUI<UI_TitlePopup>(); */
        Managers.UI.ShowSceneUI<UI_Home>();


        for (int i = 0; i < 2; i++)
            Debug.Log($"{i}: {Define.RythmGameSongs[i]}");

        Debug.Log($"스테이지 {Managers.Game.Stage}, Song/{Define.RythmGameSongs[Managers.Game.Stage]}");
        Debug.Log($"Song/{Define.RythmGameSongs[Managers.Game.Stage]}");

        Managers.Sound.Play($"Song/{Define.RythmGameSongs[Managers.Game.Stage]}", Define.Sound.Bgm);

        yield return new WaitForSeconds(0.5f);
    }
    public override void Clear()
    {
        //종료됐을 때 날라가는 부분
        Debug.Log("GameScene Clear!");
    }


}
