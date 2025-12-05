using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SubUI_Stat : UI_Popup
{
    #region 화면 열거 요소
    enum Sliders
    {
        VocalSlider,
        DanceSlider,
        RapSlider,
        ExpressionSlider,
        VisualSlider,
        PersonalitySlider,
    }

    enum Texts
    {
        Name_Text,
        Stat1_Text,
        Benefit_Text,
            
        Vocal_Text,
        Dance_Text,
        Rap_Text,
        Expression_Text,
        Visual_Text,
        Personality_Text,

        Vocal_Value,
        Dance_Value,
        Rap_Value,
        Expression_Value,
        Visual_Value,
        Personality_Value,

    }

    enum Btns
    {
        ExitButton
    }
    enum Imgs
    {
        ProfileImg
    }

    #endregion


    public override bool Init()
    {

        Debug.Log("SubUI_Stat 초기화");

        Bind<Button>(typeof(Btns));
        Bind<Slider>(typeof(Sliders));
        Bind<TextMeshProUGUI>(typeof(Texts));
        Bind<Image>(typeof(Imgs));
            
        AddUIEvent(GetButton((int)Btns.ExitButton).gameObject, GoToHome);

        Reset();

        return true;
    }

    void GoToHome(PointerEventData e)
    {
        UI_Home home = FindObjectOfType<UI_Home>();
        home.togglePanel((int)UI_Home.Objects.BasicPanel);
    }

    void Reset()
    {

        //1. 슬라이더 관련 요소 리셋
        int startTextID = (int)Texts.Vocal_Text;
        int endV = (int)Texts.Personality_Text;
        int startValueID = (int)Texts.Vocal_Value;
        
        for (int i = startTextID; i < endV + 1;  ++i)
        {
            int zeroBasedIdx = i - startTextID;
            GetText(i).text = Define.StatText[zeroBasedIdx]; // 능력치 이름
            GetText(startValueID + zeroBasedIdx).text = Managers.Game.Stats[zeroBasedIdx].ToString(); // 능력치 값
            Get<Slider>(zeroBasedIdx).value = Managers.Game.Stats[zeroBasedIdx]; // 슬라이더 값
        }

        //2. 텍스트 정보 리셋
        GetText((int)Texts.Name_Text).text = Managers.Game.MainCharacter.NameKR;
        GetText((int)Texts.Stat1_Text).text = Managers.Game.MainCharacter.Stat1;
        GetText((int)Texts.Benefit_Text).text = $"이전 누적 투표수\n{Managers.Game.PreBenefit:N0} 표";

        //3. 기타 - 프로필 이미지 로드
        GetImage(0).sprite =
            Managers.Resource.LoadSprite($"Characters/Profiles/{Managers.Game.MainCharacter.Name}");


    }
}
