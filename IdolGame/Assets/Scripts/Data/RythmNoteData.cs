using System;

[Serializable]
public class RythmNoteData
{
    public float time;        // 노트가 떨어질 시간 (초)
    public int lane;          // 레인 번호 (0~3)
    public string type;       // 노트 타입 ("normal", "long", "slide")
    public float duration;    // 롱노트의 경우 지속시간
} 