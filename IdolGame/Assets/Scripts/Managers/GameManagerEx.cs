using System;
using System.IO;
using UnityEngine;
<<<<<<< HEAD
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;
=======
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c

[Serializable]
public enum Record
{
    //커스터마이징 필요
    None,
    Uncheck,
    Done
}

<<<<<<< HEAD
=======

>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
[Serializable]
public class GameData{

    public int stage;
<<<<<<< HEAD
    public int routine;
=======
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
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

<<<<<<< HEAD
    public int Routine
    {
        get { return _gameData.routine; }
        set { _gameData.routine = value; }
    }

=======
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
    public float[] Stats 
    {
        get { return _gameData.Stats; }
        set { _gameData.Stats = value;}
    }
    #endregion

    int maxValue = 100; //능력치 최대값
    int minDelta = 3; //능력치 증분값 최소값
    int maxDelta = 7; //능력치 증분값 최대값+1, 6이라고 보면 됨

<<<<<<< HEAD
    bool didInitData = false;
    public bool DidInitData
    {
        get { return didInitData; }
    }

    public void Init()
    {
        //1. 게임 로드: 이전 저장 데이터 로드
        if(LoadGame() == true)
        {
            Debug.Log("저장된 버전이 있어");

        }
        else
            Debug.Log("저장된 버전이 없어서 새 게임 시작");

        //2. 게임 로드: 새 게임 데이터로 로드
        StartData startData = Managers.Data.Start;
        
=======
    public void Init()
    {
        StartData startData = Managers.Data.Start;

        
        if(startData == null )
        {
            Debug.Log("[GameManagerEx] StartData가 로드되지 않았습니다!");
            return;
        }


>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c

        //startData 초기화
        startData.Stats = new float[(int)Define.StatType.Max];
        Array.Fill(startData.Stats, 0f);

        //***********************
        //_gameData 초기화 : 시작 데이터 복사
<<<<<<< HEAD
        Stage = startData.stage;
        Routine = startData.routine;
        Day = startData.day;
        Stats = new float[(int)Define.StatType.Max];
        Array.Copy(startData.Stats, _gameData.Stats, startData.Stats.Length);


        didInitData = true;

    }

/*    public static void Init()
    {
        if (s_instance == null)
        {
            GameObject go = GameObject.Find("@Managers");
            if (go == null)
                go = new GameObject { name = "@Managers" };

            s_instance = Utils.GetOrAddComponent<Managers>(go);
            DontDestroyOnLoad(go);

            s_instance._data.Init();
            s_instance._sound.Init();
            s_instance._game.Init();
        }
    }*/

    public void RoutineExcute()
    {
        //2주 동안 진행되는 루틴 다루는 메서드
        switch (Routine)
        {
            case (int)Define.Routine.Training1:
                Managers.UI.CloseSceneUI();
                Managers.UI.ShowSceneUI<UI_Training>();
                ++Routine;
                break;

            case (int)Define.Routine.Weekend:
                Managers.UI.CloseSceneUI();
                Managers.UI.ShowSceneUI<UI_Home>();
                ++Routine;
                break;

            case (int)Define.Routine.Trainging2:
                //씬체인지
                Managers.Scene.LoadScene(Define.Scene.RythmGameScene);
                ++Routine;
                break;

            case (int)Define.Routine.RythmGame:
                //엔딩 분기 판단 필요


                Routine = (int)Define.Routine.Training1;
                ++Stage;


                Managers.Scene.LoadScene(Define.Scene.GameScene);


                break;
        }
=======
        _gameData.stage = startData.stage;
        _gameData.day = startData.day;
        _gameData.Stats = new float[(int)Define.StatType.Max];
        Array.Copy(startData.Stats, _gameData.Stats, startData.Stats.Length);


        Debug.Log($"스탯 개수: {SaveData.Stats.Length}");
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c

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
