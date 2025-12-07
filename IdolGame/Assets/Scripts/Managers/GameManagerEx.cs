using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class GameData{

    public int stage;
    public int routine;
    public int week;
    public int month;    // 월 (1-12)
    public int day;      // 일 (1-31)
    
    // 스토리 라운드(스토리 씬이 등장한 횟수 기반)
    public int storyStage;

    public int preBenefit; //이전 스테이지의 베네핏
    public int curBenefit; //현재까지의 베네핏
    public float[] Stats; //능력치 배열
    public float stress;

    public float _bgmVolume = 0.5f;
    public float _effectVolume = 0.5f;

    public List<int> PlayableSong; //플레이 가능한 곡 목록
    
    public _CharacterData Character;

    public int songID = 1; 

    public bool hasCompletedOnboarding = false; // 캐릭터 설정 및 튜토리얼 완료 여부 (초기값 false)
    public bool didEnd = false;


}

public class GameManagerEx
{
    GameData _gameData = new GameData();

    public GameData SaveData 
    { 
        get { return _gameData; } 
        set { _gameData = value; } 
    }

    #region _gameData의 getter&setter
    public float BgmVolume
    {
        get { return _gameData._bgmVolume; }
        set
        {
            //Debug.Log($"브금 크기: {value}");
            _gameData._bgmVolume = value;
            Managers.Sound.SetVolume(_gameData._bgmVolume, Define.Sound.Bgm);
        }
    }

    public float EffectVolume
    {
        get { return _gameData._effectVolume; }
        set
        {
            _gameData._effectVolume = value;
            Managers.Sound.SetVolume(_gameData._effectVolume, Define.Sound.Effect);
        }
    }

    public int Stage
    {
        get { return _gameData.stage; }
        set {
            //Debug.Log($"스테이지 {value}로 설정");
            _gameData.stage = value; }
    }

    public int Week
    {
        get { return _gameData.week; }
        set { _gameData.week = value; }
    }

    public int Routine
    {
        get { return _gameData.routine; }
        set { _gameData.routine = value; }
    }

    // 스테이지(리듬게임/경연 기준)와 별개로 스토리 회차를 추적
    public int StoryStage
    {
        get { return _gameData.storyStage; }
        set { _gameData.storyStage = value; }
    }

    public int Month
    {
        get { return _gameData.month; }
        set { _gameData.month = Mathf.Clamp(value, 1, 12); } // 1-12 범위로 제한
    }

