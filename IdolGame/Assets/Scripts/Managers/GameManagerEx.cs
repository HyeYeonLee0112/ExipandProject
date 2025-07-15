using System;
using System.IO;
using UnityEngine;

[Serializable]
public enum Record
{
    //커스터마이징 필요
    None,
    Uncheck,
    Done
}


[Serializable]
public class GameData{

    public int stage;
    public int day;

    public float[] Stats;
    #region 능력치

    public int Vocal;
    public int Dance;
    public int Rap;
    public int Expression;
    public int Visual;
    public int Personality;
    #endregion

}

public class GameManagerEx
{
    GameData _gameData = new GameData();
    public GameData SaveData 
    { 
        get { return _gameData; } 
        set { _gameData = value; } 
    }

    public int gameSpeed = 1;//임시 
    /*    public int statMaxValue = 100;
    public int personalityMaxValue = 5;*/
    public int day
    {
        get { return _gameData.day; }
        set { _gameData.day = value; }
    }

    #region 1. 능력치
    public int Vocal
    {
        get { return _gameData.Vocal; }
        set { _gameData.Vocal = value; }

    }

    public int Dance
    {
        get { return _gameData.Dance; }
        set { _gameData.Dance = value; }
    }

    public int Rap
    {
        get { return _gameData.Rap; }
        set { _gameData.Rap = value; }
    }

    public int Expression
    {
        get { return _gameData.Expression; }
        set { _gameData.Expression = value; }
    }

    public int Visual
    {
        get { return _gameData.Visual; }
        set { _gameData.Visual = value; }
    }

    public int Personality
    {
        get { return _gameData.Personality; }
        set { _gameData.Personality = value; }
    }

    public float[] Stats = {
            //SaveData.Dance,
        };
    #endregion




    public void Init()
    {
        StartData startData = Managers.Data.Start;

        
        if(startData == null )
        {
            Debug.Log("[GameManagerEx] StartData가 로드되지 않았습니다!");
            return;
        }

        //능력 초기화
        for (int i = 0; i < Stats.Length; i++)
        {
            startData.Stats[i] = 15;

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
