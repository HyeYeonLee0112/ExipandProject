using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SubUI_Stat : UI_Popup
{
    enum SlidersGO{
        VocalSlider,
        DanceSlider,
        RapSlider,
        ExpressionSlider,
        VisualSlider,
        PersonalitySlider,
    }

    public override bool Init()
    {
        Bind<GameObject>(typeof(SlidersGO));
        BindNested<Slider>(typeof(SlidersGO));
        BindNested<TextMeshProUGUI>(typeof(SlidersGO));

        SliderReset();

        return true;
    }

    void SliderReset()
    {


        for(int i = 0; i < Util.GetEnumSize<SlidersGO>();  ++i)
        {
            Get<Slider>(i).value = Managers.Game.Stats[i];
            GetText(i).text = Define.StatText[i];
            //GetText()
        }
    }
}
