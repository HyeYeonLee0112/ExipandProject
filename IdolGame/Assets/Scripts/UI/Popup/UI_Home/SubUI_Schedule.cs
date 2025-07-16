using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SubUI_Schedule : UI_Popup
{
    #region 화면
    enum Btns
    {
        VocalButton,
        DanceButton,
        RapButton,
        ExpressionButton,
        VisualButton,
        PersonalityButton,
        ExitButton,
    }
    #endregion

    public override bool Init()
    {

        Debug.Log("SubUI_Schedule 초기화");

        //매핑
        Bind<Button>(typeof(Btns));
        BindNested<TextMeshProUGUI>(typeof(Btns), "Text (TMP)");

        //초기화
        for(int i = 0; i < Define.StatText.Length; ++i)
            GetText(i).text = Define.StatText[i];

        AddUIEvent(GetButton((int)Btns.ExitButton).gameObject,
            (PointerEventData e) => {
                UI_Home.tabToHome?.Invoke();
            });

        return true;
    }
}
