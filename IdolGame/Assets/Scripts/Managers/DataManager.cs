using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.IO;
using System.Threading;

public interface ILoader<Key, Value>
{
    //키와 값을 가진 Dictionary를 반환하는 메서드
    Dictionary<Key, Value> MakeDict();

}

public class DataManager  
{
    static private SOContainer so;

    private const string googleSheetsBaseUrl =
        "https://script.google.com/macros/s/AKfycbxEiyQLkjWDytu2-BhtvFv920zSm8Iob9xuks4UEcQurm11md5y07GFGfVaqHxNI1CSxQ/exec";

    public StartData Start { get; private set; }

    public Dictionary<int, _CharacterData> Characters { get; private set; } = new Dictionary<int, _CharacterData>();

    public Dictionary<int, SongData> Songs { get; private set; } = new Dictionary<int, SongData>();


    public Dictionary<int, UITextData> UITexts { get; private set; } = new Dictionary<int, UITextData>();
    public Dictionary<int, PlayerStatData> PlayerStats { get; private set; } = new Dictionary<int, PlayerStatData>();

    public Dictionary<int, CharacterTextData> CharacterTexts { get; private set; } = new Dictionary<int, CharacterTextData>();

    public Dictionary<int, DialogueData> Stories { get; private set; } = new Dictionary<int, DialogueData>();
/*    public Dictionary<int, BranchData> Branches { get; private set; } = new Dictionary<int, BranchData>();
    public Dictionary<int, EffectData> Effects { get; private set; } = new Dictionary<int, EffectData>();
    public Dictionary<string, MapData> Maps { get; private set; } = new Dictionary<string, MapData>();*/


    private string JsonPath = "2Data/Json";

    public void Init()
    {

        Debug.Log("데이터 이닛 시작");

        TextAsset _textAsset = Managers.Resource.Load<TextAsset>($"{JsonPath}/StartData");
        Start = JsonUtility.FromJson<StartData>(_textAsset.text);

        Characters = LoadData<_CharacterDataLoader>("CharacterData").MakeDict();
        Songs = LoadData<SongDataLoader>("SongData").MakeDict();

        /*

        yield return Managers.StartCoroutineStatic(LoadData("UITextData", (json) =>
        {
            UITexts = JsonUtility.FromJson<UITextDataLoader>(json).MakeDict();

        }));


        yield return Managers.StartCoroutineStatic(LoadData("CharacterTextData", (json) =>
        {
            CharacterTexts = JsonUtility.FromJson<CharacterTextDataLoader>(json).MakeDict();

        }));

        yield return Managers.StartCoroutineStatic(LoadData("CharacterData", (json) =>
        {
            Characters = JsonUtility.FromJson<_CharacterDataLoader>(json).MakeDict();


        }));

        yield return Managers.StartCoroutineStatic(LoadData("StoryData", (json) =>
        {
            Stories = JsonUtility.FromJson<DialogueDataLoader>(json).MakeDict();

            foreach (var dialogue in Stories)
            {
                if (Characters.TryGetValue(dialogue.Value.characterStr, out var charData))
                    dialogue.Value.speaker = charData;
                else
                    continue;

            }
        }));

        yield return Managers.StartCoroutineStatic(LoadData("EffectData", (json) =>
        {
            Effects = JsonUtility.FromJson<EffectDataLoader>(json).MakeDict();
        }));

        yield return Managers.StartCoroutineStatic(LoadData("BranchData", (json) =>
        {
            Branches = JsonUtility.FromJson<BranchDataLoader>(json).MakeDict();

            foreach(var  branch in Branches)
            {
                if (Effects.TryGetValue(branch.Value.trueEffectID, out var effect))
                {
                    branch.Value.trueEffect = effect;

                }
                if (Effects.TryGetValue(branch.Value.falseEffectID, out effect))
                {
                    branch.Value.falseEffect = effect;

                }

            }
        }));

        yield return Managers.StartCoroutineStatic(LoadData("Mapdata", (json)=> 
        { 
            Maps = JsonUtility.FromJson<MapDataLoader>(json).MakeDict();

            foreach(var map in Maps)
            {
                map.Value.didVisit = false;
                if(map.Value.npc != "")
                    map.Value.Character = Characters[map.Value.npc];
            }
        
        }));

        yield break; */
    }

    public bool Loaded()
    {
        if (Start == null)
            return false;
        if (Characters == null )
            return false;
        if (Songs == null)
            return false;


        if (Managers.Game.DidInitData == false)
            return false;

        PrintAllData();
        return true;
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

    /*IEnumerator SaveSheetToJson(string sheetName)
    {
        string url = googleSheetsBaseUrl + "?sheet=" + sheetName;
        UnityWebRequest request = UnityWebRequest.Get(url);

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"[DataManager] {sheetName} 로드 실패: {request.error}");
            yield break;
        }

        string jsonData = request.downloadHandler.text;

        if (string.IsNullOrEmpty(jsonData))
        {
            Debug.LogError($"[DataManager] {sheetName} 로드 실패: 데이터 없음");
            yield break;
        }

        string path = Path.Combine(Application.dataPath, $"Resources/{JsonPath}/{sheetName}.json"); // 저장 경로
        File.WriteAllText(path, jsonData); // 로컬 파일 저장
        Debug.Log($"[DataManager] {sheetName} 저장 완료: {path}");

    }*/
}
