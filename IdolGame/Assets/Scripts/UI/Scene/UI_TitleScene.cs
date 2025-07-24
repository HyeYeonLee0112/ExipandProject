using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UI_TitleScene : UI_Scene
{
    enum Btns
    {
        GameStartButton,
        GameSettingButton,
    }

    enum Texts
    {
        TitleText
    }

    public override bool Init()
    {
        Debug.Log("UI_TitleScene  Init");
        Bind<Button>(typeof(Btns), true);
        Bind<TextMeshProUGUI>(typeof(Texts), true);

        GetText(0).text = "Idol Debut Diary";
        Debug.Log($"{_objects[typeof(Button)].Length}개");
        AddUIEvent(GetButton(0).gameObject,GameStartButton);
        return true;
    }
    void GameStartButton(PointerEventData e) {
        Debug.Log("시작 버튼");
    }
    void GameSettingButton(PointerEventData e)
    {
        Debug.Log("설정 버튼");
    }

}
