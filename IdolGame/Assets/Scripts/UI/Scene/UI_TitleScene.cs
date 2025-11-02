using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UI_TitleScene : UI_Scene
{
    #region Enum
    enum Btns
    {
        StartButton,
        SettingButton,
        LoadButton,
        ExitButton,
    }

    enum Panels
    {
        SettingPanel,
        LoadPanel,
    }

    enum Texts
    {
        TitleText,


    }

    #endregion

    public override bool Init()
    {
        Debug.Log("UI_TitleScene  Init");

        Bind<Button>(typeof(Btns), true);
        Bind<GameObject>(typeof(Panels), true);
        Bind<TextMeshProUGUI>(typeof(Texts), true);
        BindNested<TextMeshProUGUI>(typeof(Btns), "Text (TMP)", true);


        for (int i = 0; i < Define.StartSceneText.Length ; ++i)
            GetText(i).text = Define.StartSceneText[i];


        //설정 패널 비성활성
        GetObject((int)Panels.LoadPanel).SetActive(false);
        GetObject((int)Panels.SettingPanel).SetActive(false);

        AddUIEvent(GetButton((int)Btns.StartButton).gameObject,StartButton);
        AddUIEvent(GetButton((int)Btns.SettingButton).gameObject, SettingButton);
        AddUIEvent(GetButton((int)Btns.ExitButton).gameObject, ExitButton);


        return true;
    }

    #region 버튼 함수
    void StartButton(PointerEventData e) {
        Debug.Log("시작 버튼");

        Managers.UI.CloseSceneUI();
        Managers.UI.ShowSceneUI<UI_StoryScene>();

    }
    
    void SettingButton(PointerEventData e)
    {
        GetObject((int)Panels.SettingPanel).SetActive(true);
    }
    void LoadButton(PointerEventData e)
    {
        GetObject((int)Panels.LoadPanel).SetActive(true);

    }


    void ExitButton(PointerEventData e)
    {
        GetObject((int)Panels.SettingPanel).SetActive(false);
    }
    #endregion
}
