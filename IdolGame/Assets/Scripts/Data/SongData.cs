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
        // Concept 필드가 비어있거나 잘못된 값인 경우 기본값 사용
        if (string.IsNullOrEmpty(Concept) || !Enum.TryParse<Define.Concept>(Concept, out Define.Concept parsedConcept))
        {
            ConceptEnum = Define.Concept.Fresh; // 기본값으로 Fresh 설정
            //Debug.LogWarning($"[SongData] Concept 파싱 실패: '{Concept}' -> 기본값 'Fresh'로 설정 (ID: {ID})");
        }
        else
        {
            ConceptEnum = parsedConcept;
        }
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