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

        /*        //아래 2줄은 아직 타이틀을 만들지 않은 관계로 주석 처리함
                //나중에 만들어지면 다시 풀기*/

        /*        Managers.UI.ShowSceneUI<UI_Title>();
                Managers.UI.ShowPopupUI<UI_TitlePopup>(); 
        */
        Managers.UI.ShowSceneUI<UI_Game>();
        
        return true;
    }

    public override void Clear()
    {
        //종료됐을 때 날라가는 부분
        Debug.Log("GameScene Clear!");
    }

    private void Start()
    {
        InstantiateCustomer(); //손님 생성

    }

    public void InstantiateCustomer()
    {
        Debug.Log("손님 생성이야");
    }


}
