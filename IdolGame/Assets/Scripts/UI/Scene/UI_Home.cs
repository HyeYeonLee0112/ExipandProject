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

    public enum Panels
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

    int curPanel; //현재 켜진 패널
    static public Action tabToHome = null; //홈패널로 가는 액션, 외부 클래스에서 사용

    public override bool Init()
    {
        Debug.Log($"UI_Home Init------------------- ");


        if (base.Init() == false)
            return false;
/*
        tabToHome -= goHome;
        tabToHome += goHome;*/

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

        var gameObjects = _objects[typeof(GameObject)];
        Debug.Log($"[UI_Home] GameObject 배열 크기: {gameObjects.Length}");
        for (int i = 0; i < gameObjects.Length; i++)
        {
            Debug.Log($"[UI_Home] GameObject[{i}]: {(gameObjects[i] != null ? gameObjects[i].name : "null")} ({(Panels)i})");
        }

        return true;
    }

    private void Reset()
    {
        curPanel = (int)Panels.BasicPanel;
        Debug.Log($"curPanel 초기 할당 ");

        for (int i = 0; i < Util.GetEnumSize<Panels>(); ++i)
        {
            if (i == (int)Panels.BasicPanel)
                GetObject(i).SetActive(true);
            else
                GetObject(i).SetActive(false);

        }


    }

    #region 버튼 함수
    public void togglePanel(int panel)
    {
        Debug.Log($"전 { (Panels)curPanel} ");

        if(GetObject(curPanel) == null)
        {
            Debug.LogWarning($"[UI_Home] 현재 패널 {(Panels)curPanel}이 null입니다.");
            
            // 오브젝트 배열 내용 확인
            if (_objects.ContainsKey(typeof(GameObject)))
            {
                var gameObjects = _objects[typeof(GameObject)];
                Debug.Log($"[UI_Home] GameObject 배열 크기: {gameObjects.Length}");
                for (int i = 0; i < gameObjects.Length; i++)
                {
                    Debug.Log($"[UI_Home] GameObject[{i}]: {(gameObjects[i] != null ? gameObjects[i].name : "null")} ({(Panels)i})");
                }
            }
            else
            {
                Debug.LogError("[UI_Home] GameObject 타입이 _objects에 없습니다.");
            }
        }


        GetObject(curPanel).SetActive(false);
        curPanel = panel;
        GetObject(curPanel).SetActive(true);

        Debug.Log($"후: {(Panels)curPanel} ");

    }

/*    public void goHome()
    {
        togglePanel((int)Panels.BasicPanel);
    }*/

/*    // 안전한 방식으로 BasicPanel로 이동하는 메서드
    public void GoToBasicPanel()
    {
        Debug.Log("[UI_Home] GoToBasicPanel 호출");
        
        // null 체크를 포함한 안전한 패널 전환
        var currentPanel = GetObject(curPanel);
        if (currentPanel != null)
        {
            currentPanel.SetActive(false);
        }
        
        curPanel = (int)Panels.BasicPanel;
        
        var basicPanel = GetObject(curPanel);
        if (basicPanel != null)
        {
            basicPanel.SetActive(true);
            Debug.Log("[UI_Home] BasicPanel로 성공적으로 이동");
        }
        else
        {
            Debug.LogError("[UI_Home] BasicPanel을 찾을 수 없습니다.");
        }
    }*/

    #endregion
}
