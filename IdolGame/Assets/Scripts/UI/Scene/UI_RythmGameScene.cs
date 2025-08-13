using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UI_RythmGameScene : UI_Scene
{
    #region
    enum Texts
    {
        ScoreText,
        JudgeText,
    }

    enum Btns
    {
        Button,
        
    }
#endregion

    public override bool Init()
    {
        //매핑
        Bind<Button>(typeof(Btns));
        //BindNested<TextMeshProUGUI>(typeof(Btns), "Text (TMP)");

        AddUIEvent(GetButton((int)Btns.Button).gameObject, ExecuteButtonFunc);

        return true;
    }

    void ExecuteButtonFunc(PointerEventData e)
    {
        Debug.Log("누름");
        RythmGameScene.QuitAction.Invoke();


    }
}
