using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class UI_Game : MonoBehaviour
{
    private TextMeshProUGUI TimeText;
    private TextMeshProUGUI TimeStateText;

    void Start()
    {
        //이러한 방식을 사용한 이유가 무엇인지 물어보기!
        //단점: UI프리팹을 수정하면서 순서가 바뀌면 인덱스 다 다르게 해줘야 함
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
        // 시간 흐름에 따라 시간대 갱신
        //string state = Managers.Game.timeState.ToString();

        TimeText.text = $"{Managers.Game.year}/{Managers.Game.month}/{Managers.Game.day}\n{Managers.Game.hour}:{Managers.Game.minute}";
        //TimeStateText.text = GetKoreanTimeState(state);
        TimeStateText.text = GetKoreanTimeState();
    }

    /* 확인 요망
     매개변수 없게 수정하고 이전 버전 주석 처리했음
     판정 요소로 Managers.Game.timeState 하나밖에 없어서
     state라는 변수에 담아서 건넬 필요가 없음.

    팁: 매개변수 있는 건 코드 상 유사한 여러가지 요소에 대해 동일한 코드가 처리가 작동해야 할 때 씀
    P.S: 주석 처리된 부분 확인하고 숙지&문제 없는 것이 확인되면 주석처리한 이전 버전 삭제하기
     */


    //private string GetKoreanTimeState(state).. 수정하다가 매개변수 시그니처 까먹었어요 
    private string GetKoreanTimeState()
        //state 한글로 띄우기
    {
        //switch (state)
        switch (Managers.Game.timeState)
        {
            case TimeState.morning:
                return "아침";
            case TimeState.day:
                return "낮";
            case TimeState.evening:
                return "저녁";
            default:
                return "밤";
        }
    }


}
