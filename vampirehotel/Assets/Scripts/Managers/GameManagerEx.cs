using System;
using System.IO;
using Unity.VisualScripting;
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

public enum Identity
{
    //손님의 정체성
    Human,
    Vampire,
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
    public const int maxCapacity = 6; //최대 수용 가능 인원/방 수
    public int curCapacity; //현재 수용 가능 인원/방 수
    #endregion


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

    public Room[] rooms
    {
        get { return SaveData.rooms; }
        set { SaveData.rooms = value; }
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

    public int curCapacity
    {
        get { return SaveData.curCapacity; }
        set { SaveData.curCapacity = value; }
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

        //주의: 스타트데이터가 현재 널임
/*        if (startData == null)
        {
            Debug.Log("[GameManagerEx] StartData가 로드되지 않았습니다!");
            return;
        }*/

/*        year = startData.year;
        month = startData.month;*/
        curCapacity = GameData.maxCapacity;
    }
    public void InstantiateCustomer()
    {

        while(curCapacity != 0)
        {
            GameObject customer = Managers.Resource.Instantiate("Customer");
            customer.GetOrAddComponent<CustomerController>();

            --curCapacity;
        }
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
