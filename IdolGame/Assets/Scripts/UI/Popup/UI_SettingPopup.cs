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

        for (int i = 0; i < Util.GetEnumSize<Sliders>(); ++i)
        {
            Get<Slider>(i).value = 100f; //슬라이더 100으로
        }

        // 슬라이더 값 변경 이벤트 연결
        Get<Slider>((int)Sliders.VolumeSlider).onValueChanged.AddListener((value) => {
            GetText((int)Texts.VolumeText).text = $"{Mathf.RoundToInt(value)}%";
            // 여기에 전체 볼륨 조절 코드 추가
        });
        Get<Slider>((int)Sliders.BGMSlider).onValueChanged.AddListener((value) => {
            GetText((int)Texts.VolumeText).text = $"{Mathf.RoundToInt(value)}%";
            // 여기에 BGM 볼륨 조절 코드 추가
        });
        Get<Slider>((int)Sliders.SESlider).onValueChanged.AddListener((value) => {
            GetText((int)Texts.VolumeText).text = $"{Mathf.RoundToInt(value)}%";
            // 여기에 효과음 볼륨 조절 코드 추가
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
