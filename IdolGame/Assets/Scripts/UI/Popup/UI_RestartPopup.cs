using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class UI_AlertPopup : UI_Popup
{
    enum Btns
    {
        YButton,
        NButton,
    }

    enum Texts
    {
        Text
    }


    Define.AlertContent content; //경고 내용
    string alertText;

    public void Set(Define.AlertContent content)
    {
        this.content = content;
        alertText = Define.AlertText[(int)content];
    }

    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        Bind<Button>(typeof(Btns), true);
        Bind<TextMeshProUGUI>(typeof(Texts), true);

        GetText((int)Texts.Text).text = alertText;
        if (content == Define.AlertContent.Restart)
        {
            AddUIEvent(GetButton((int)Btns.YButton).gameObject, RestartButton);
            AddUIEvent(GetButton((int)Btns.NButton).gameObject, GoTitleButton);
        }
        else
        {
            AddUIEvent(GetButton((int)Btns.YButton).gameObject, GoTitleButton);
            AddUIEvent(GetButton((int)Btns.NButton).gameObject, 
                (PointerEventData e) => { Managers.UI.ClosePopupUI(); });
        }



        return true;
    }

    void RestartButton(PointerEventData e)
    {
        Managers.Game.StartNewGame();
        Managers.UI.ClosePopupUI();

    }

    void GoTitleButton(PointerEventData e)
    {
        Managers.UI.CloseAllPopupUI();
        Managers.UI.ClosePopupUI();
        Managers.UI.CloseSceneUI();
        Managers.UI.ShowSceneUI<UI_TitleScene>();


    }

}
