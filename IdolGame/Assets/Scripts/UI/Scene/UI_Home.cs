using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_Home : UI_Scene
{
    #region 화면 요소 열거
    enum Btns
    {
        ScheduleButton,
        StatButton,
        ClothesButton,
        SNSButton,
    }

    enum Panels
    {
        SubUI_Schedule,
        SubUI_Stat,
        SubUI_Clothes,
        SubUI_SNS,
        BasicPanel,

    }

    enum Txts
    {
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
        BindNested<TextMeshProUGUI>(typeof(Btns), "Text (TMP)", true);
        Bind<TextMeshProUGUI>(typeof(Txts), true);

        //초기화
        for (int i = 0; i < Util.GetEnumSize<Btns>(); ++i)
            GetText(i).text = Define.HomeButtonText[i];

        //스테이지와 데이 텍스트 업데이트
        GetText( Util.GetEnumSize<Btns>()+ (int)Txts.StageText).text = $"Stage {Managers.Game.Stage}";
        GetText(Util.GetEnumSize<Btns>() + (int)Txts.DayText).text = $"Day {Managers.Game.Day}";

        for (int i = 0; i < Util.GetEnumSize<Btns>(); ++i)
        {
            int idx = i; // 람다(익명함수) 매개변수 캡처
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
