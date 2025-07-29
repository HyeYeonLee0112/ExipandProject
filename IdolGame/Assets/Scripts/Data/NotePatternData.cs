using System;
using System.Collections.Generic;

[Serializable]
public class NotePatternData
{
    public int songID;           // 곡 ID (SongData와 연결)
    public string songName;      // 곡 이름
    public List<RythmNoteData> notes;  // 노트 패턴
}

// 노트 패턴 데이터 로더
[Serializable]
public class NotePatternDataLoader : ILoader<int, NotePatternData>
{
    public List<NotePatternData> data;

    public Dictionary<int, NotePatternData> MakeDict()
    {
        Dictionary<int, NotePatternData> dict = new Dictionary<int, NotePatternData>();
        foreach (NotePatternData pattern in data)
        {
            dict.Add(pattern.songID, pattern);
        }
        return dict;
    }
} 