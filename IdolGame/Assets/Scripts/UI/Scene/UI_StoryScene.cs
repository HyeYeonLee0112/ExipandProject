using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_StoryScene : UI_Scene
{

    #region

    enum GameObjects
    {
        BlockPanel,
    }

    #endregion

    public override bool Init()
    {
        //Bind<TextMeshProUGUI>(typeof(Texts));
        Bind<GameObject>(typeof(GameObjects));

        AddUIEvent(GetObject((int)GameObjects.BlockPanel), (PointerEventData e) => { Managers.Game.RoutineExcute(); });

        Reset();

        return true;
    }

    private void Reset()
    {

    }
}
