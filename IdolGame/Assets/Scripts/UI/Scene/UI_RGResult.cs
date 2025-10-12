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
        ScoreText,
        CommentTxt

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
            $"{Managers.Game.Stage}차 경연\n{Managers.Game.SongName}";

        Get<TextMeshProUGUI>((int)Texts.ScoreText).text = 
            $"현장 투표수\n{GameScene.Score} 표";

        Get<TextMeshProUGUI>((int)Texts.CommentTxt).text =
            $"이프문에 따른 분기처리 필요 => 함수";

        Debug.Log($"현재 베네핏 {Managers.Game.CurBenefit}\n" +
            $"1차 탈락컷:{Managers.Data.Valance.StageCut[Managers.Game.Stage]}");
        return true;
    }



}
