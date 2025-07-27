using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UI_Ranking : UI_Scene
{
    enum Btns {
        SkipButton,
    }

    public override bool Init()
    {
        Bind<Button>(typeof(Btns));
        AddUIEvent(GetButton((int)Btns.SkipButton).gameObject, OnClickSkip);
        return true;
    }

    // 스킵 버튼용: 다음 루틴 강제 진행
    public void OnClickSkip(PointerEventData e)
    {
        Managers.Game.RoutineExcute();
    }
} 