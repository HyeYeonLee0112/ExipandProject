using System;
using System.Collections.Generic;

#region 데이터목록
[System.Serializable]
public class _CharacterData
{
    public int ID;
    public string Name;
    public string NameKR;
    public string Concept;
    public string ConceptKR;
    public string Info;

    [NonSerialized] public Define.Characters NameEnum;
    [NonSerialized] public Define.Concept ConceptEnum;

    public void ParseEnums()
    {
        NameEnum = (Define.Characters)Enum.Parse(typeof(Define.Characters), Name);
        ConceptEnum = (Define.Concept)Enum.Parse(typeof(Define.Concept), Concept);
    }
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
        {
            charac.ParseEnums();
            dict.Add(charac.ID, charac);
        }
        return dict;
    }
}
