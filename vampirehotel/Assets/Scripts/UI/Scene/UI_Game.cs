using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Game : MonoBehaviour
{
    private TextMeshProUGUI TimeText;
    private TextMeshProUGUI TimeStateText;

    void Start()
    {
        Managers.Time.InitTime();
        TextMeshProUGUI[] texts = GetComponentsInChildren<TextMeshProUGUI>();
        if (texts.Length >= 2)
        {
            TimeText = texts[0];
            TimeStateText = texts[1];
        }
    
    }

    // Update is called once per frame
    void Update()
    {
        Managers.Time.SimulateTime();
        // ½Ã°£ Èå¸§¿¡ µû¶ó ½Ã°£´ë °»½Å
        int hour = Managers.Game.hour;
        int minute = Managers.Game.minute;
        string state = Managers.Time.state.ToString();

        TimeText.text = $"{Managers.Game.year}/{Managers.Game.month}/{Managers.Game.day}\n{hour:D2}:{minute:D2}";
        TimeStateText.text = GetKoreanTimeState(Managers.Time.state);
    }
    private string GetKoreanTimeState(TimeState state)
        //state ÇÑ±Û·Î ¶ç¿ì±â
    {
        switch (state)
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
