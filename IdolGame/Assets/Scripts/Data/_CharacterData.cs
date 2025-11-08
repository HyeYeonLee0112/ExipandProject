using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#region 데이터목록
[System.Serializable]
public class _CharacterData
{
    public int ID;
    public string Name;
    public string Concept;//필요할까
    public string Stat1;
    public string Stat2;

    public string NameKR;
    public string ConceptKR;

    public string Info;

    public string StandingImagePath; //경로 (기본)
    public string TraingImagePath; //경로 2 (훈련)

    [NonSerialized] public Define.Characters NameEnum;
    [NonSerialized] public Define.Concept ConceptEnum;
    [NonSerialized] public Define.StatType Stat1Enum;  // 시너지 능력치1
    [NonSerialized] public Define.StatType Stat2Enum;  // 시너지 능력치2

    public void Parse()
    {
        if (!Enum.TryParse(Name, true, out NameEnum))
            Debug.LogWarning($"캐릭터 이름 파싱 실패: {Name}");

        if (!Enum.TryParse(Stat1, true, out Stat1Enum))
            Stat1Enum = Define.StatType.None;

        if (!Enum.TryParse(Stat2, true, out Stat2Enum))
            Stat2Enum = Define.StatType.None;

    }

    public Sprite GetStandingImage(bool isBasic = true)
    {
        if(isBasic == true)
        {
            Debug.Log("");
            return Managers.Resource.LoadSprite($"Characters/{StandingImagePath}");
        }
        else
        {
            return Managers.Resource.LoadSprite($"Characters/{TraingImagePath}");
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
            charac.Parse();
            dict.Add(charac.ID, charac);
        }
        return dict;
    }
}
