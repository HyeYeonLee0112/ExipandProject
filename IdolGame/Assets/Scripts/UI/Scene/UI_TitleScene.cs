using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UI_TitleScene : UI_Scene
{
    #region Enum
    enum Btns
    {
        StartButton,
        SettingButton,
        LoadButton,
        ExitButton,
    }

    enum Panels
    {
        SettingPanel,
        LoadPanel,
    }

    enum Sliders
    {
        VolumeSlider,
        BGMSlider,
        SESlider,
    }

    enum Texts
    {
        TitleText,
        VolumeText,
        BGMText,
        SEText,
    }
    #endregion

    public override bool Init()
    {
        Debug.Log("UI_TitleScene  Init");

        Bind<Button>(typeof(Btns), true);
        Bind<GameObject>(typeof(Panels), true);
        Bind<Slider>(typeof(Sliders), true);
        Bind<TextMeshProUGUI>(typeof(Texts), true);
        BindNested<TextMeshProUGUI>(typeof(Btns), "Text (TMP)", true);

        for (int i = 0; i < Define.StartSceneText.Length ; ++i)
            GetText(i).text = Define.StartSceneText[i];


        //설정 패널 비성활성
        GetObject((int)Panels.LoadPanel).SetActive(false);
        GetObject((int)Panels.SettingPanel).SetActive(false);



        for (int i = 0; i < Util.GetEnumSize<Sliders>(); ++i)
        {
            Get<Slider>(i).value = 100f; //슬라이더 100으로
        }



        //AddUIEvent(GetButton(0).gameObject,StartButton);
        AddUIEvent(GetButton((int)Btns.StartButton).gameObject,StartButton);
        AddUIEvent(GetButton((int)Btns.SettingButton).gameObject, SettingButton);
        AddUIEvent(GetButton((int)Btns.ExitButton).gameObject, ExitButton);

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
        return true;
    }

    #region 버튼 함수
    void StartButton(PointerEventData e) {
        Debug.Log("시작 버튼");

        Managers.UI.CloseSceneUI();
        Managers.UI.ShowSceneUI<UI_StoryScene>();

    }
    
    void SettingButton(PointerEventData e)
    {
        GetObject((int)Panels.SettingPanel).SetActive(true);
    }
    void LoadButton(PointerEventData e)
    {
        GetObject((int)Panels.LoadPanel).SetActive(true);

    }


    void ExitButton(PointerEventData e)
    {
        GetObject((int)Panels.SettingPanel).SetActive(false);
    }
    #endregion
}
