using System;
using System.IO;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;


#region 데이터 구조 모음
[Serializable]
public enum Record
{
    //커스터마이징 필요
    None,
    Uncheck,
    Done
}

public enum Indentity
{
    //손님의 정체성
    human,
    vampire,
}
public enum TimeState
{
    //시간대
    morning,
    day,
    evening,
    night
}


public class Customer {
    public Indentity indentity;
    public string name;
    public Room room; //할당받은 방
    public int satisfy; //만족도
    //단서 배열 => 단서 enum or class


    //손님이 아침에 등장
    //손님을 특정 룸에 할당하는 메서드


    //손님이 밤에 퇴장


    //낮 행동
    //손님이 요청하는 메서드


    //저녁 행동
    //손님이 자율적으로 돌아가는.. 메서드?

}

public class Room
{
    public int ID; //고유번호
    public int cleaness; //청결도 변수명 수정!
    public Customer customer; //입실한 손님
    public Image roomImage; //방 배경

    //룸 클릭했을때 팝업 띄우는 메서드


    
}

#endregion

[Serializable]
public class GameData{

    #region 1. 호텔
    public int money;
    public int reputation;
    public Room[] rooms;

    #endregion

    public int year;
    public int month;
    public int day;

    public int hour; //년월일 + 시간 단위 저장

}

public class GameManagerEx
{
    GameData _gameData = new GameData();
    public GameData SaveData 
    { get { return _gameData; } 
        set { _gameData = value; } }

    const int startHour = 8; //시작 시간 8시로 설정
    private float _delta = 0f;
    public int gameSpeed = 1;//임시 


    #region 1. 능력치
    public int _day = 1;

    public int statMaxValue = 100;
    public int personalityMaxValue = 5;


    #endregion

    #region 2. 시간

    public TimeState timeState 
        { get; private set; }

    public int day
    {
        get { return SaveData.day; }
        set { SaveData.day = value; }
    }

    public int month
    {
        get { return SaveData.month; }
        set { SaveData.month = value; }
    }
    public int year
    {
        get { return SaveData.year; }
        set { SaveData.year = value; }
    }

    public int hour//시 계산
    {
        get { return startHour + (int)(_delta/60)%24; }
        set { }
            //int totalMinutes = value * 60 + minute;
            //_delta = totalMinutes;
            //SaveData.hour = value; 없애는게 낫대서 주석처리해봄
    }
    public int minute//분 계산
    {
        get { return (int)_delta % 60; }
        set { }
            //int totalMinutes = hour * 60 + value;
            //_delta = totalMinutes; }
    }
    #endregion

    #region 3. 호텔

    public int money
    {
        get { return SaveData.money; }
        set { SaveData.money = value; }
    }


    public int reputation
    {
        get { return SaveData.reputation; }
        set { SaveData.reputation = value; }
    }

    public Room[] rooms
    {
        get { return SaveData.rooms; }
        set { SaveData.rooms = value; }
    }
    #endregion

    #region 4. 기타
    public static int maxStat
    {
        get { return maxStat; }
        set { maxStat = value; }
    }
    #endregion

    public void Init()
    {

        /*Init 메서드 설명: 게임 시작 시 게임 데이터를 초기화해야 함
        예를 들어 저장한 버전1은 4월 3일 데이터, 
        저장 버전2는 6월 5일 데이터인 경우
        플레이어가 어느 버전을 로드해서 플레이 할 지 결정하면
        그 데이터에 대한 버전이 startData로 불러와서 
        그 startData를 현재 GameManager에서 돌아가는 코드에 덮어씀
         */

        //나중에 스타트 데이터 나중에 추가해야 함
        StartData startData = Managers.Data.Start;
              
        if(startData == null )
        {
            Debug.Log("[GameManagerEx] StartData가 로드되지 않았습니다!");
            //return;
        }

        /*
        year = startData.year;
        month = startData.month;*/

        //이건 하드코딩이지만, 일단 이렇게 해둠.. 나중에 위처럼 startData로 교체 필요

        year = 1592;
        month = 1;
        day = 1;
        _delta = 0;
        timeState = TimeState.morning;

    }

    #region Save&Load

    public void SaveGame()
    {
        string jsonStr = JsonUtility.ToJson(Managers.Game.SaveData);
        if (!File.Exists(Managers.savePath))
        {
            Debug.Log($"경로: {Managers.savePath}");
            Debug.LogWarning("[WARNING] 파일이 존재하지 않음. 기본 데이터 생성 중...");

            string defaultJson = "{}"; // 기본 JSON 값
            File.WriteAllText(Managers.savePath, defaultJson);
        }

        File.WriteAllText(Managers.savePath, jsonStr);
        Debug.Log($"Save Game Completed : {Managers.savePath}");

    }

    public bool LoadGame()
    {
        //로드했던 파일 유무가 있는지 반환함
        if (File.Exists(Managers.savePath) == false)
            return false;

        //저장했던 파일이 있으면
        string fileStr = File.ReadAllText(Managers.savePath);
        GameData data = JsonUtility.FromJson<GameData>(fileStr);
        if(data != null )
        {
            Managers.Game.SaveData = data;
        }

        Debug.Log($"Save Game Loaded : {Managers.savePath}");
        return true;
    }
    #endregion

    //혜연: 메서드와 필드 위치 분리해야 보기 편함
    public void UpdateTime()//시간갱신
    {
        _delta += Time.deltaTime * gameSpeed * Managers.Instance.GameSpeed;
        /*맨 뒤에 붙인 Managers.Instance.GameSpeed: 
        인스펙터창에서 속도조절해가며 디버깅 해면 편함
        배포시 삭제 or 1로 조정함
         */

        int totalMinutes = (int)_delta;
        int currentDay = totalMinutes / (60 * 24);//며칠지났는지 계산

        if (currentDay > 0)//하루 이상 지났는가
        {
            _delta -= currentDay * 60 * 24;
            AdvanceDays(currentDay);
        }

        UpdateTimeState();
    }

    void AdvanceDays(int days)//날짜변경
    {
        int[] MonthDays = { 0, 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
        //혜연: 이 메서드에서만 쓰는 배열이라서 이 메서드 안으로 옮겼어요.
        //제가 전에 잘못 피드백한 부분이에요 죄숑합니다

        for (int i = 0; i < days; i++)
        {
            day++;
            if (day > MonthDays[month])
            {
                day = 1;
                month++;

                /*년이 바뀌면 month를 다시 1로 데려와야 배열 탐색 가능
                근데 month도 시분초처럼 %로 바꿀 수 있을 것같긴 하지만 보류
                 */
                if (month > 12)
                {
                    month = 1;
                    year++;
                }
            }
        }
    }

    void UpdateTimeState()
    {//시간대 갱신

        //하드코딩 지양해야 함
        //이런 숫자 8같은건 나중에 기획중 변경이 잦으니
        //상단에 상수 변수(const)로 적어두고 
        //숫자 말고 변수명으로 바꾸는 것이 좋음 
        //Ex. morningStartTime = 8; morningEndTime = 9;
        //if (hour >= morningStartTime && hour < morningEndTime)


        if (hour >= 8 && hour < 9)
            timeState = TimeState.morning;
        else if (hour >= 9 && hour < 16)
            timeState = TimeState.day;
        else if (hour >= 16 && hour < 20)
            timeState = TimeState.evening;
        else
            timeState = TimeState.night;
    }
}
