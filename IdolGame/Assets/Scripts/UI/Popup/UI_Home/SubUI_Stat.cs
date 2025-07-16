using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SubUI_Stat : UI_Popup
{
    #region 화면 열거 요소
    enum SlidersGO
    {
        VocalSlider,
        DanceSlider,
        RapSlider,
        ExpressionSlider,
        VisualSlider,
        PersonalitySlider,
    }

    enum Btns
    {
        ExitButton
    }
    #endregion


    public override bool Init()
    {

        Debug.Log("SubUI_Stat 초기화");

        Bind<Button>(typeof(Btns));
        Bind<GameObject>(typeof(SlidersGO));
        BindNested<Slider>(typeof(SlidersGO), "Slider");
        BindNested<TextMeshProUGUI>(typeof(SlidersGO), "Text (TMP)");

            
        AddUIEvent(GetButton((int)Btns.ExitButton).gameObject,
            (PointerEventData e) => { UI_Home.tabToHome?.Invoke();}
            );

        SliderReset();

        return true;
    }


    //활성화될때마다 시행됨
    private void OnEnable()
    {
        SliderReset();
    }

    void SliderReset()
    {
        for(int i = 0; i < _objects[typeof(Slider)].Length ;  ++i)
        {
            GetText(i).text = Define.StatText[i];
            Get<Slider>(i).value 
                = Managers.Game.Stats[i];

        }
    }
}
