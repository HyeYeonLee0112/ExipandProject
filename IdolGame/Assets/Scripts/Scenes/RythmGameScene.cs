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

        Debug.Log("RythmGameScene √ ±‚»≠--------------------------------------------------");

        Managers.UI.CloseAllPopupUI();
        Managers.UI.CloseSceneUI();
        Managers.UI.ShowSceneUI<UI_RythmGameScene>();
  
        Managers.Sound.Play($"Song/{Define.RythmGameSongs[Managers.Game.Stage]}", Define.Sound.Bgm);

        return true;
    }

    public override void Clear()
    {
        Destroy(this); 
    }
 
    
}
