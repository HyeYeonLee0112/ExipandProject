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

    #region _gameData의 getter&setter

    public int Stage
    {
        get { return _gameData.stage; }
        set { _gameData.stage = value; }
    }

    public int Day
    {
        get { return _gameData.day; }
        set { _gameData.day = value; }
    }

    public float[] Stats 
    {
        get { return _gameData.Stats; }
        set { _gameData.Stats = value;}
    }
    #endregion

    int maxValue = 100; //능력치 최대값
    int minDelta = 3; //능력치 증분값 최소값
    int maxDelta = 7; //능력치 증분값 최대값+1, 6이라고 보면 됨

    bool didInitData = false;
    public bool DidInitData
    {
        get { return didInitData; }
    }

    public void Init()
    {
        StartData startData = Managers.Data.Start;

        
        if(startData == null )
        {
            Debug.Log("[GameManagerEx] StartData가 로드되지 않았습니다!");
            return;
        }



        //startData 초기화
        startData.Stats = new float[(int)Define.StatType.Max];
        Array.Fill(startData.Stats, 0f);

        //***********************
        //_gameData 초기화 : 시작 데이터 복사
        _gameData.stage = startData.stage;
        _gameData.day = startData.day;
        _gameData.Stats = new float[(int)Define.StatType.Max];
        Array.Copy(startData.Stats, _gameData.Stats, startData.Stats.Length);


        Debug.Log($"현재 스테이지: {Stage}");
        Debug.Log($"스탯 개수: {SaveData.Stats.Length}");

        didInitData = true;

    }

    public float Training(int statType)
    {
        
        //별명
        ref float stat = ref Stats[statType];

        //도입 체크
        if (stat > maxValue)
            return maxValue;

        //증가율 랜덤
        float value = UnityEngine.Random.Range(minDelta, maxDelta);

        Debug.Log($"{(Define.StatType)statType} : {stat} += {value}");

        //능력치 증가
        stat += value;

        //게임 로직 상 예외처리
        if (stat >= maxValue)
            stat = maxValue;

        return stat;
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
