using System;
using System.Collections.Generic;

#region 데이터목록
[System.Serializable]
public class DialogueData
{
    public int ID; 
    public string characterStr;
    [NonSerialized] 
    public _CharacterData speaker;

    public string background;
    public int branchID;
    public string dialogue;
 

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
            dict.Add(story.ID, story);

        return dict;
    }

}
