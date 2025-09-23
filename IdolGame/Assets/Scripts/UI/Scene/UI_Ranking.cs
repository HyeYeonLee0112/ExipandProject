using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UI_Ranking : UI_Scene
{
    #region Enum
    enum Btns {
        SkipButton,
    }
    enum GameObjects
    {
        CharacterObj,
    }

    enum Trans
    { 
        DebutTransform,
        OtherTransform,
    }
    #endregion

    public override bool Init()
    {
        Bind<Button>(typeof(Btns));
        Bind<GameObject>(typeof(GameObjects));
        Bind<Transform>(typeof(Trans));
        AddUIEvent(GetButton((int)Btns.SkipButton).gameObject, OnClickSkip);
        return true;
    }

    // 스킵 버튼용: 다음 루틴 강제 진행
    public void OnClickSkip(PointerEventData e)
    {
        Managers.Game.RoutineExcute();
    }
} 