    public int Day
    {
        get { return _gameData.day; }
        set { _gameData.day = Mathf.Clamp(value, 1, 31); } // 1-31 범위로 제한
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

    public int SongID
    {
        get { return _gameData.songID; }

        set { _gameData.songID = value; }
    } 

    public String SongName
    {
        get
        {
            Debug.Log($"현재 경연곡: {Managers.Data.Songs[_gameData.songID].Name}");
            return Managers.Data.Songs[_gameData.songID].Name; 
        }
    }

    public _CharacterData MainCharacter
    {
        get { return _gameData.Character; }
        set { _gameData.Character = value; }
    }

    public int PreBenefit
    {
        get { return _gameData.preBenefit; }
        set { _gameData.preBenefit = value; }
    }

    public int CurBenefit
    {
        get { return _gameData.curBenefit; }
        set { _gameData.curBenefit = value; }
    }

	public bool HasCompletedOnboarding
	{
		get { return _gameData.hasCompletedOnboarding; }
		set { _gameData.hasCompletedOnboarding = value; }
	}

    public bool DidEnd
    {
        get { return _gameData.didEnd; }
        set { _gameData.didEnd = value; }
    }

    public List<int> PlayableSong
    {
        get { return _gameData.PlayableSong; }
        set { _gameData.PlayableSong = value; }
    }
    #endregion

    public bool didStart = false;
    public int EndRountine = 0;

    int[] subjects = new int[5]; //수업
    public int[] Subjects
    {
        get { return subjects; }
        set { subjects = value; }
    }

    int maxValue = 100; //능력치 최대값

    const int routinePeriod = 3; // 루틴동안의 기간(주수)
    const int weekDelta = 1; // 평일

    bool didInitData = false;
    public bool DidInitData
    {
        get { return didInitData; }
    }

    // n일 후로 날짜를 변경하는 메서드
    public void AddDays(int n)
    {
        int daysInMonth = 31; // 간단하게 31일로 가정

        int newDay = Day + n;
        int newMonth = Month;

        while (newDay > daysInMonth)
        {
            newDay -= daysInMonth;
            newMonth++;
            if (newMonth > 12)
                newMonth = 1;
        }

        Day = newDay;
        Month = newMonth;
    }


    public void Init()
    {
/*        //1. 게임 로드: 이전 저장 데이터 로드
        if(LoadGame() == true)
        {
            Debug.Log("저장된 버전이 있음");
            //저장된 버전 데이터 덮어 쓰기

        }
        else
        {
            Debug.Log("저장된 버전이 없어서 새 게임 시작");
            StartNewGame();

        }*/


        //2. 개발모드
        if (Managers.Instance.주인공_테스트 == true)
            MainCharacter = Managers.Data.Characters[(int)Managers.Instance.캐릭터];

        didInitData = true;

    }

    public void RoutineExcute()
    {
        Managers.UI.CloseSceneUI();
        Managers.UI.ClosePopupUI();

        if (Managers.Game.Stage == 5)
        {
            Debug.Log("엔딩");
            switch (Routine)
            {
                case 0:
                        ++Routine;
                        // 5회차 메인스토리 (6001부터 시작, 공통→캐릭터)
                        // StoryStage = 6일 때 5회차 스토리 (6001부터)
                        Managers.Story.UpdateRoundBasedID();
                        Managers.Story.ReloadCommonStoryForCurrentRound();
                        Managers.UI.ShowSceneUI<UI_StoryScene>();
                break;  

                case 1:
                    ++Routine;

                    //베네핏 최종 결산
                    for(int i = 0; i< Managers.Game.Stats.Length; ++i)
                    {
                        PreBenefit += (int) Managers.Game.Stats[i];

                    }

                    //최종 데뷔 순위발표식
                    Managers.UI.ShowSceneUI<UI_Ranking>();
                break;

                case 2:
                    ++Routine;
                    // 순위발표식 후 스토리 (데뷔 성공/실패 분기)
                    // 탈락: 8001, 데뷔: 7001
                    bool isDebutSuccess = !Managers.Rank.IsPlayerEliminated();
                    if (isDebutSuccess)
                    {
                        // 데뷔 성공 스토리 (7001)
                        Managers.Story.StartStoryWithID(7001);
                    }
                    else
                    {
                        // 데뷔 실패 스토리 (탈락 스토리 8001)
                        Managers.Story.StartStoryWithID(8001);
                    }
                    Managers.UI.ShowSceneUI<UI_StoryScene>();
                    break;


                case 3:
                    //엔딩크레딧
                    Managers.UI.ShowSceneUI<UI_End>();
                    break;
            }


        }
        else
        {
            switch (Routine)
            {
                case (int)Define.Routine.Week1:

                    if (Managers.Game.Stage == 1)
                    {
                        Debug.Log($"1스테이지에는 랭킹 발표x");
                        Routine = (int)Define.Routine.SelectSong;
                        goto case (int)Define.Routine.SelectSong;

                    }
                    else
                    {

                        ++Routine;
                        PreBenefit = CurBenefit;
                        // 순위 발표식은 현재 완료한 경연의 결과를 보여주므로, 현재 경연의 컷을 표시
                        // Stage 2일 때는 1차 경연 결과를 보여주므로 StageCut[0] 사용
                        int completedStage = Managers.Game?.Stage ?? 1;
                        int cutIndex = completedStage - 2; // 완료한 경연의 컷 인덱스
                        int completedCut = (cutIndex >= 0 && cutIndex < Managers.Data.Valance.StageCut.Length)
                            ? Managers.Data.Valance.StageCut[cutIndex] : 0;
                        
                        Debug.Log($"공개된 나의 베네핏 {PreBenefit}\n" +
                            $"{completedStage - 1}차 무대컷: {completedCut}");
                        Managers.UI.ShowSceneUI<UI_Ranking>();

                    }

                    break;

                case (int)Define.Routine.Ranking:
                    if (Managers.Game.Stage != 1)
                        Managers.UI.ShowSceneUI<UI_SelectSong>();
                    else
                    {
                        Debug.Log($"1스테이지에는 랭킹 발표x");
                        goto case (int)Define.Routine.SelectSong;
                    }
                    ++Routine;

                    break;

                case (int)Define.Routine.SelectSong:
                case (int)Define.Routine.Story:
                    Managers.UI.ShowSceneUI<UI_Home>();
                    Week -= weekDelta;
                    // 주차가 줄어들 때 날짜를 7일 진행
                    AddDays(7);
                    ++Routine;
                    break;

                case (int)Define.Routine.Week2:
                    Managers.UI.ShowSceneUI<UI_StoryScene>();
                    ++Routine;
                    break;

                case (int)Define.Routine.Week3:
                    GameScene.RythmInitAction(); //리듬게임 초기화
                    Routine = (int)Define.Routine.RythmGame; // RythmGame으로 설정
                    break;

                case (int)Define.Routine.RythmGame:
                    Managers.UI.ShowSceneUI<UI_Home>();
                    Routine = (int)Define.Routine.Week1;
                    ++Stage;
                    Week = routinePeriod; // 루틴동안의 기간(주수)로 초기화
                    break;

                default:
                    Routine = (int)Define.Routine.Week1;
                    Managers.UI.ShowSceneUI<UI_Home>();
                    break;
            }

        }

    }

    public float Training(int statType)
    {
        
        //별명
        ref float stat = ref Stats[statType];

        //도입 체크: 능력치가 이미 100이면 return
        if (stat > maxValue)
            return maxValue;

        //증분 기본 세팅
        int deltaMax = Managers.Data.Valance.statTrainingDeltaMax;
        int deltaMin = Managers.Data.Valance.statTrainingDeltaMin;

        //증분 세팅: 캐릭터의 시너지 능력치면 증분의 하방과 상방 다 높임
        if (statType == (int)MainCharacter.Stat1Enum)
        {
            deltaMax = Managers.Data.Valance.uniqueAbilityTrainingDeltaMax;
            deltaMin = Managers.Data.Valance.uniqueAbilityTrainingDeltaMin;

            //Debug.Log($"시너지 스탯 훈련: 능력치 증가율 조정" );

        }


        //증가수치 랜덤
        float value = UnityEngine.Random.Range(deltaMin, deltaMax);

        //Debug.Log($"{(Define.StatType)statType} : {stat} += {value}");

        //능력치 증가
        stat += value;

        //게임 로직 상 예외처리
        if (stat >= maxValue)
            stat = maxValue;

        return value;
    }
    
    public float CalculateBenefit()
    {
        //이 메서드 호출 시기: 리듬게임 끝나자마자(GameScene)

        float benefit = 0; //베네핏(한 경연무대 이후의 얻을 투표수)

        //1. 평균 능력치 기댓값
        float avgStat = 0;
        for (int stat = 0; stat < Stats.Length; stat++)
        {
            //곡의 시너지 능력치는 가중치 1.5배해서 더해줌
            if (GameScene.Song != null && (
                //능력치 1이거나 능력치 2이거나
                (GameScene.Song.Stat1Enum != null 
                && (int)GameScene.Song.Stat1Enum == stat)
                || ( GameScene.Song.Stat2Enum != null 
                && (int)GameScene.Song.Stat2Enum == stat)
                ))
                avgStat += 1.5f * Stats[stat];
            else
                avgStat += Stats[stat];
        }
        //Debug.Log($"능력치 합:{avgStat}");
        avgStat /= Stats.Length;
        Debug.Log($"평균 능력치:{avgStat}");


        //2. 평균 능력치 기댓값 * 리듬게임 점수
        benefit += (GameScene.Score * avgStat); //능력 점수 적용
        Debug.Log($"이 경연 무대에서 얻은 베네핏\n" +
            $"{GameScene.Score} * {avgStat} +원래 베네핏 ={benefit}");

        return benefit;
    }

    
    #region Save&Load

    public bool DidSaved()
    {
        if (File.Exists(Managers.savePath) == true)
            return true;
        else
            return false;

    }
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
        if (DidSaved() == false)
            return false;

        //저장했던 파일이 있으면
        string fileStr = File.ReadAllText(Managers.savePath);
        GameData data = JsonUtility.FromJson<GameData>(fileStr);
        if(data != null )
        {
            Managers.Game.SaveData = data;
            // 로드된 캐릭터 데이터의 Parse() 호출 (enum 필드 초기화)
            if (MainCharacter != null)
                MainCharacter.Parse();
        }

        Debug.Log($"Save Game Loaded : {Managers.savePath}");

        Managers.UI.CloseSceneUI();
        Managers.UI.ShowSceneUI<UI_Home>();

        return true;
    }
    #endregion

