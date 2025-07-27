using System;
using System.IO;
using UnityEngine;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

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
    public int routine;
    public int day;

    public float[] Stats;
    public float stress;
    
    public _CharacterData Character;

    public SongData Song;

}

public class GameManagerEx
{
    GameData _gameData = new GameData();
    
    #region Settings
    private float _bgmVolume = 1f;
    private float _effectVolume = 1f;

    public float BgmVolume
    {
        get { return _bgmVolume; }
        set { _bgmVolume = value; }
    }

    public float EffectVolume
    {
        get { return _effectVolume; }
        set { _effectVolume = value; }
    }
    #endregion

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

    public int Routine
    {
        get { return _gameData.routine; }
        set { _gameData.routine = value; }
    }

    public float[] Stats 
    {
        get { return _gameData.Stats; }
        set { _gameData.Stats = value;}
    }
    
    public float Stress
    {
        get { return _gameData.stress; }
        set { _gameData.stress = value; }
    }

    public SongData Song
    {
        get { return _gameData.Song; }
        set { _gameData.Song = value; }
    }

    public _CharacterData Character
    {
        get { return _gameData.Character; }
        set { _gameData.Character = value; }
    }
    #endregion

    int maxValue = 100; //능력치 최대값
    int minDelta = 3; //능력치 증분값 최소값
    int maxDelta = 7; //능력치 증분값 최대값+1, 6이라고 보면 됨

    const int routinePeriod = 21; // 루틴동안의 기간(일수)
    const int weekDayDelta = 5; // 평일 일수
    const int weekEndDayDelta = 2; // 주말 일수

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
            //저장된 버전 데이터 덮어 쓰기

        }
        else
        {
            Debug.Log("저장된 버전이 없어서 새 게임 시작");
            StartNewGame();

        }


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
        Debug.Log($"[GameManager] 루틴 실행 시작 - 현재 루틴: {(Define.Routine)Routine}, Day: {Day}");

        switch (Routine)
        {
            case (int)Define.Routine.Week1:
                Managers.UI.CloseSceneUI();
                Managers.UI.ShowSceneUI<UI_Ranking>();
                Day -= weekDayDelta;
                ++Routine;
                break;

            case (int)Define.Routine.Ranking:
            case (int)Define.Routine.Story:
                Managers.UI.CloseSceneUI();
                Managers.UI.ShowSceneUI<UI_Home>();
                Day -= weekEndDayDelta;
                ++Routine;
                break;

            case (int)Define.Routine.Week2:
                Managers.UI.CloseSceneUI();
                Managers.UI.ShowSceneUI<UI_StoryScene>();
                Day -= weekDayDelta;
                ++Routine;
                break;

            case (int)Define.Routine.Week3:
                Managers.Scene.ChangeScene(Define.Scene.RythmGameScene);
                Managers.UI.CloseSceneUI();
                Managers.UI.ShowSceneUI<UI_RythmGameScene>();
                Day -= weekDayDelta;
                ++Routine;
                break;

            case (int)Define.Routine.RythmGame:
                Routine = (int)Define.Routine.Week1;
                ++Stage;
                Day = routinePeriod; // 루틴동안의 기간(일수)로 초기화

                Managers.Scene.ChangeScene(Define.Scene.GameScene);
                Managers.UI.CloseSceneUI();
                Managers.UI.ShowSceneUI<UI_Home>();
                break;
        }
        Debug.Log($"[GameManager] 현재 루틴: {(Define.Routine)Routine}, Day: {Day}");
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

    void StartNewGame()
    {
        //2. 게임 로드: 새 게임 데이터로 로드
        StartData startData = Managers.Data.Start;

        //startData 초기화
        startData.Stats = new float[(int)Define.StatType.Max];
        Array.Fill(startData.Stats, 0f);

        //***********************
        //_gameData 초기화 : 시작 데이터 복사
        Stage = startData.stage;
        Routine = startData.routine;
        //Day = startData.day;
        Day = routinePeriod;
        Stats = new float[(int)Define.StatType.Max];
        Array.Copy(startData.Stats, _gameData.Stats, startData.Stats.Length);

    }
}
