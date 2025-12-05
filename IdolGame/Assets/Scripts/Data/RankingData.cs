using System.Collections.Generic;

[System.Serializable]
public class RankingEntry
{
    public int rank;              // 순위 (1위, 2위...)
    public int characterID;       // 캐릭터 ID
    public string characterName;   // 캐릭터 이름 (한글)
    public int benefit;           // 베네핏 (투표수)
    public bool isPlayer;         // 플레이어인지 여부
    public bool isEliminated;      // 탈락 여부

    public RankingEntry(int rank, int characterID, string characterName, int benefit, bool isPlayer)
    {
        this.rank = rank;
        this.characterID = characterID;
        this.characterName = characterName;
        this.benefit = benefit;
        this.isPlayer = isPlayer;
        this.isEliminated = false;
    }

    public RankingEntry(int rank, int characterID, string characterName, int benefit, bool isPlayer, bool isEliminated)
    {
        this.rank = rank;
        this.characterID = characterID;
        this.characterName = characterName;
        this.benefit = benefit;
        this.isPlayer = isPlayer;
        this.isEliminated = isEliminated;
    }
}

[System.Serializable]
public class RankingCharacterInfo
{
    public string name;        // 영문 이름 (CharacterData 찾기용)
    public string nameKR;      // 한글 이름 (UI 표시용)
}

[System.Serializable]
public class RankingData
{
    public List<RankingCharacterInfo> characters; // 랭킹에 표시될 캐릭터 정보 리스트
    public List<RankingEntry> eliminatedEntries;
}
