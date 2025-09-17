using System;
using System.Collections.Generic;
using UnityEngine;

#region 데이터목록
[System.Serializable]
public class DialogueData
{
    public int DialogueID; 
    public string Char;
    public string Dialogue;
    public string Reaction;
    public string Effect;
    public bool IsEnding;
}

#endregion

[System.Serializable]
public class DialogueDataLoader : ILoader<int, DialogueData>
{
    public List<DialogueData> data;

    public Dictionary<int, DialogueData> MakeDict()
    {
        Dictionary<int, DialogueData> dict = new Dictionary<int, DialogueData>();
        foreach (DialogueData story in data)
            dict.Add(story.DialogueID, story);

        return dict;
    }
}
