using System;
using System.Collections.Generic;

#region 데이터목록
[System.Serializable]
public class DialogueData
{
    public int DialogueID;
    public string Character;   
    public string Dialogue;
    public string Reaction;
    public string Effect;
    public string IsEnding;
    public string Background;
    
    // 양쪽 캐릭터 표시
    public string LeftChar;
    public string RightChar;

    // 기존 코드 호환용 별칭
    public int ID { get { return DialogueID; } }
    public string Char { get { return Character; } }

}

#endregion

[System.Serializable]
public class DialogueDataLoader : ILoader<int, DialogueData>
{
    public List<DialogueData> data;

    public Dictionary<int, DialogueData> MakeDict()
    {
        Dictionary<int, DialogueData> dict = new Dictionary<int, DialogueData>();
        if (data == null || data.Count == 0)
            return dict;

        foreach (var story in data)
        {
            if (story == null) continue;
            int id = story.DialogueID;
            if (dict.ContainsKey(id))
                UnityEngine.Debug.LogWarning($"[DialogueDataLoader] 중복 ID: {id} - 마지막으로 덮어씁니다.");
            dict[id] = story;
        }
        return dict;
    }
}