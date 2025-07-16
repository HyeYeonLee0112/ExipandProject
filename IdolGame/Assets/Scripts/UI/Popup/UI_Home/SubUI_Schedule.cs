using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SubUI_Schedule : UI_Popup
{
    #region 화면
    enum Btns
    {

        ExitButton,
    }
    #endregion

    public override bool Init()
    {

        Debug.Log("SubUI_Schedule 초기화");
        Bind<Button>(typeof(Btns));
        AddUIEvent(GetButton((int)Btns.ExitButton).gameObject,
            (PointerEventData e) => {
                UI_Home.tabToHome?.Invoke();
            });

        return true;
    }
}
