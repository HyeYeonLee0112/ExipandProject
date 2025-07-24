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
<<<<<<< HEAD
=======
    enum Texts
    {
        TimeText

    }
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
    #endregion

    int curPanel = (int)Panels.BasicPanel; //현재 켜진 패널
    static public Action tabToHome = null; //홈패널로 가는 액션, 외부 클래스에서 사용

    public override bool Init()
    {
<<<<<<< HEAD
        Debug.Log($"UI_Home Init------------------- ");


=======
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
        if (base.Init() == false)
            return false;

        tabToHome -= goHome;
        tabToHome += goHome;

        Bind<GameObject>(typeof(Panels), true);
        Bind<Button>(typeof(Btns), true);
        BindNested<TextMeshProUGUI>(typeof(Btns), "Text (TMP)", true);
<<<<<<< HEAD
=======
        //Bind<TextMeshProUGUI>(typeof(Texts), true);
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c

        //초기화
        for (int i = 0; i < Util.GetEnumSize<Btns>(); ++i)
            GetText(i).text = Define.HomeButtonText[i];

<<<<<<< HEAD
=======
        // Panels 텍스트 초기화
        Transform basicPanel = GetObject((int)Panels.BasicPanel).transform;
        TextMeshProUGUI timeText = basicPanel.GetComponentInChildren<TextMeshProUGUI>();


>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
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
<<<<<<< HEAD
        Debug.Log($"전: { (Panels)curPanel} ");
=======
        //Debug.Log($"전: { (Panels)curPanel} ");
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c

        GetObject(curPanel).SetActive(false);
        curPanel = panel;
        GetObject(curPanel).SetActive(true);

<<<<<<< HEAD
        Debug.Log($"후: {(Panels)curPanel} ");
=======
        //Debug.Log($"후: {(Panels)curPanel} ");
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c

    }

    public void goHome()
    {
        togglePanel((int)Panels.BasicPanel);
    }

    #endregion
}
