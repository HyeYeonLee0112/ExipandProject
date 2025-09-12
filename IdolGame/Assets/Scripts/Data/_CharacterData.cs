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
        // Name 필드 파싱
        if (string.IsNullOrEmpty(Name) || !Enum.TryParse<Define.Characters>(Name, out Define.Characters parsedName))
        {
            NameEnum = Define.Characters.Choha; // 기본값으로 Choha 설정
            //Debug.LogWarning($"[CharacterData] Name 파싱 실패: '{Name}' -> 기본값 'Choha'로 설정 (ID: {ID})");
        }
        else
        {
            NameEnum = parsedName;
        }

        // Concept 필드 파싱
        if (string.IsNullOrEmpty(Concept) || !Enum.TryParse<Define.Concept>(Concept, out Define.Concept parsedConcept))
        {
            ConceptEnum = Define.Concept.Fresh; // 기본값으로 Fresh 설정
           //Debug.LogWarning($"[CharacterData] Concept 파싱 실패: '{Concept}' -> 기본값 'Fresh'로 설정 (ID: {ID})");
        }
        else
        {
            ConceptEnum = parsedConcept;
        }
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
