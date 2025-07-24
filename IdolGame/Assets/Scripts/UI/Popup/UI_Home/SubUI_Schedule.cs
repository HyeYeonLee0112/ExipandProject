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
<<<<<<< HEAD
        ExecuteButton,
=======
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
    }
    #endregion

    public override bool Init()
    {

        Debug.Log("SubUI_Schedule 초기화");

        //매핑
        Bind<Button>(typeof(Btns));
        BindNested<TextMeshProUGUI>(typeof(Btns), "Text (TMP)");

        //텍스트 초기화
        for(int i = 0; i < Define.StatText.Length; ++i)
            GetText(i).text = Define.StatText[i];

        //버튼 초기화
<<<<<<< HEAD

=======
        AddUIEvent(GetButton((int)Btns.ExitButton).gameObject,
            (PointerEventData e) => {
                UI_Home.tabToHome?.Invoke(); }
        );
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c

        for (int i = 0; i < (int)Define.StatType.Max; ++i)
        {
            int capture = i;
            AddUIEvent(
                GetButton(i).gameObject,
                (PointerEventData e) => { Managers.Game.Training(capture); }
            );
        }

<<<<<<< HEAD
        AddUIEvent(GetButton((int)Btns.ExitButton).gameObject,
            (PointerEventData e) => {
                UI_Home.tabToHome?.Invoke();
            }
        );


        AddUIEvent(GetButton((int)Btns.ExecuteButton).gameObject, ExecuteButtonFunc) ;
        

        
        return true;
    }

    void ExecuteButtonFunc(PointerEventData e)
    {
        Debug.Log("누름");
        Managers.Game.RoutineExcute();
    }
=======

        return true;
    }
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
}
