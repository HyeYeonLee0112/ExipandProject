using System.Collections.Generic;
using UnityEngine;

public class RankManager
{

    public void Init()
    {
        
    }

    /// <summary>
    /// 테스트용 더미 순위 데이터 생성(나중에지워야됨)
    /// </summary>
    public List<RankingEntry> CreateDummyRankingData()
    {
        List<RankingEntry> dummyList = new List<RankingEntry>();
        
        // 데이터 로드 확인
        if (Managers.Data == null || Managers.Data.Characters == null || Managers.Data.Characters.Count == 0)
        {
            Debug.LogWarning("캐릭터 데이터가 없어서 더미 데이터를 생성할 수 없습니다.");
            return dummyList;
        }
        
        // 플레이어 캐릭터 정보 가져오기
        int playerCharacterID = Managers.Game.MainCharacter != null ? Managers.Game.MainCharacter.ID : 1;
        int playerBenefit = Managers.Game.CurBenefit;
        
        // 베네핏 범위 설정 (플레이어 베네핏 기준으로 랜덤 생성)
        int baseBenefit = Mathf.Max(playerBenefit, 1000); // 최소값 1000
        int variationRange = baseBenefit / 2; // 변동 범위
        
        // 랭킹에 표시될 캐릭터 정보 가져오기
        List<RankingCharacterInfo> rankingCharacters = GetRankingCharacters();
        // 최대 66명
        int targetCount = 66;
        if (rankingCharacters.Count < targetCount)
        {
            int need = targetCount - rankingCharacters.Count;
            for (int i = 0; i < need; i++)
            {
                int idx = rankingCharacters.Count + 1;
                rankingCharacters.Add(new RankingCharacterInfo
                {
                    name = $"Trainee_{idx}",
                    nameKR = $"연습생 {idx}"
                });
            }
        }
        
        // 랭킹 목록에 있는 캐릭터들만 순위 리스트에 추가
        int rank = 1;
        foreach (RankingCharacterInfo charInfo in rankingCharacters)
        {
            // 캐릭터 이름으로 캐릭터 데이터 찾기 (없어도 한글 이름은 charInfo.nameKR 사용)
            _CharacterData charData = FindCharacterByName(charInfo.name);
            
            int characterID = charData != null ? charData.ID : -1; // CharacterData에 없으면 -1
            string characterNameKR = charInfo.nameKR; // JSON에서 가져온 한글 이름 사용
            
            bool isPlayer = (charData != null && charData.ID == playerCharacterID);
            
            // 베네핏 계산 (플레이어는 실제 베네핏, NPC는 랜덤)
            int benefit;
            if (isPlayer)
            {
                benefit = playerBenefit;
            }
            else
            {
                // 플레이어 주변으로 랜덤 생성 (플레이어보다 약간 높거나 낮게)
                int randomOffset = Random.Range(-variationRange, variationRange);
                benefit = baseBenefit + randomOffset;
                benefit = Mathf.Max(benefit, 100); // 최소값 100
            }
            
            RankingEntry entry = new RankingEntry(
                rank: rank,
                characterID: characterID,
                characterName: characterNameKR,
                benefit: benefit,
                isPlayer: isPlayer
            );
            
            dummyList.Add(entry);
            rank++;
        }
        
        // 베네핏 기준으로 내림차순 정렬
        dummyList.Sort((a, b) => b.benefit.CompareTo(a.benefit));

        // 정렬 후 순위 재설정 (구조체는 값 타입이므로 새로 생성해서 교체)
        for (int i = 0; i < dummyList.Count; i++)
        {
            RankingEntry oldEntry = dummyList[i];
            RankingEntry newEntry = new RankingEntry(
                rank: i + 1,
                characterID: oldEntry.characterID,
                characterName: oldEntry.characterName,
                benefit: oldEntry.benefit,
                isPlayer: oldEntry.isPlayer
            );
            dummyList[i] = newEntry;
        }

        Debug.Log($"[RankManager] 더미 순위 데이터 생성 완료: {dummyList.Count}개");
        return dummyList;
    }

    /// <summary>
    /// 플레이어만 포함한 임시 순위 데이터 생성
    /// </summary>
    public RankingEntry CreatePlayerOnlyRankingEntry()
    {
        if (Managers.Game.MainCharacter == null)
        {
            Debug.LogWarning("플레이어 캐릭터가 없습니다.");
            return null;
        }

        return new RankingEntry(
            rank: 1,
            characterID: Managers.Game.MainCharacter.ID,
            characterName: Managers.Game.MainCharacter.NameKR,
            benefit: Managers.Game.CurBenefit,
            isPlayer: true
        );
    }

    /// <summary>
    /// 랭킹에 표시될 캐릭터 정보 목록 가져오기
    /// </summary>
    private List<RankingCharacterInfo> GetRankingCharacters()
    {
        // RankingData에서 로드한 목록이 있으면 사용, 없으면 모든 캐릭터 정보 생성
        if (Managers.Data.RankingData != null && 
            Managers.Data.RankingData.characters != null && 
            Managers.Data.RankingData.characters.Count > 0)
        {
            return Managers.Data.RankingData.characters;
        }
        
        // RankingData가 없으면 모든 캐릭터 정보 생성 (기존 방식)
        List<RankingCharacterInfo> allCharacters = new List<RankingCharacterInfo>();
        if (Managers.Data.Characters != null)
        {
            foreach (var kvp in Managers.Data.Characters)
            {
                RankingCharacterInfo charInfo = new RankingCharacterInfo
                {
                    name = kvp.Value.Name,
                    nameKR = kvp.Value.NameKR
                };
                allCharacters.Add(charInfo);
            }
        }
        
        Debug.LogWarning("[RankManager] RankingData가 없어서 모든 캐릭터를 사용합니다.");
        return allCharacters;
    }

    /// <summary>
    /// 캐릭터 이름으로 캐릭터 데이터 찾기
    /// </summary>
    private _CharacterData FindCharacterByName(string characterName)
    {
        if (Managers.Data.Characters == null)
            return null;

        foreach (var kvp in Managers.Data.Characters)
        {
            if (kvp.Value.Name == characterName || kvp.Value.NameKR == characterName)
            {
                return kvp.Value;
            }
        }
        
        return null;
    }
}
