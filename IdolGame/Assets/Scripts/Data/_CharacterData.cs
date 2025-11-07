using System;
using System.Collections.Generic;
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

    public string StandingImagePath; //경로 
    [NonSerialized] public Image StandingImage;  //기본형 스탠딩 이미지

    [NonSerialized] public Define.Characters NameEnum;
    [NonSerialized] public Define.Concept ConceptEnum;
    [NonSerialized] public Define.StatType Stat1Enum;  // 시너지 능력치1
    [NonSerialized] public Define.StatType Stat2Enum;  // 시너지 능력치2

    public void Parse()
    {
        
        Enum.TryParse(Name, out Define.Characters NameEnum);
        Enum.TryParse(Stat1, out Define.Characters Stat1Enum);
        Enum.TryParse(Stat2, out Define.Characters Stat2Enum);

        //경로 기반으로 이미지 매칭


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
