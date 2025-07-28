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
        ExecuteButton,
    }
    #endregion

    public override bool Init()
    {

        Debug.Log("SubUI_Schedule 초기화");

        //매핑
        Bind<Button>(typeof(Btns), true);
        BindNested<TextMeshProUGUI>(typeof(Btns), "Text (TMP)", true);

        //텍스트 초기화
        for(int i = 0; i < Define.StatText.Length; ++i)
            GetText(i).text = Define.StatText[i];

        //버튼 초기화


        for (int i = 0; i < (int)Define.StatType.Max; ++i)
        {
            int capture = i;
            AddUIEvent(
                GetButton(i).gameObject,
                (PointerEventData e) => { Managers.Game.Training(capture); }
            );
        }

        AddUIEvent(GetButton((int)Btns.ExitButton).gameObject,
            GoToHome );


        AddUIEvent(GetButton((int)Btns.ExecuteButton).gameObject, ExecuteButtonFunc) ;
        

        
        return true;
    }

    void GoToHome(PointerEventData e)
    {
        UI_Home home = FindObjectOfType<UI_Home>();
        home.togglePanel((int)UI_Home.Panels.BasicPanel);
        //UI_Home.tabToHome?.Invoke();
    }
    void ExecuteButtonFunc(PointerEventData e)
    {
        Debug.Log("누름");
        Managers.Game.RoutineExcute();
    }
}
