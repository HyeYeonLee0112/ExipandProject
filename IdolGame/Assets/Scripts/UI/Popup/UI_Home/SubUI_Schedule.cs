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

        GoalText,
        Event_Text,


    }

    enum Objects{
        Mon_Box,
        Tue_Box,
        Wed_Box,
        Thurs_Box,
        Fri_Box,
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
        Bind<GameObject>(typeof(Objects), true);

        //텍스트 초기화
        for(int i = 0; i < Util.GetEnumSize<Txts>(); i++)
        {
            if (i <= (int)Txts.Personality_Text)
                GetText(i).text = Define.StatText[i];
            else if (i <= (int)Txts.Fri_Text)
                GetText(i).text = Define.WeekText[i - (int)Txts.Personality_Text - 1];
            else if(i == (int)Txts.GoalText)
            {
                if(Managers.Game.Routine == (int)Define.Routine.Week1)
                    GetText(i).text = $" 어떤 무대를 하게 될까?";
                else
                    GetText(i).text = $"이번 경연곡: {Managers.Game.SongName}";

            }
            else if(i == (int)Txts.Event_Text)
            {
                if (Managers.Game.Routine == (int)Define.Routine.Week1 
                    || Managers.Game.Routine == null )
                    GetText(i).text = "순위발표";
                else if (Managers.Game.Routine == (int)Define.Routine.Week2)
                    GetText(i).text = "스토리";
                else if (Managers.Game.Routine == (int)Define.Routine.Week3)
                    GetText(i).text = "리듬게임";

            }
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

        // 요일 박스 클릭 시 해당 요일 수업 취소 (버튼 바인딩과 함께 모아둠)
        for (int i = 0; i < maxSubject; i++)
        {
            int dayIndex = i;
            var dayBox = GetObject((int)Objects.Mon_Box + dayIndex);
            if (dayBox != null)
                AddUIEvent(dayBox, (PointerEventData e) => { OnClickCancelDay(dayIndex); });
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
        numsOfSelect = 0;
        if (subjects == null || subjects.Length != maxSubject)
            subjects = new int[maxSubject];
        else
            Array.Clear(subjects, 0, subjects.Length);

        RefreshFieldTexts();
    }

	void OnClickCancelDay(int dayIndex)
	{
		// dayIndex 위치에 선택이 없으면 무시
		if (dayIndex < 0 || dayIndex >= numsOfSelect)
			return;

		// 선택 항목을 앞으로 당겨 정렬
		for (int i = dayIndex; i < numsOfSelect - 1; i++)
			subjects[i] = subjects[i + 1];

		// 꼬리 정리 및 카운트 감소
		subjects[numsOfSelect - 1] = 0;
		numsOfSelect--;

		RefreshFieldTexts();
	}

	void RefreshFieldTexts()
	{
		// 현재 선택 개수만큼 텍스트 채우고 나머지는 비우기
		for (int i = 0; i < maxSubject; i++)
		{
			if (i < numsOfSelect)
			{
				int subjectId = subjects[i];
				GetText((int)Txts.Mon_FieldText + i).text = $"{Define.StatText[subjectId]}";
			}
			else
			{
				GetText((int)Txts.Mon_FieldText + i).text = "";
			}
		}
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
