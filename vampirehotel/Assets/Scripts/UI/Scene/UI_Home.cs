using System;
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

    #endregion

    string[] texts = new string[]
    {
        "1버튼",
        "2버튼",
        "3버튼",
        "4버튼",
    };
    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        Bind<Button>(typeof(Btns));
        BindNested<TextMeshProUGUI>(typeof(Btns), "Text (TMP)");


        //테스트
        
        for (int i = 0; i < Util.GetEnumCount<Btns>(); ++i)
        {
            //GetButton(i)
            AddUIEvent(GetButton(i).gameObject, ScheduleButtonFunc);
            GetText(i).text = texts[i];

        }


        return true;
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
