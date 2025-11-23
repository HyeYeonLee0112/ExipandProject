using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class UI_SettingPopup : UI_Popup
{
    enum Btns
    {
        TutorialButton,
        SaveButton,
        HomeButton
    }

    enum Sliders
    {
        VolumeSlider,
        BGMSlider,
        SESlider,
    }

    enum Texts
    {
        VolumeText,
        BGMText,
        SEText,
    }

    public override bool Init()
    {
        Bind<Button>(typeof(Btns), true);
        Bind<Slider>(typeof(Sliders), true);
        Bind<TextMeshProUGUI>(typeof(Texts), true);

        Get<Slider>((int)Sliders.VolumeSlider).value 
            = Mathf.Max(Managers.Game.BgmVolume, Managers.Game.EffectVolume) * 100;
        Get<Slider>((int)Sliders.BGMSlider).value = Managers.Game.BgmVolume * 100 ;
        Get<Slider>((int)Sliders.SESlider).value = Managers.Game.EffectVolume * 100;

        GetText((int)Texts.VolumeText).text = $"{Mathf.RoundToInt(Get<Slider>((int)Sliders.VolumeSlider).value)}%";
        GetText((int)Texts.BGMText).text = $"{(int) (Managers.Game.BgmVolume * 100)}%";
        GetText((int)Texts.SEText).text = $"{ (int) (Managers.Game.EffectVolume * 100) }%";

        // 슬라이더 값 변경 이벤트 연결
        Get<Slider>((int)Sliders.VolumeSlider).onValueChanged.AddListener((value) => {
            GetText((int)Texts.VolumeText).text = $"{Mathf.RoundToInt(value)}%";
            
            //전체 볼륨
            Managers.Game.BgmVolume = value / 100.0f;
            Managers.Game.EffectVolume = value / 100.0f;


        });
        Get<Slider>((int)Sliders.BGMSlider).onValueChanged.AddListener((value) => {

            GetText((int)Texts.BGMText).text = $"{Mathf.RoundToInt(value)}%";

            Managers.Game.BgmVolume = value / 100.0f;
        });

        
        Get<Slider>((int)Sliders.SESlider).onValueChanged.AddListener((value) => {
            GetText((int)Texts.SEText).text = $"{Mathf.RoundToInt(value)}%";

            Managers.Game.EffectVolume = value / 100.0f;

        });

        //버튼 기능 달기
        AddUIEvent(GetButton((int)Btns.SaveButton).gameObject,
            (PointerEventData e) => { Managers.Game.SaveGame(); });

        AddUIEvent(GetButton((int)Btns.TutorialButton).gameObject,
            (PointerEventData e) => { Managers.UI.ShowPopupUI<UI_TutorialPopup>(); });

        AddUIEvent(GetButton((int)Btns.HomeButton).gameObject,
            (PointerEventData e) => {
                Managers.UI.ClosePopupUI();
                Managers.UI.ShowPopupUI<UI_AlertPopup>()
                    .Set(Define.AlertContent.GoHome); });
        return true;
    }



}
