using System;
using System.Collections.Generic;

#region 데이터목록
[System.Serializable]
public class _CharacterData
{
    public int ID;
    public Define.Characters Name;
    public Define.Concept Concept;

}
#endregion

[System.Serializable]
public class _CharacterDataLoader : ILoader<int, _CharacterData>
{

    public List<_CharacterData> data;

    public Dictionary<int, _CharacterData> MakeDict()
    {
        Dictionary<int, _CharacterData> dict = new Dictionary<int, _CharacterData>();
        foreach (_CharacterData charac in data)
            dict.Add(charac.ID, charac);

        return dict;
    }

}
