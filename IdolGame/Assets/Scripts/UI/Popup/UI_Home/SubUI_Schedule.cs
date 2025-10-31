using System;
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

    enum Txts
    {
        Vocal_Text,
        Dance_Text,
        Rap_Text,
        Expression_Text,
        Visual_Text,
        Personality_Text,

        Mon_Text,
        Tue_Text,
        Wed_Text,
        Thurs_Text,
        Fri_Text,

        Mon_FieldText,
        Tue_FieldText,
        Wed_FieldText,
        Thurs_FieldText,
        Fri_FieldText,


    }
    #endregion

    int[] subjects;
    int numsOfSelect = 0;
    const int maxSubject = 5;

    public override bool Init()
    {

        //매핑
        Bind<Button>(typeof(Btns), true);
        Bind<TextMeshProUGUI>(typeof(Txts), true);

        //텍스트 초기화
        for(int i = 0; i < Util.GetEnumSize<Txts>(); i++)
        {
            if (i <= (int)Txts.Personality_Text)
                GetText(i).text = Define.StatText[i];
            else if (i <= (int)Txts.Fri_Text)
                GetText(i).text = Define.WeekText[i - (int)Txts.Personality_Text - 1];
            else
                GetText(i).text = "";
        }



        //버튼 초기화
        for (int i = 0; i < (int)Define.StatType.Max; ++i)
        {
            int capture = i;
            AddUIEvent(
                GetButton(i).gameObject, 
                (PointerEventData e) => { OnClickSubjectButton(capture); }
            );
        }

        AddUIEvent(GetButton((int)Btns.ExitButton).gameObject,
            GoToHome );


        AddUIEvent(GetButton((int)Btns.ExecuteButton).gameObject, ExecuteButtonFunc) ;


        numsOfSelect = 0;
        subjects = new int[maxSubject];

        return true;
    }

    void OnClickSubjectButton (int subjectID)
    {
        //Managers.Game.Training(subjectID);
        if (numsOfSelect == maxSubject )
            return;

        subjects[numsOfSelect++] = subjectID;
        GetText((int)Txts.Mon_FieldText + numsOfSelect - 1).text = $"{Define.StatText[subjectID]}";
    }

    void GoToHome(PointerEventData e)
    {
        UI_Home home = FindObjectOfType<UI_Home>();
        home.togglePanel((int)UI_Home.Objects.BasicPanel);


        //클리어
    }


    void ExecuteButtonFunc(PointerEventData e)
    {
        #region 디버깅 편의
        if (Managers.Instance.수업_입력_일괄_스킵 == true)
        {
            Array.Fill( Managers.Game.Subjects, (int)Managers.Instance.선택할_수업);

            Managers.UI.CloseSceneUI();
            Managers.UI.ShowSceneUI<UI_Training>();

            return;
        }
        #endregion

        if (numsOfSelect != maxSubject )
            return;

        Managers.Game.Subjects = subjects;
        /*        foreach(var i in  Managers.Game.Subjects)
                {
                    Debug.Log($"{(Define.StatType)i}");
                }*/
        Managers.UI.CloseSceneUI();
        Managers.UI.ShowSceneUI<UI_Training>();
    }
}
