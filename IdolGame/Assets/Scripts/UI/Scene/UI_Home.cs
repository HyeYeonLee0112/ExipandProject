using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_Home : UI_Scene
{
    #region 화면 요소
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
    #endregion

    string[] texts = new string[]
    {
        "스케쥴",
        "능력치",
        "헤메코",
        "SNS",
    };
    int curPanel = (int)Panels.BasicPanel;

    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        Bind<GameObject>(typeof(Panels), true);
        Bind<Button>(typeof(Btns), true);
        BindNested<TextMeshProUGUI>(typeof(Btns), "Text (TMP)", true);

        //초기화
        for (int i = 0; i < Util.GetEnumSize<Btns>(); ++i)
            GetText(i).text = texts[i];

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
        Debug.Log($"{ (Panels)curPanel} => {(Panels)panel}");

        GetObject(curPanel).SetActive(false);
        curPanel = panel;
        GetObject(curPanel).SetActive(true);
    }


    #endregion
}
