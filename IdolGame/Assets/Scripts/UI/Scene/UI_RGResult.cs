using UnityEngine;
using TMPro;
using UnityEngine.UI;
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

    enum Imgs
    {

        ConceptPhotoImage

    }
    
    enum Panels
    {
        GameResult,
        ConceptPhoto,
        NextPanel
    }
    #endregion

    public override bool Init()
    {

        Bind<TextMeshProUGUI>(typeof(Texts));
        Bind<Image>(typeof(Imgs));
        Bind<GameObject>(typeof(Panels));
        AddUIEvent(
            GetObject((int)Panels.NextPanel).gameObject,
                (PointerEventData e) =>
                {
                    if( 
                    Managers.Game.MainCharacter.Concept == GameScene.Song.Concept &&
                    GetObject((int)Panels.ConceptPhoto).gameObject.activeSelf == false)
                    {
                        GetObject((int)Panels.GameResult).gameObject.SetActive(false);
                        GetObject((int)Panels.ConceptPhoto).gameObject.SetActive(true);

                    }
                    else
                        Managers.Game.RoutineExcute();
                }
            );

        //UI 결과
        for (int i = (int)Texts.Perfect_Text; i < (int)Texts.Miss_Text; i++)
            Get<TextMeshProUGUI>(i).text = $"{GameScene.comboArr[i]:N0}";

        Get<TextMeshProUGUI>((int)Texts.SongNameTxt).text = 
            $"{Managers.Game.Stage}차 경연\n{Managers.Game.SongName}";

        Get<TextMeshProUGUI>((int)Texts.ScoreText).text = 
            $"점수\n{GameScene.Score:N0}";

        Get<TextMeshProUGUI>((int)Texts.CommentTxt).text = getReactionText();

        GetImage((int)Imgs.ConceptPhotoImage).sprite
            = Managers.Resource.LoadSprite($"Ilustrates/ConceptPhoto/contest_{Managers.Game.MainCharacter.Name}_");

        GetObject((int)Panels.ConceptPhoto).gameObject.SetActive(false);

        // 현재 스테이지의 컷: Stage 1 → StageCut[0], Stage 2 → StageCut[1], ...
        int currentStage = Managers.Game?.Stage ?? 1;
        int cutIndex = currentStage - 1;
        int currentCut = (cutIndex >= 0 && cutIndex < Managers.Data.Valance.StageCut.Length)
            ? Managers.Data.Valance.StageCut[cutIndex] : 0;
        
        Debug.Log($"현재 베네핏 {Managers.Game.CurBenefit}\n" +
            $"{currentStage}차 탈락컷:{currentCut}");

        return true;
    }

    string getReactionText()
    {
        int grade;
        if (GameScene.Score >= Managers.Data.Valance.MaxScore * 0.9)
            grade = (int)Define.StageAssessmentType.Good;
        else if (GameScene.Score >= Managers.Data.Valance.MaxScore*0.4)
            grade = (int)Define.StageAssessmentType.Normal;
        else
            grade = (int)Define.StageAssessmentType.Bad;

        return Define.StageAssessmentText[grade];
    }

}
