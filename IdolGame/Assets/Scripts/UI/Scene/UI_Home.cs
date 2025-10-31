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

    public enum Objects
    {
        //팝업 종류
        SubUI_Schedule,
        SubUI_Stat,
        SubUI_SNS,

        BasicPanel,
        PlayerImage
    }

    enum Txts
    {
        Schedule_Text,
        Stat_Text,
        SNS_Text,

        DateText,
        StageText,
        DDayText,
    }

    #endregion

    int curPanel; //현재 켜진 패널
    //Image curPanel; //현재 켜진 패널

    public override bool Init()
    {
        Debug.Log($"UI_Home Init------------------- ");


        if (base.Init() == false)
            return false;

        Bind<GameObject>(typeof(Objects), true);
        Bind<Button>(typeof(Btns), true);
        Bind<TextMeshProUGUI>(typeof(Txts), true);

        // 버튼 텍스트만 초기화
        for (int i = 0; i < 3; ++i) // 버튼 개수만큼 (Schedule, Stat, SNS)
            GetText(i).text = Define.HomeButtonText[i];

        // 스테이지와 주 텍스트는 별도로 할당
        GetText((int)Txts.DateText).text = $"{Managers.Game.Month}월 {Managers.Game.Day}일";
        GetText((int)Txts.StageText).text = $"Stage {Managers.Game.Stage}";
        GetText((int)Txts.DDayText).text = $"D-{Managers.Game.Week * 7}";

        //Get<Image>((int)Objects.PlayerImage).sprite 
        GetObject((int)Objects.PlayerImage).gameObject.GetComponent<Image>().sprite
            = Managers.Resource.LoadSprite($"Standing/{Managers.Game.Character.Name}_School");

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
        curPanel = (int)Objects.BasicPanel;

        for (int i = 0; i < 4; ++i)
        {
            if (i == curPanel)
                GetObject(i).SetActive(true);
            else
                GetObject(i).SetActive(false);

        }



        //Debug.Log($"브금 재생");

        Managers.Sound.Play("BGM/공주의 하루", Define.Sound.Bgm);

    }

    #region 버튼 함수
    public void togglePanel(int panel)
    {
        //Debug.Log($"전 { (Panels)curPanel} ");


        GetObject(curPanel).SetActive(false);
        curPanel = panel;
        GetObject(curPanel).SetActive(true);

        //Debug.Log($"후: {(Panels)curPanel} ");

    }


    #endregion
}
