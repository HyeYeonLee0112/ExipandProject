using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

//변화 1. 모노비헤비어 말고 UI_Scene을 상속받음
public class UI_Game : UI_Scene
{
    //변화 2. 기존 UI요소를 enum 열거형으로 관리
    /*    private TextMeshProUGUI TimeText;
        private TextMeshProUGUI TimeStateText;*/
    #region UI요소
    enum Texts
    {
        TimeText,
        TimeStateText
    }
    #endregion

    //연희님에게: 클래스를 보면 오버라이딩한 이닛함수는 Start 내부에 있음
    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        /* 바인딩하기: 
         * 이 UI_Game 프리팹 산하의 게임 오브젝트를 탐색하면서 
         * 열거형에 나열한 이름과 같고, <TextMeshProUGUI>컴포는트를 가진 
         * GO를 클래스의 딕셔너리 내부에 넣기)
        
        *참고로 딕셔너리가 이 클래스에 안보이는건 
        상속받은 조상 UI_Base에 작성했기 때문.
        이 클래스에는 사실 안보이는 별도의 딕셔너리가 존재함.

        숙지 완료한 부분은 삭제 요망
         */
        /* 바인딩은 아래 코드와 비슷한 기능을 한다고 볼 수 있다. 
        TextMeshProUGUI[] texts = GetComponentsInChildren<TextMeshProUGUI>();
        if (texts.Length >= 2)
        {
            TimeText = texts[1];
            TimeStateText = texts[0];

        }*/
        Bind<TextMeshProUGUI>(typeof(Texts));

        /* Get:  데이터 접근(사실 상 그냥 겟셋함수의 겟임)
        바인딩을 해서 이 클래스의 딕셔너리엔 UI요소가 채워짐
        이때 겟을 쓰면 이 딕셔너리에 접근할 수 있게 됨.

        게임 시작하는 초기에는 초기값이 있어야 함
        그래서 바인딩한 후 겟을 통해 값들을 할당하고 있음.

        이전에 작성한 코드 이 2줄과 같은 기능을 한다.
        TimeText.text = $"{Managers.Game.year}/{Managers.Game.month}/{Managers.Game.day}\n{Managers.Game.hour}:{Managers.Game.minute}";
        TimeStateText.text = GetKoreanTimeState();
        */
        GetText((int)Texts.TimeText).text = $"{Managers.Game.year}/{Managers.Game.month}/{Managers.Game.day}\n{Managers.Game.hour}:{Managers.Game.minute}";
        GetText((int)Texts.TimeStateText).text = GetKoreanTimeState();

        return true;

    }




    void Update()
    {
        //ui에서는 UI기능, 즉 데이터를 보여주고 상호작용하는 기능에만 집중해야 한다.
        //시간을 업데이트 시키는 코드는 게임 핵심 로직이기에 다른 스크립트 즉 매니저스나 그런데서 수행되어야 한다.
        //Managers.Game.UpdateTime();

        GetText((int)Texts.TimeText).text = $"{Managers.Game.year}/{Managers.Game.month}/{Managers.Game.day}\n{Managers.Game.hour}:{Managers.Game.minute}";
        GetText((int)Texts.TimeStateText).text = GetKoreanTimeState();

    }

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
