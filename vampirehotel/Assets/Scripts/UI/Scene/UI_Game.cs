using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class UI_Game : MonoBehaviour
{
    private TextMeshProUGUI TimeText;
    private TextMeshProUGUI TimeStateText;

    void Start()
    {
        TextMeshProUGUI[] texts = GetComponentsInChildren<TextMeshProUGUI>();
        if (texts.Length >= 2)
        {
            TimeText = texts[1];
            TimeStateText = texts[0];

        }

    }

    void Update()
    {
        Managers.Game.UpdateTime();

        TimeText.text = $"{Managers.Game.year}/{Managers.Game.month}/{Managers.Game.day}\n{Managers.Game.hour}:{Managers.Game.minute}";
        TimeStateText.text = GetKoreanTimeState();
    }

    private string GetKoreanTimeState()
        //state ÇÑ±Û·Î ¶ç¿ì±â
    {
        //switch (state)
        switch (Managers.Game.timeState)
        {
            case TimeState.morning:
                return "¾ÆÄ§";
            case TimeState.day:
                return "³·";
            case TimeState.evening:
                return "Àú³á";
            default:
                return "¹ã";
        }
    }


}
