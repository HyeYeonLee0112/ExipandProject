using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UI_RestartPopup : UI_Popup
{
    enum Btns
    {
        YButton,
        NButton,
    }

    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        Bind<Button>(typeof(Btns), true);
        AddUIEvent(GetButton((int)Btns.YButton).gameObject, RestartButton );
        AddUIEvent(GetButton((int)Btns.NButton).gameObject, ClosePopup);


        return true;
    }

    void RestartButton(PointerEventData e)
    {
        Managers.Game.StartNewGame();
        Managers.UI.ClosePopupUI();

    }

    void ClosePopup(PointerEventData e)
    {
        Managers.UI.ClosePopupUI();
        //Managers.UI.Ma();
    }
}
