using System;
using System.Collections.Generic;
using UnityEngine;

public interface ILoader<Key, Value>
{
    //키와 값을 가진 Dictionary를 반환하는 메서드
    Dictionary<Key, Value> MakeDict();

}

public class DataManager  
{

    public StartData Start { get; private set; }
    public ValanceData Valance { get; private set; }

    public Dictionary<int, _CharacterData> Characters { get; private set; } = new Dictionary<int, _CharacterData>();

    public Dictionary<int, SongData> Songs { get; private set; } = new Dictionary<int, SongData>();

    public Dictionary<int, CharacterTextData> CharacterTexts { get; private set; } = new Dictionary<int, CharacterTextData>();

    public Dictionary<int, DialogueData> Stories { get; private set; } = new Dictionary<int, DialogueData>();

    public Dictionary<int, TutorialData> Tutorials { get; private set; } = new Dictionary<int, TutorialData>();

    public RankingData RankingData { get; private set; }
    public void EnsureRankingData()
    {
        if (RankingData == null)
            RankingData = new RankingData();
    }

    private string JsonPath = "2Data/Json";

    public void Init()
    {
        Debug.Log("데이터 이닛 시작");

        //데이터 로드
        Start = LoadData<StartData>("StartData");
        Valance = LoadData<ValanceData>("ValanceData");

        Characters = LoadData<_CharacterDataLoader>("CharacterData").MakeDict();
        Songs = LoadData<SongDataLoader>("SongData").MakeDict();
        Stories = LoadData<DialogueDataLoader>("StoryData").MakeDict();
        Tutorials = LoadData<TutorialDataLoader>("TutorialData").MakeDict();
        RankingData = LoadData<RankingData>("RankingData");
        //스토리 데이터 있기때문에 null확인 없이 바로 위코드로 수정

        // 스토리 데이터 로드 (StoryData.json 사용, 기존 DialogueDataLoader 재활용)
        /*        var storyLoader = LoadData<DialogueDataLoader>("StoryData");
                Stories = storyLoader != null ? storyLoader.MakeDict() : new Dictionary<int, DialogueData>();
         */
    }

    public bool Loaded()
    {
        if (Start == null)
            return false;
        if (Characters == null)
            return false;
        if (Songs == null)
            return false;
        if (Stories == null)
            return false;
        if (Valance == null)
            return false;
        if (Tutorials == null)
            return false;

        if (Managers.Game.DidInitData == false)
            return false;

        return true;
    }

    // 특정 곡의 노트 데이터 로드
    public RhythmChartData LoadSongNoteData(string songName)
    {
        string jsonPath = $"{JsonPath}/Songs/{songName}";
        TextAsset jsonFile = Managers.Resource.Load<TextAsset>(jsonPath);
        
        if (jsonFile == null)
        {
            Debug.LogWarning($"{songName}노트 데이터 파일을 찾을 수 없습니다: {jsonPath}");
            return null;
        }

        try
        {
            RhythmChartData songData = JsonUtility.FromJson<RhythmChartData>(jsonFile.text);
            Debug.Log($"[DataManager] 노트 데이터 로드: {songName} ({songData.notes.Length}개 노트)");
            return songData;
        }
        catch (Exception e)
        {
            Debug.LogError($"노트 데이터 파싱 실패: {songName} - {e.Message}");
            return null;
        }
    }


    // 제네릭 버전: 원하는 타입으로 바로 파싱해서 반환, 성공 시 데이터 전체 로그 출력
    public T LoadData<T>(string sheetName)
    {
        var asset = Managers.Resource.Load<TextAsset>($"{JsonPath}/{sheetName}");
        if (asset == null)
        {
            Debug.LogError($"{sheetName} 파일을 찾을 수 없습니다.");
            return default;
        }

        //예외처리
        try
        {
            T result = JsonUtility.FromJson<T>(asset.text);
            Debug.Log($"[DataManager] {sheetName} 데이터 파싱 성공: {asset.text}");
            return result;
        }
        catch (Exception e)
        {
            Debug.LogError($"{sheetName} 파싱 실패: {e.Message}");
            return default;
        }
    }


    }