    public void StartNewGame()
    {
        Debug.Log("[GameManagerEx] 새 게임 시작 - 모든 데이터 초기화");

        DidEnd = false;

        // StoryManager 초기화 (스토리 상태 리셋)
        if (Managers.Story != null)
        {
            Managers.Story.Reset();
        }

        // MainCharacter 초기화 (캐릭터 선택 초기화)
        MainCharacter = null;

        // RankManager 초기화 (순위 데이터 리셋)
        if (Managers.Rank != null)
        {
            Managers.Rank.Init();
        }

        // RankingData 초기화 (탈락자 목록 초기화)
        if (Managers.Data != null)
        {
            Managers.Data.EnsureRankingData();
            if (Managers.Data.RankingData != null)
            {
                if (Managers.Data.RankingData.eliminatedEntries == null)
                    Managers.Data.RankingData.eliminatedEntries = new List<RankingEntry>();
                else
                    Managers.Data.RankingData.eliminatedEntries.Clear();
                Debug.Log("[GameManagerEx] RankingData 초기화 완료");
            }
        }

        //게임 로드: 새 게임 데이터로 로드
        StartData startData = Managers.Data.Start;

        //startData 초기화
        startData.Stats = new float[(int)Define.StatType.Max];
        Array.Fill(startData.Stats, 0f);

        //***********************
        //_gameData 초기화 : 시작 데이터 복사
        Stage = startData.stage;
        Routine = startData.routine;
        //Week = startData.week;
        Week = routinePeriod;
        StoryStage = 1; // 스토리 회차는 1부터 시작
        Month = 7;  // 7월부터 시작
        Day = 1;    // 1일부터 시작
        Stats = new float[(int)Define.StatType.Max];
        Array.Copy(startData.Stats, _gameData.Stats, startData.Stats.Length);
        PreBenefit = startData.benefit;  // startData에서 benefit 값 가져오기
        CurBenefit = startData.benefit;  // startData에서 benefit 값 가져오기

        // 첫 곡은 내꺼야
        Managers.Game.SongID = (int)Define.Songs.내꺼야;

        // 플레이 가능한 곡 목록 초기화 (크기 6, 숫자 2부터)
        PlayableSong = new List<int>();
        for (int i = 2; i <= 7; i++)
        {
            PlayableSong.Add(i);
        }

        // 온보딩(캐릭터 설정 & 튜토리얼) 완료 여부 초기화
        HasCompletedOnboarding = false;

        // 스토리 데이터 다시 로드 (이전 게임의 스토리 상태 제거)
        if (Managers.Data != null && Managers.Data.Stories != null)
        {
            // 스토리 데이터를 다시 로드하여 이전 게임의 상태 제거
            var storyLoader = Managers.Data.LoadData<DialogueDataLoader>("StoryData");
            if (storyLoader != null && storyLoader.data != null)
            {
                Managers.Data.Stories.Clear();
                foreach (var dialogue in storyLoader.data)
                {
                    Managers.Data.Stories.Add(dialogue.DialogueID, dialogue);
                }
                Debug.Log("[GameManagerEx] 스토리 데이터 다시 로드 완료");
            }
        }

        //데이터 로드true 될때까지 대기
        Managers.UI.ShowSceneUI<UI_Loading>();
        while ( Managers.Data.Loaded() == false)
        {
            return;
        }
        Managers.UI.CloseSceneUI();

        //인트로 스토리 시작
        Managers.UI.ShowSceneUI<UI_StoryScene>();


    }
}
