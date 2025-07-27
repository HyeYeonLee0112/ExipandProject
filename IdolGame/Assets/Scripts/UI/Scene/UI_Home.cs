using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEditor;

public class UI_Home : UI_Scene
{
    #region 화면 요소 열거
    enum Btns
    {
        ScheduleButton,
        StatButton,
        SNSButton,
        SettingButton
    }
    int gameBtnMax = (int) Btns.SNSButton;


    enum Panels
    {
        SubUI_Schedule,
        SubUI_Stat,
        SubUI_SNS,
        BasicPanel,

    }

    enum Txts
    {
        Schedule_Text,
        Stat_Text,
        SNS_Text,

        StageText,
        DayText,
    }
    #endregion

    int curPanel = (int)Panels.BasicPanel; //현재 켜진 패널
    static public Action tabToHome = null; //홈패널로 가는 액션, 외부 클래스에서 사용

    public override bool Init()
    {
        Debug.Log($"UI_Home Init------------------- ");


        if (base.Init() == false)
            return false;

        tabToHome -= goHome;
        tabToHome += goHome;

        Bind<GameObject>(typeof(Panels), true);
        Bind<Button>(typeof(Btns), true);
        Bind<TextMeshProUGUI>(typeof(Txts), true);

        // 버튼 텍스트만 초기화
        for (int i = 0; i < 3; ++i) // 버튼 개수만큼 (Schedule, Stat, SNS)
            GetText(i).text = Define.HomeButtonText[i];

        // 스테이지와 데이 텍스트는 별도로 할당
        GetText((int)Txts.StageText).text = $"Stage {Managers.Game.Stage}";
        GetText((int)Txts.DayText).text = $"Day {Managers.Game.Day}";

        for (int i = 0; i < Util.GetEnumSize<Btns>(); ++i)
        {
            int idx = i;
            AddUIEvent(GetButton(idx).gameObject, (PointerEventData e) => { togglePanel(idx); });
        }

        Reset();

        return true;
    }

    private void Reset()
    {
        for (int i = 0; i < Util.GetEnumSize<Panels>(); ++i)
        {
            if (i == (int)Panels.BasicPanel)
                GetObject(i).SetActive(true);
            else
                GetObject(i).SetActive(false);

        }


    }

    #region 버튼 함수
    void togglePanel(int panel)
    {
        Debug.Log($"전: { (Panels)curPanel} ");

        GetObject(curPanel).SetActive(false);
        curPanel = panel;
        GetObject(curPanel).SetActive(true);

        Debug.Log($"후: {(Panels)curPanel} ");

    }

    public void goHome()
    {
        togglePanel((int)Panels.BasicPanel);
    }

    #endregion
}
