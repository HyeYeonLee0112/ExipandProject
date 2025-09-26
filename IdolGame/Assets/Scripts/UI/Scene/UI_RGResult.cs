using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class UI_RGResult : UI_Scene
{

    #region 
    enum Texts
    {
        SongNameTxt,
        Perfect_Text,
        Good_Text,
        Miss_Text,
    }

    enum Object
    {
        NextPanel
    }
    #endregion

    public override bool Init()
    {

        Bind<TextMeshProUGUI>(typeof(Texts));
        Bind<GameObject>(typeof(Object));
        AddUIEvent(
            GetObject( (int)Object.NextPanel ).gameObject,
                (PointerEventData e) => { 
                    Managers.Game.RoutineExcute(); }
            );

        return true;
    }


}
