using System;
using System.Collections.Generic;

[Serializable]
public class SongData
{
    public int ID;
    public string Name;
    public string Concept;
    public float BPM;
    public float PlayLength;


    [NonSerialized] public Define.Concept ConceptEnum;

    public void ParseEnums()
    {
        ConceptEnum = (Define.Concept)Enum.Parse(typeof(Define.Concept), Concept);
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