using System;
using System.Collections.Generic;

[Serializable]
public class SongData
{
    public int ID;
    public string Name;
    public string MainConcept;
    public string SubConcept;
    public float PlayLength;
    public float BPM; // 곡의 BPM

    [NonSerialized] public Define.Concept MainConceptEnum;
    [NonSerialized] public Define.Concept SubConceptEnum;

    public void ParseEnums()
    {
        MainConceptEnum = (Define.Concept)Enum.Parse(typeof(Define.Concept), MainConcept);
        SubConceptEnum = (Define.Concept)Enum.Parse(typeof(Define.Concept), SubConcept);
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