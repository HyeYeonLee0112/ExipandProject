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
        BasicPanel,
        SubUI_Schedule,
        SubUI_Stat,
    }
    #endregion

    string[] texts = new string[]
    {
        "스케쥴",
        "능력치",
        "헤메코",
        "SNS",
    };

    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        Bind<GameObject>(typeof(Panels), true);
        Bind<Button>(typeof(Btns), true);
        BindNested<TextMeshProUGUI>(typeof(Btns), "Text (TMP)", true);

        //테스트
        for (int i = 0; i < Util.GetEnumSize<Btns>(); ++i)
            GetText(i).text = texts[i];

        AddUIEvent(GetButton((int)Btns.ScheduleButton).gameObject, ScheduleButtonFunc);
        AddUIEvent(GetButton((int)Btns.ScheduleButton).gameObject, StatButtonFunc);

        Reset();

        return true;
    }

    private void Reset()
    {
        for(int i = 0; i < Util.GetEnumSize<Panels>(); ++i)
        {
            if(i == (int)Panels.BasicPanel) 
                GetObject(i).SetActive(true);
            else
                GetObject(i).SetActive(false);

        }
    }

    #region 버튼 함수
    void ScheduleButtonFunc(PointerEventData data)
    {
        Debug.Log("ScheduleButton 버튼 클릭");
    }

    void StatButtonFunc(PointerEventData data)
    {
        Debug.Log("StatButton 버튼 클릭");
    }

/*    void ScheduleButtonFunc(PointerEventData data)
    {
        Debug.Log("스케쥴 버튼 클릭");
    }
    void ScheduleButtonFunc(PointerEventData data)
    {
        Debug.Log("스케쥴 버튼 클릭");
    }*/

    #endregion
}
