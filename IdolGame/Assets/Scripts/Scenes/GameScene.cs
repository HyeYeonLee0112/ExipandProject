using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameScene : BaseScene
{

    protected override bool Init()
    {
        if(!base.Init())
            return false;

<<<<<<< HEAD
        SceneType = Define.Scene.GameScene;

        StartCoroutine(CoWaitLoad());
=======
        SceneType = Define.Scene.Game;
/*        Managers.UI.ShowSceneUI<UI_Title>();
        Managers.UI.ShowPopupUI<UI_TitlePopup>(); */

        Managers.UI.ShowSceneUI<UI_Home>();
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c

        return true;
    }

<<<<<<< HEAD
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
=======

>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
    public override void Clear()
    {
        //종료됐을 때 날라가는 부분
        Debug.Log("GameScene Clear!");
<<<<<<< HEAD

        Destroy(this);
=======
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
    }


}
