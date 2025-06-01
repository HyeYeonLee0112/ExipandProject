using System;
using System.IO;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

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
    public int cleaness; //청결도변수명 수정!
    public Customer customer; //입실한 손님
    public Image roomImage; //방 배경

    //룸 클릭했을때 팝업 띄우는 메서드


    
}

[Serializable]
public class GameData{

    #region 1. 호텔
    public int money;
    public int reputation;
    public Room[] rooms;

    #endregion

    //public int hour;
    public int year;
    public int month;
    public int day;

}

public class GameManagerEx
{
    GameData _gameData = new GameData();
    public GameData SaveData 
    { get { return _gameData; } 
        set { _gameData = value; } }

    #region 1. 능력치
    public int _day = 1;

    public int statMaxValue = 100;
    public int personalityMaxValue = 5;


    #endregion

    #region 2. 시간
    private float _delta = 0f;
    public int gameSpeed = 600;//임시
    public TimeState timeState { get; private set; }

    int[] MonthDays = { 0, 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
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
        get { return (int)(_delta/60)%24; }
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

    public void UpdateTime()//시간갱신
    {
        _delta += Time.deltaTime * gameSpeed;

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
        for (int i = 0; i < days; i++)
        {
            day++;
            if (day > MonthDays[month])
            {
                day = 1;
                month++;
                //if (month > 12) 연도 계산인데 필요한지 모르겠음
                //{
                //    month = 1;
                //    year++;
                //}
            }
        }
    }

    void UpdateTimeState()
    {//시간대 갱신
        if (hour >= 8 && hour < 9)
            timeState = TimeState.morning;
        else if (hour >= 9 && hour < 16)
            timeState = TimeState.day;
        else if (hour >= 16 && hour < 20)
            timeState = TimeState.evening;
        else
            timeState = TimeState.night;
    }

    public Room[] rooms
    {
        get { return SaveData.rooms; }
        set { SaveData.rooms = value; }
    }

    #endregion

    #region. 호텔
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
        StartData startData = Managers.Data.Start;

        
        if(startData == null )
        {
            Debug.Log("[GameManagerEx] StartData가 로드되지 않았습니다!");
            return;
        }

        year = startData.year;
        month = startData.month;
        day = 1;
        _delta = 8 * 60f;//시작시간 8시로 설정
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
}
