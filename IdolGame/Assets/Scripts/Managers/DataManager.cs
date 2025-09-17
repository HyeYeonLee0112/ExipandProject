using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public interface ILoader<Key, Value>
{
    //키와 값을 가진 Dictionary를 반환하는 메서드
    Dictionary<Key, Value> MakeDict();

}

public class DataManager  
{
    static private SOContainer so;

    private const string googleSheetsBaseUrl =
        "https://script.google.com/macros/s/AKfycbxEiyQLkjWDytu2-BhtvFv920zSm8Iob9xuks4UEcQurm11md5y07GFGfVaqHxNI1CSxQ/exec?sheet=StoryData";

    public StartData Start { get; private set; }

    public Dictionary<int, _CharacterData> Characters { get; private set; } = new Dictionary<int, _CharacterData>();

    public Dictionary<int, SongData> Songs { get; private set; } = new Dictionary<int, SongData>();

    public Dictionary<int, CharacterTextData> CharacterTexts { get; private set; } = new Dictionary<int, CharacterTextData>();

    public Dictionary<int, DialogueData> Stories { get; private set; } = new Dictionary<int, DialogueData>();

    private string JsonPath = "2Data/Json";

    public void Init()
    {
        Debug.Log("데이터 이닛 시작");

        TextAsset _textAsset = Managers.Resource.Load<TextAsset>($"{JsonPath}/StartData");
        Start = JsonUtility.FromJson<StartData>(_textAsset.text);

        //데이터 로드
        Characters = LoadData<_CharacterDataLoader>("CharacterData").MakeDict();
        Songs = LoadData<SongDataLoader>("SongData").MakeDict();
        
        // 스토리 데이터는 별도로 로드 (웹 요청은 GameManager에서 호출)
        Stories = new Dictionary<int, DialogueData>();
    }

    public bool Loaded()
    {
        if (Start == null)
            return false;
        if (Characters == null )
            return false;
        if (Songs == null)
            return false;
        if (Stories == null)
            return false;

        if (Managers.Game.DidInitData == false)
            return false;

        PrintAllData();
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

    // 모든 주요 데이터 출력
    public void PrintAllData()
    {
        Debug.Log($"[DataManager] 캐릭터 데이터: {Characters?.Count ?? 0}개");

        Debug.Log($"[DataManager] 곡 데이터: {Songs?.Count ?? 0}개");


        /* Debug.Log($"[DataManager] 플레이어 스탯 데이터: {PlayerStats?.Count ?? 0}개");
         foreach (var s in PlayerStats)
             Debug.Log($"ID: {s.Key}, ...");

         Debug.Log($"[DataManager] UI 텍스트 데이터: {UITexts?.Count ?? 0}개");
         foreach (var u in UITexts)
             Debug.Log($"ID: {u.Key}, ...");

         Debug.Log($"[DataManager] 캐릭터 텍스트 데이터: {CharacterTexts?.Count ?? 0}개");
         foreach (var t in CharacterTexts)
             Debug.Log($"ID: {t.Key}, ...");

         Debug.Log($"[DataManager] 스토리 데이터: {Stories?.Count ?? 0}개");
         foreach (var d in Stories)
             Debug.Log($"ID: {d.Key}, ...");*/

        /*        
        foreach (var c in Characters)
            Debug.Log($"ID: {c.Key}, Name: {c.Value.Name}, Concept: {c.Value.Concept}");

        foreach (var s in Songs)
            Debug.Log($"ID: {s.Key}, Name: {s.Value.Name}, MainConcept: {s.Value.MainConcept}, SubConcept: {s.Value.SubConcept}, PlayLength: {s.Value.PlayLength}");
    
        */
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

    // 웹에서 스토리 데이터 로드
    public IEnumerator LoadStoryDataFromWeb()
    {
        string url = $"{googleSheetsBaseUrl}?sheet=StoryData";
        Debug.Log($"[DataManager] 웹에서 스토리 데이터 로드 시작: {url}");

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string jsonData = request.downloadHandler.text;
                Debug.Log($"[DataManager] 웹 응답 받음: {jsonData}");

                try
                {
                    // 구글 앱스 스크립트 응답 형식에 맞게 파싱
                    var response = JsonUtility.FromJson<GoogleSheetsResponse>(jsonData);
                    if (response.StoryData != null)
                    {
                        Stories = new Dictionary<int, DialogueData>();
                        foreach (var story in response.StoryData)
                        {
                            Stories.Add(story.DialogueID, story);
                        }
                        Debug.Log($"[DataManager] 스토리 데이터 로드 완료: {Stories.Count}개");
                    }
                    else
                    {
                        Debug.LogError("[DataManager] StoryData가 null입니다.");
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"[DataManager] 스토리 데이터 파싱 실패: {e.Message}");
                }
            }
            else
            {
                Debug.LogError($"[DataManager] 웹 요청 실패: {request.error}");
            }
        }
    }

    // 구글 앱스 스크립트 응답 형식
    [System.Serializable]
    public class GoogleSheetsResponse
    {
        public DialogueData[] StoryData;
    }

    }
