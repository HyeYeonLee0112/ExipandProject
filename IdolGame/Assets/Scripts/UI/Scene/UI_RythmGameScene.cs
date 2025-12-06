using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using TMPro;
using UnityEngine;

public class UI_RythmGameScene : UI_Scene
{
    #region
    enum Texts
    {
        JudgeText,
        ComboText,
        ScoreText
    }

    enum Btns
    {
        Button,
        
    }

    Slider scoreSlider;
    Image Character;

    #endregion

    Sprite[] reactionImages = new Sprite[3]; //캐릭터 반응

    //1변수: 콤보타입(퍼펙, 미스)
    //2변수: 누적 콤보 개수(퍼펙 * 24)
    public static Action<int, int> UpdateScoreAction; 

    public override bool Init()
    {
        //매핑
        Bind<Button>(typeof(Btns));
        Bind<TextMeshProUGUI>(typeof(Texts));
        scoreSlider = Util.FindChild<Slider>(this.gameObject, "Slider", true);
        Character = Util.FindChild<Image>(this.gameObject, "Character", true);

        AddUIEvent(GetButton((int)Btns.Button).gameObject, SkipButtonFunc);

        //리액션 이미지 로드
        reactionImages[0] = Managers.Resource.LoadSprite($"Characters/Reaction/{Managers.Game.MainCharacter.NameKR}_P");
        reactionImages[1] = Managers.Resource.LoadSprite($"Characters/Reaction/{Managers.Game.MainCharacter.NameKR}_G");
        reactionImages[2] = Managers.Resource.LoadSprite($"Characters/Reaction/{Managers.Game.MainCharacter.NameKR}_M");

        if(reactionImages[1] == null)
            Debug.Log($"널이래");

        Reset();

        //점수 UI 갱신 이벤트 구독
        UpdateScoreAction -= UpdateScore;
        UpdateScoreAction += UpdateScore;

        return true;
    }

    void SkipButtonFunc(PointerEventData e)
    {
        GameScene.QuitAction();
    }

    private void Reset()
    {
        GetText((int)Texts.ScoreText).gameObject.SetActive(false);
        GetText((int)Texts.ComboText).gameObject.SetActive(false);
        GetText((int)Texts.JudgeText).gameObject.SetActive(false);

        scoreSlider.value = 0;
        Character.sprite 
            = reactionImages[1];
    }

    void UpdateScore(int comboType, int stack)
    {

        GetText((int)Texts.ScoreText).gameObject.SetActive(true);
        GetText((int)Texts.JudgeText).gameObject.SetActive(true);
        GetText((int)Texts.ComboText).gameObject.SetActive(true);

        GetText((int)Texts.ScoreText).text = $"{GameScene.Score:N0} 점";
        GetText((int)Texts.ComboText).text = $"{stack}";
        GetText((int)Texts.JudgeText).text = $"{(Define.ComboType) comboType}";

        scoreSlider.value = (float)GameScene.Score / (Managers.Data.Valance.MaxScore);

        //캐릭터 리액션
        if(comboType == (int)Define.ComboType.Miss)
            Character.sprite = reactionImages[2];
        else
            Character.sprite = reactionImages[comboType];
    }

    private void OnDestroy()
    {
        // UI가 파괴될 때 이벤트 구독 해제
        UpdateScoreAction -= UpdateScore;
    }
}
