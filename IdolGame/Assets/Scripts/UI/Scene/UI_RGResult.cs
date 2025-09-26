using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;

public class UI_RGResult : UI_Scene
{

    #region 열거자
    enum Texts
    {
        Perfect_Text,
        Good_Text,
        Bad_Text,
        Miss_Text,
        SongNameTxt,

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
            GetObject((int)Object.NextPanel).gameObject,
                (PointerEventData e) =>
                {

                    if (Managers.Instance.리듬게임_테스트 == true)
                        return;

                    Managers.Game.RoutineExcute();
                }
            );

        //UI 결과
        for (int i = (int)Texts.Perfect_Text; i < (int)Texts.Miss_Text; i++)
            Get<TextMeshProUGUI>(i).text = $"{GameScene.comboArr[i]:N0}";

        Get<TextMeshProUGUI>((int)Texts.SongNameTxt).text = 
            $"{Managers.Game.Stage}차 경연\n{GameScene.SongName}";

        return true;
    }



}
