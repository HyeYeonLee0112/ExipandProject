using System;
using System.Collections.Generic;

[Serializable]
public class SongData
{
    public int ID;
    public string Name;
    public string Concept; //필요할까?
    public float BPM;
    public string Stat1;
    public string Stat2;


    [NonSerialized] public Define.Concept? ConceptEnum;
    [NonSerialized] public Define.StatType? Stat1Enum;
    [NonSerialized] public Define.StatType? Stat2Enum;

    public void ParseEnums()
    {
        // Concept 필드 파싱
        if (!string.IsNullOrEmpty(Concept) && Enum.TryParse<Define.Concept>(Concept, out Define.Concept conceptEnum))
            ConceptEnum = conceptEnum;

        // Stat1 필드 파싱
        if (!string.IsNullOrEmpty(Stat1) && Enum.TryParse<Define.StatType>(Stat1, out Define.StatType stat1Enum))
            Stat1Enum = stat1Enum;

        // Stat2 필드 파싱
        if (!string.IsNullOrEmpty(Stat2) && Enum.TryParse<Define.StatType>(Stat2, out Define.StatType stat2Enum))
            Stat2Enum = stat2Enum;

    }
}

// 곡 데이터 로더
[Serializable]
public class SongDataLoader : ILoader<int, SongData>
{
    public List<SongData> data;

    public Dictionary<int, SongData> MakeDict()
    {
        Dictionary<int, SongData> dict = new Dictionary<int, SongData>();
        foreach (SongData song in data)
        {
            song.ParseEnums();
            dict.Add(song.ID, song);
        }
        return dict;
    }
} 