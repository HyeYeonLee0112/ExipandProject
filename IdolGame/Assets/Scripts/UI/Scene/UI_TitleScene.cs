using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UI_TitleScene : UI_Scene
{
    #region Enum
    enum Btns
    {
        StartButton,
        LoadButton,
        //SettingButton,
        ExitButton,
    }

    #endregion

    public override bool Init()
    {
        Bind<Button>(typeof(Btns), true);
        BindNested<TextMeshProUGUI>(typeof(Btns), "Text (TMP)", true);

        Managers.Sound.StopBGM();

        for (int i = 0; i < Define.StartSceneText.Length ; ++i)
            GetText(i).text = Define.StartSceneText[i];

        AddUIEvent(GetButton((int)Btns.StartButton).gameObject,StartButton);
        AddUIEvent(GetButton((int)Btns.LoadButton).gameObject, LoadButton);
        //AddUIEvent(GetButton((int)Btns.SettingButton).gameObject, SettingButton);
        AddUIEvent(GetButton((int)Btns.ExitButton).gameObject, ExitButton);

        //게임 저장 여부에 따른 버튼 활성화 여부 처리
        if (Managers.Game.DidSaved() == true)
            GetButton((int)Btns.LoadButton).gameObject.SetActive(true);
        else
            GetButton((int)Btns.LoadButton).gameObject.SetActive(false);


        return true;
    }

    #region 버튼 함수
    void StartButton(PointerEventData e) {

        Managers.UI.CloseSceneUI();

        //이전 데이터 유무
        if (Managers.Game.DidSaved() == true)
            Managers.UI.ShowPopupUI<UI_AlertPopup>().Set(Define.AlertContent.Restart);
        else
            Managers.Game.StartNewGame();


    }

    void LoadButton(PointerEventData e)
    {
        //이전 데이터 로드하기
        Managers.Game.LoadGame();

    }

    void SettingButton(PointerEventData e)
    {
        Managers.UI.ShowPopupUI<UI_SettingPopup>();
    }


    void ExitButton(PointerEventData e)
    {
        //종료 코드
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
                Application.Quit(); // 어플리케이션 종료
        #endif
    }
    #endregion
}
