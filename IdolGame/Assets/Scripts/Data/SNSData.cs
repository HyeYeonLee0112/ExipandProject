using System;

// JSON 구조와 매핑되는 데이터 타입들
[System.Serializable]
public class SNSDataItem
{
    public string nickname;
    public string userId;     // JSON 키와 일치
    public string profileImage;
    public string content;
    public int likes;
}

[System.Serializable]
public class SNSDataRoot
{
    public SNSDataItem[] data;
}