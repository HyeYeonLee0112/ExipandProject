using System;
using System.Collections.Generic;
using UnityEngine;

public class RankManager
{
    private class GuaranteedEntryInfo
    {
        public int CharacterID;
        public string NameKR;
    }

    private static readonly HashSet<string> GuaranteedTopNamesKR = new HashSet<string>
    {
        "지안","초하","연우","승연","차현","희나","은서","예슬","경현"
    };

    private static readonly HashSet<string> GuaranteedTopNamesEN = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "Jian","Choha","Yeonwoo","Seungyeon","Chahyun","Heena","Eunseo","Yesol","Gyeonghyeon"
    };


    public void Init()
    {
        
    }

    /// <summary>
    /// 스테이지별 생존 인원 제한 반환
    /// </summary>
    private int GetSurvivalCountForStage(int stage)
    {
        // 스테이지별 생존 인원: 1=66명(1차, 탈락없음), 2=48명(2차), 3=30명(3차), 4=18명(4차), 5=6명(데뷔)
        switch (stage)
        {
            case 0: return 66;
            case 1: return 66; // 1차 순위발표: 탈락없음
            case 2: return 48; // 2차 순위발표: 48등까지만 생존
            case 3: return 30; // 3차 순위발표: 30등까지만 생존
            case 4: return 18; // 4차 순위발표: 18등까지만 생존
            case 5: return 6;  // 마지막 데뷔: 6등까지만 생존
            default: return 66; // 기본값
        }
    }

    /// <summary>
    /// 테스트용 더미 순위 데이터 생성(나중에지워야됨)
    /// </summary>
    public List<RankingEntry> CreateDummyRankingData()
    {
        if (Managers.Data != null)
            Managers.Data.EnsureRankingData();

        List<RankingEntry> eliminatedEntries = new List<RankingEntry>();
        if (Managers.Data?.RankingData?.eliminatedEntries != null)
            eliminatedEntries.AddRange(Managers.Data.RankingData.eliminatedEntries);

        List<RankingEntry> dummyList = new List<RankingEntry>();
        
        // 데이터 로드 확인
        if (Managers.Data == null || Managers.Data.Characters == null || Managers.Data.Characters.Count == 0)
        {
            Debug.LogWarning("캐릭터 데이터가 없어서 더미 데이터를 생성할 수 없습니다.");
            return dummyList;
        }
        
        // 현재 스테이지 가져오기
        int currentStage = Managers.Game != null ? Managers.Game.Stage : 0;
        int survivalCount = GetSurvivalCountForStage(currentStage);
        
        // 플레이어 캐릭터 정보 가져오기
        int playerCharacterID = Managers.Game.MainCharacter != null ? Managers.Game.MainCharacter.ID : 1;
        
        // 디버깅: 플레이어 순위 강제 설정 확인
        bool forcePlayerRank = Managers.Instance != null && Managers.Instance.플레이어_순위_강제설정;
        int targetPlayerRank = forcePlayerRank && Managers.Instance != null ? Managers.Instance.플레이어_순위_값 : -1;
        
        // 플레이어 베네핏 계산 (능력치 훈련, 스테이지컷 등 반영)
        int playerBenefit = CalculatePlayerBenefitForRanking();
        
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
        List<GuaranteedEntryInfo> guaranteedInfos = new List<GuaranteedEntryInfo>();
        int rank = 1;
        foreach (RankingCharacterInfo charInfo in rankingCharacters)
        {
            // 캐릭터 이름으로 캐릭터 데이터 찾기 (없어도 한글 이름은 charInfo.nameKR 사용)
            _CharacterData charData = FindCharacterByName(charInfo.name);
            
            int characterID = charData != null ? charData.ID : -1; // CharacterData에 없으면 -1
            string characterNameKR = charInfo.nameKR; // JSON에서 가져온 한글 이름 사용
            
            bool isPlayer = (charData != null && charData.ID == playerCharacterID);

            if (IsCharacterAlreadyEliminated(charData, charInfo, eliminatedEntries))
                continue;
            
            // 베네핏 계산 (플레이어는 실제 베네핏, NPC는 랜덤)
            int benefit;
            if (isPlayer)
            {
                benefit = playerBenefit;
            }
            else
            {
                // 플레이어 주변으로 랜덤 생성 (플레이어보다 약간 높거나 낮게)
            int randomOffset = UnityEngine.Random.Range(-variationRange, variationRange);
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
            
            if (!isPlayer && IsGuaranteedTopCharacter(charData, charInfo))
            {
                guaranteedInfos.Add(new GuaranteedEntryInfo
                {
                    CharacterID = characterID,
                    NameKR = characterNameKR
                });
            }

            dummyList.Add(entry);
            rank++;
        }
        
        // 초기 정렬
        dummyList.Sort((a, b) => b.benefit.CompareTo(a.benefit));

        // 보장된 캐릭터들은 상위 30위 내에서 랜덤하게 위치하도록 조정
        if (guaranteedInfos.Count > 0)
        {
            AdjustGuaranteedTopCharacters(dummyList, guaranteedInfos);
            dummyList.Sort((a, b) => b.benefit.CompareTo(a.benefit));
        }

        // 디버깅: 플레이어 순위 강제 설정 처리
        if (forcePlayerRank && targetPlayerRank > 0 && targetPlayerRank <= dummyList.Count)
        {
            // 플레이어 엔트리 찾기
            RankingEntry playerEntry = null;
            int playerIndex = -1;
            for (int i = 0; i < dummyList.Count; i++)
            {
                if (dummyList[i].isPlayer)
                {
                    playerEntry = dummyList[i];
                    playerIndex = i;
                    break;
                }
            }

            if (playerEntry != null && playerIndex >= 0)
            {
                // 목표 순위에 맞는 베네핏 계산
                int targetIndex = targetPlayerRank - 1; // 0-based index
                
                // 목표 순위가 1위인 경우
                if (targetIndex == 0)
                {
                    // 가장 높은 베네핏보다 높게 설정
                    int maxBenefit = dummyList[0].benefit;
                    playerEntry = new RankingEntry(
                        rank: playerEntry.rank,
                        characterID: playerEntry.characterID,
                        characterName: playerEntry.characterName,
                        benefit: maxBenefit + 10000, // 충분히 높은 값
                        isPlayer: true,
                        isEliminated: false
                    );
                }
                // 목표 순위가 마지막인 경우
                else if (targetIndex >= dummyList.Count - 1)
                {
                    // 가장 낮은 베네핏보다 낮게 설정
                    int minBenefit = dummyList[dummyList.Count - 1].benefit;
                    playerEntry = new RankingEntry(
                        rank: playerEntry.rank,
                        characterID: playerEntry.characterID,
                        characterName: playerEntry.characterName,
                        benefit: Mathf.Max(1, minBenefit - 10000), // 충분히 낮은 값
                        isPlayer: true,
                        isEliminated: false
                    );
                }
                // 중간 순위인 경우
                else
                {
                    // 목표 순위 앞뒤의 베네핏 사이 값으로 설정
                    int upperBenefit = dummyList[targetIndex - 1].benefit;
                    int lowerBenefit = dummyList[targetIndex].benefit;
                    int adjustedBenefit = (upperBenefit + lowerBenefit) / 2;
                    
                    // 목표 순위보다 약간 높게 설정 (목표 순위에 위치하도록)
                    adjustedBenefit = lowerBenefit + 1;
                    
                    playerEntry = new RankingEntry(
                        rank: playerEntry.rank,
                        characterID: playerEntry.characterID,
                        characterName: playerEntry.characterName,
                        benefit: adjustedBenefit,
                        isPlayer: true,
                        isEliminated: false
                    );
                }

                // 플레이어 엔트리 교체
                dummyList[playerIndex] = playerEntry;
                
                // 다시 정렬
                dummyList.Sort((a, b) => b.benefit.CompareTo(a.benefit));
                
                Debug.Log($"[RankManager] 디버깅: 플레이어 순위를 {targetPlayerRank}위로 강제 설정했습니다.");
            }
        }

        // 정렬 후 순위 재설정 및 탈락 판정
        List<RankingEntry> survivors = new List<RankingEntry>();
        for (int i = 0; i < dummyList.Count; i++)
        {
            RankingEntry oldEntry = dummyList[i];
            int newRank = i + 1;
            bool isEliminated = newRank > survivalCount;
            
            RankingEntry newEntry = new RankingEntry(
                rank: newRank,
                characterID: oldEntry.characterID,
                characterName: oldEntry.characterName,
                benefit: oldEntry.benefit,
                isPlayer: oldEntry.isPlayer,
                isEliminated: isEliminated
            );

            if (isEliminated && !oldEntry.isPlayer)
                AddEliminatedEntry(eliminatedEntries, newEntry);
            else
                survivors.Add(newEntry);
        }

        dummyList = survivors;

        // 디버깅: 최종 플레이어 순위 확인
        if (forcePlayerRank)
        {
            foreach (var entry in dummyList)
            {
                if (entry.isPlayer)
                {
                    Debug.Log($"[RankManager] 디버깅: 최종 플레이어 순위 = {entry.rank}위 (목표: {targetPlayerRank}위)");
                    break;
                }
            }
        }

        eliminatedEntries.Sort((a, b) => a.rank.CompareTo(b.rank));

        if (Managers.Data != null)
        {
            Managers.Data.EnsureRankingData();
            Managers.Data.RankingData.eliminatedEntries = eliminatedEntries;
        }

        List<RankingEntry> finalList = new List<RankingEntry>();
        finalList.AddRange(dummyList);
        finalList.AddRange(eliminatedEntries);

        Debug.Log($"[RankManager] 순위 데이터 생성 완료: 생존 {dummyList.Count}명, 탈락 {eliminatedEntries.Count}명");
        return finalList;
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

        // 플레이어 베네핏 계산 (능력치 훈련, 스테이지컷 등 반영)
        int playerBenefit = CalculatePlayerBenefitForRanking();
        
        // 현재 스테이지 확인
        int currentStage = Managers.Game != null ? Managers.Game.Stage : 0;
        int survivalCount = GetSurvivalCountForStage(currentStage);
        // 플레이어는 항상 생존 인원 내에 있다고 가정 (실제로는 순위에 따라 결정)
        bool isEliminated = false; // 플레이어 전용이므로 일단 false
        
        return new RankingEntry(
            rank: 1,
            characterID: Managers.Game.MainCharacter.ID,
            characterName: Managers.Game.MainCharacter.NameKR,
            benefit: playerBenefit,
            isPlayer: true,
            isEliminated: isEliminated
        );
    }

    /// <summary>
    /// 랭킹용 플레이어 베네핏 계산 (능력치 훈련, 스테이지컷 등 반영)
    /// </summary>
    private int CalculatePlayerBenefitForRanking()
    {
        //플레이어 베네핏 산출 로직 (능력치/스테이지/훈련 반영)
        /*
        if (Managers.Data == null || Managers.Data.Valance == null)
        {
            Debug.LogWarning("[RankManager] 데이터가 없어서 기본 베네핏을 반환합니다.");
            return Managers.Game.CurBenefit;
        }

        if (Managers.Game == null)
        {
            Debug.LogWarning("[RankManager] GameManager가 없어서 기본 베네핏을 반환합니다.");
            return 100;
        }

        float baseBenefit = Managers.Game.PreBenefit;
        float avgStat = 0;
        float totalStat = 0;
        
        if (Managers.Game.Stats != null)
        {
            for (int stat = 0; stat < Managers.Game.Stats.Length; stat++)
            {
                totalStat += Managers.Game.Stats[stat];
            }
            avgStat = totalStat / Managers.Game.Stats.Length;
        }
        
        float statBonus = avgStat * 100f;
        
        float stageMultiplier = 1.0f;
        if (Managers.Data.Valance.StageCut != null && Managers.Data.Valance.StageCut.Length > 0)
        {
            int currentStage = Mathf.Clamp(Managers.Game.Stage, 0, Managers.Data.Valance.StageCut.Length - 1);
            int stageCut = Managers.Data.Valance.StageCut[currentStage];
            if (currentStage > 0)
            {
                int prevStageCut = Managers.Data.Valance.StageCut[currentStage - 1];
                float stageProgressRatio = (float)stageCut / prevStageCut;
                stageMultiplier = 1.0f + (stageProgressRatio - 1.0f) * 0.3f;
            }
        }
        
        float trainingBonus = 0;
        if (Managers.Data.Start != null && Managers.Data.Start.Stats != null && Managers.Game.Stats != null)
        {
            float initialTotalStat = 0;
            for (int i = 0; i < Managers.Data.Start.Stats.Length && i < Managers.Game.Stats.Length; i++)
            {
                initialTotalStat += Managers.Data.Start.Stats[i];
            }
            float initialAvgStat = initialTotalStat / Managers.Game.Stats.Length;
            float statIncrease = avgStat - initialAvgStat;
            if (statIncrease > 0)
            {
                trainingBonus = statIncrease * 150f;
            }
        }
        
        float finalBenefit = (baseBenefit + statBonus + trainingBonus) * stageMultiplier;
        int result = Mathf.RoundToInt(finalBenefit);
        result = Mathf.Max(result, 100);
        
        Debug.Log($"[RankManager] 플레이어 베네핏 계산 - 기본:{baseBenefit}, 능력치보너스:{statBonus:F0}, 훈련보너스:{trainingBonus:F0}, 스테이지보정:{stageMultiplier:F2}, 최종:{result}");
        return result;
        */

        // 임시: 플레이어 순위를 디버그 옵션으로 직접 조정하므로 현재 베네핏 값 사용
        if (Managers.Game == null)
            return 100;

        return Managers.Game.CurBenefit;
    }

    //플레이어가 탈락했는지 확인
    public bool IsPlayerEliminated()
    {
        if (Managers.Game == null || Managers.Game.MainCharacter == null)
            return false;

        List<RankingEntry> rankingData = CreateDummyRankingData();
        foreach (var entry in rankingData)
        {
            if (entry.isPlayer)
            {
                return entry.isEliminated;
            }
        }
        return false;
    }


    //랭킹에 표시될 캐릭터 정보 목록 가져오기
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

    bool IsGuaranteedTopCharacter(_CharacterData charData, RankingCharacterInfo charInfo)
    {
        if (charData != null)
        {
            if (!string.IsNullOrEmpty(charData.NameKR) && GuaranteedTopNamesKR.Contains(charData.NameKR))
                return true;
            if (!string.IsNullOrEmpty(charData.Name) && GuaranteedTopNamesEN.Contains(charData.Name))
                return true;
        }

        if (charInfo != null)
        {
            if (!string.IsNullOrEmpty(charInfo.nameKR) && GuaranteedTopNamesKR.Contains(charInfo.nameKR))
                return true;
            if (!string.IsNullOrEmpty(charInfo.name) && GuaranteedTopNamesEN.Contains(charInfo.name))
                return true;
        }

        return false;
    }

    void AdjustGuaranteedTopCharacters(List<RankingEntry> dummyList, List<GuaranteedEntryInfo> infos)
    {
        if (dummyList == null || dummyList.Count == 0 || infos == null || infos.Count == 0)
            return;

        int maxTargetRank = Mathf.Min(30, dummyList.Count);
        if (maxTargetRank <= 0)
            return;

        List<RankingEntry> snapshot = new List<RankingEntry>(dummyList);
        snapshot.Sort((a, b) => b.benefit.CompareTo(a.benefit));

        foreach (var info in infos)
        {
            int index = FindGuaranteedEntryIndex(dummyList, info);
            if (index < 0)
                continue;

            RankingEntry oldEntry = dummyList[index];

            int targetRank = UnityEngine.Random.Range(1, maxTargetRank + 1);
            int targetIndex = targetRank - 1;

            int referenceBenefit = snapshot[Mathf.Min(targetIndex, snapshot.Count - 1)].benefit;
            int benefitAbove = (targetIndex > 0) ? snapshot[targetIndex - 1].benefit : referenceBenefit + UnityEngine.Random.Range(2000, 4000);

            int adjustedBenefit = Mathf.Clamp(benefitAbove - UnityEngine.Random.Range(500, 3000),
                                               referenceBenefit + 1,
                                               benefitAbove - 100);

            dummyList[index] = new RankingEntry(
                rank: oldEntry.rank,
                characterID: oldEntry.characterID,
                characterName: oldEntry.characterName,
                benefit: adjustedBenefit,
                isPlayer: oldEntry.isPlayer,
                isEliminated: oldEntry.isEliminated);
        }
    }

    int FindGuaranteedEntryIndex(List<RankingEntry> list, GuaranteedEntryInfo info)
    {
        if (info == null || list == null)
            return -1;

        for (int i = 0; i < list.Count; i++)
        {
            var entry = list[i];
            if (entry.isPlayer)
                continue;

            if (info.CharacterID >= 0 && entry.characterID == info.CharacterID)
                return i;

            if (!string.IsNullOrEmpty(info.NameKR) && entry.characterName == info.NameKR)
                return i;
        }

        return -1;
    }

    bool IsCharacterAlreadyEliminated(_CharacterData charData, RankingCharacterInfo charInfo, List<RankingEntry> eliminatedEntries)
    {
        if (eliminatedEntries == null || eliminatedEntries.Count == 0)
            return false;

        int characterID = charData != null ? charData.ID : -1;
        string nameKR = charData != null ? charData.NameKR : null;
        if (string.IsNullOrEmpty(nameKR) && charInfo != null)
            nameKR = charInfo.nameKR;

        foreach (var entry in eliminatedEntries)
        {
            if (characterID >= 0 && entry.characterID == characterID)
                return true;
            if (!string.IsNullOrEmpty(nameKR) && entry.characterName == nameKR)
                return true;
        }

        return false;
    }

    void AddEliminatedEntry(List<RankingEntry> eliminatedEntries, RankingEntry newEntry)
    {
        if (eliminatedEntries == null || newEntry == null)
            return;

        foreach (var entry in eliminatedEntries)
        {
            if (newEntry.characterID >= 0 && entry.characterID == newEntry.characterID)
                return;
            if (!string.IsNullOrEmpty(newEntry.characterName) && entry.characterName == newEntry.characterName)
                return;
        }

        eliminatedEntries.Add(newEntry);
    }
}
