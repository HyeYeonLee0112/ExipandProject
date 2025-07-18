using TMPro;
using UnityEngine;

public class UI_Time : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI TimeText;
    private TimeManager timeManager;

    void Start()
    {
        timeManager = Managers.Time;
        timeManager.InitTime();
    }

    void Update()
    {
        timeManager.SimulateTime();
        timeManager.EventCheck();
        if (timeManager == null || TimeText == null) return;
        //월, 일, 시간, 분까지 UI에 표시하기
        TimeText.text = $"{timeManager.month}.{timeManager.day} - {timeManager.hour.ToString("D2")}:{timeManager.minute.ToString("D2")}";
    }

}
