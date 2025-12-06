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

    private static readonly HashSet<string> IconCharacterNamesKR = new HashSet<string>
    {
        "초하","지안","연우","승연","차현","희나"
    };

    private static readonly HashSet<string> IconCharacterNamesEN = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "Choha","Jian","Yeonwoo","Seungyeon","Chahyun","Heena"
    };

    private const int MAX_RANK = 66;
    private const int TARGET_COUNT = 66;

    public void Init() { }

    private int GetSurvivalCountForStage(int stage)
    {
        switch (stage)
        {
            case 0: case 1: return 66;
            case 2: return 48;
            case 3: return 30;
            case 4: return 18;
            case 5: return 6;
            default: return 66;
        }
    }

    private int GetStageCutForCurrentStage(int stage)
    {
        if (Managers.Data?.Valance?.StageCut == null) return 0;
        int cutIndex = stage - 1;
        return (cutIndex >= 0 && cutIndex < Managers.Data.Valance.StageCut.Length) 
            ? Managers.Data.Valance.StageCut[cutIndex] : 0;
    }

    public List<RankingEntry> CreateDummyRankingData()
    {
        if (Managers.Data == null) Managers.Data.EnsureRankingData();
        
        if (Managers.Data?.Characters == null || Managers.Data.Characters.Count == 0)
        {
            Debug.LogWarning("캐릭터 데이터가 없어서 더미 데이터를 생성할 수 없습니다.");
            return new List<RankingEntry>();
        }

        int currentStage = Managers.Game?.Stage ?? 0;
        int survivalCount = GetSurvivalCountForStage(currentStage);
        int previousSurvivalCount = currentStage > 1 ? GetSurvivalCountForStage(currentStage - 1) : 66;
        
        List<RankingEntry> eliminatedEntries = Managers.Data?.RankingData?.eliminatedEntries != null
            ? new List<RankingEntry>(Managers.Data.RankingData.eliminatedEntries) : new List<RankingEntry>();
        
        HashSet<int> fixedRanks = GetFixedRanks(eliminatedEntries, previousSurvivalCount);
        
        // 캐릭터 데이터 준비
        var (playerEntry, npcList, guaranteedInfos) = PrepareCharacterData(eliminatedEntries, survivalCount);
        
        // 1단계: 플레이어 순위 먼저 결정
        var (playerFinalRank, playerIsEliminated) = DeterminePlayerRank(
            playerEntry, npcList, guaranteedInfos, survivalCount, GetStageCutForCurrentStage(currentStage));
        
        // 플레이어가 이전 스테이지에서 생존했다면, 이전 스테이지의 생존 범위 내에서만 순위 변동 가능
        if (playerEntry != null && !playerIsEliminated && playerFinalRank > 0 && currentStage > 1)
        {
            int minPlayerRank = previousSurvivalCount;
            if (playerFinalRank > minPlayerRank)
            {
                playerFinalRank = minPlayerRank;
                Debug.LogWarning($"[RankManager] 플레이어 순위가 이전 스테이지 생존 범위를 벗어나 {minPlayerRank}위로 제한되었습니다.");
            }
        }
        
        // 현재 스테이지 생존 범위 제한
        if (playerEntry != null && !playerIsEliminated && playerFinalRank > survivalCount)
        {
            playerFinalRank = survivalCount;
            playerIsEliminated = false;
        }
        
        // NPC 셔플 및 분리
        ShuffleNPCs(npcList, guaranteedInfos);
        var (iconCharacters, normalNPCs) = SeparateIconAndNormalNPCs(npcList);
        
        // 2단계: 순위 배정 (플레이어 → 보장 캐릭터 → NPC 순서)
        var rankAssignments = AssignRanksInOrder(
            playerEntry, playerFinalRank, playerIsEliminated, 
            iconCharacters, normalNPCs, guaranteedInfos, survivalCount, fixedRanks, previousSurvivalCount);
        
        // 최종 리스트 생성
        return BuildFinalList(rankAssignments, eliminatedEntries, fixedRanks, previousSurvivalCount, survivalCount, guaranteedInfos);
    }

    private HashSet<int> GetFixedRanks(List<RankingEntry> eliminatedEntries, int previousSurvivalCount)
    {
        HashSet<int> fixedRanks = new HashSet<int>();
        foreach (var entry in eliminatedEntries)
        {
            if (entry.rank > previousSurvivalCount && entry.rank <= MAX_RANK)
                fixedRanks.Add(entry.rank);
        }
        return fixedRanks;
    }

    private (RankingEntry playerEntry, List<RankingEntry> npcList, List<GuaranteedEntryInfo> guaranteedInfos) 
        PrepareCharacterData(List<RankingEntry> eliminatedEntries, int survivalCount)
    {
        int playerCharacterID = Managers.Game?.MainCharacter?.ID ?? 1;
        int playerBenefit = CalculatePlayerBenefitForRanking();
        int baseBenefit = Mathf.Max(playerBenefit, 1000);
        int variationRange = baseBenefit / 2;
        
        List<RankingCharacterInfo> rankingCharacters = GetRankingCharacters();
        while (rankingCharacters.Count < TARGET_COUNT)
        {
            int idx = rankingCharacters.Count + 1;
            rankingCharacters.Add(new RankingCharacterInfo
            {
                name = $"Trainee_{idx}",
                nameKR = $"연습생 {idx}"
            });
        }
        
        RankingEntry playerEntry = null;
        List<RankingEntry> npcList = new List<RankingEntry>();
        List<GuaranteedEntryInfo> guaranteedInfos = new List<GuaranteedEntryInfo>();
        
        foreach (var charInfo in rankingCharacters)
        {
            _CharacterData charData = FindCharacterByName(charInfo.name);
            if (IsCharacterAlreadyEliminated(charData, charInfo, eliminatedEntries)) continue;
            
            int characterID = charData?.ID ?? -1;
            bool isPlayer = charData != null && charData.ID == playerCharacterID;
            
            if (isPlayer)
            {
                playerEntry = new RankingEntry(0, characterID, charInfo.nameKR, playerBenefit, true, false);
            }
            else
            {
                int benefit = Mathf.Max(baseBenefit + UnityEngine.Random.Range(-variationRange, variationRange), 100);
                var npcEntry = new RankingEntry(0, characterID, charInfo.nameKR, benefit, false, false);
                npcList.Add(npcEntry);
                
                if (IsGuaranteedTopCharacter(charData, charInfo))
                {
                    guaranteedInfos.Add(new GuaranteedEntryInfo { CharacterID = characterID, NameKR = charInfo.nameKR });
                }
            }
        }
        
        return (playerEntry, npcList, guaranteedInfos);
    }

    private (int rank, bool isEliminated) DeterminePlayerRank(
        RankingEntry playerEntry, List<RankingEntry> npcList, List<GuaranteedEntryInfo> guaranteedInfos,
        int survivalCount, int stageCut)
    {
        if (playerEntry == null) return (-1, false);
        
        bool forcePlayerRank = Managers.Instance?.플레이어_순위_강제설정 ?? false;
        int targetPlayerRank = forcePlayerRank ? (Managers.Instance?.플레이어_순위_값 ?? -1) : -1;
        
        // 강제 설정
        if (forcePlayerRank && targetPlayerRank > 0 && targetPlayerRank <= MAX_RANK)
        {
            Debug.Log($"[RankManager] 플레이어 순위를 {targetPlayerRank}위로 강제 설정했습니다.");
            return (targetPlayerRank, targetPlayerRank > survivalCount);
        }
        
        // 방법 A: 단순 선형 매핑 (Simple Linear Mapping)
        int b = playerEntry.benefit; // 플레이어 베네핏
        int c = stageCut; // 스테이지컷
        int S = survivalCount; // 생존 인원
        int M = MAX_RANK; // 최대 순위
        
        // maxB 계산: 예상 최대 베네핏 (안전값 사용)
        int maxB = Mathf.Max(c * 2, c + 1);
        if (npcList.Count > 0)
        {
            // NPC들의 최대 베네핏도 고려
            int maxNPCBenefit = 0;
            foreach (var npc in npcList)
            {
                if (npc.benefit > maxNPCBenefit)
                    maxNPCBenefit = npc.benefit;
            }
            maxB = Mathf.Max(maxB, maxNPCBenefit, b);
        }
        else
        {
            maxB = Mathf.Max(maxB, b);
        }
        
        // 스테이지컷이 없으면 베네핏 기준으로만 계산
        if (c <= 0)
        {
            // 모든 NPC와 플레이어를 정렬하여 순위 결정
            List<RankingEntry> tempList = new List<RankingEntry>(npcList) { playerEntry };
            tempList.Sort((a, b) => b.benefit.CompareTo(a.benefit));
            
            int playerIndex = tempList.FindIndex(e => e.isPlayer);
            if (playerIndex >= 0)
            {
                int rank = playerIndex + 1;
                return (rank, rank > survivalCount);
            }
            return (-1, false);
        }
        
        // 생존 로직: b >= c (스테이지컷을 넘으면 생존)
        if (b >= c)
        {
            // 정규화: s = clamp((b - c) / (maxB - c), 0, 1)
            float s = Mathf.Clamp01((float)(b - c) / (maxB - c));
            
            // 생존자 순위: 1 + floor((1 - s) * (S - 1))
            // 높은 베네핏(b) → 높은 s → 낮은 (1-s) → 낮은 순위(1위에 가까움)
            int rank = 1 + Mathf.FloorToInt((1f - s) * (S - 1));
            rank = Mathf.Clamp(rank, 1, S);
            
            return (rank, false); // 생존
        }
        // 탈락 로직: b < c (스테이지컷 미달 시 탈락)
        else
        {
            // 정규화: t = clamp(b / c, 0, 1)
            float t = Mathf.Clamp01((float)b / c);
            
            // 탈락자 순위: S + 1 + floor((1 - t) * (M - S - 1))
            // 높은 베네핏(b) → 높은 t → 낮은 (1-t) → 낮은 탈락 순위(49위에 가까움)
            int rank = S + 1 + Mathf.FloorToInt((1f - t) * (M - S - 1));
            rank = Mathf.Clamp(rank, S + 1, M);
            
            return (rank, true); // 탈락
        }
    }

    private void ShuffleNPCs(List<RankingEntry> npcList, List<GuaranteedEntryInfo> guaranteedInfos)
    {
        for (int i = npcList.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            var temp = npcList[i];
            npcList[i] = npcList[j];
            npcList[j] = temp;
        }
        
        if (guaranteedInfos.Count > 0)
        {
            AdjustGuaranteedTopCharacters(npcList, guaranteedInfos);
            npcList.Sort((a, b) => b.benefit.CompareTo(a.benefit));
        }
    }

    private (List<RankingEntry> iconCharacters, List<RankingEntry> normalNPCs) 
        SeparateIconAndNormalNPCs(List<RankingEntry> npcList)
    {
        List<RankingEntry> iconCharacters = new List<RankingEntry>();
        List<RankingEntry> normalNPCs = new List<RankingEntry>();
        
        foreach (var npc in npcList)
        {
            if (IsIconCharacter(npc))
                iconCharacters.Add(npc);
            else
                normalNPCs.Add(npc);
        }
        
        return (iconCharacters, normalNPCs);
    }

    private Dictionary<int, RankingEntry> AssignRanksInOrder(
        RankingEntry playerEntry, int playerFinalRank, bool playerIsEliminated,
        List<RankingEntry> iconCharacters, List<RankingEntry> normalNPCs, List<GuaranteedEntryInfo> guaranteedInfos,
        int survivalCount, HashSet<int> fixedRanks, int previousSurvivalCount)
    {
        Dictionary<int, RankingEntry> rankAssignments = new Dictionary<int, RankingEntry>();
        HashSet<int> usedRanks = new HashSet<int>(fixedRanks);
        
        // 1단계: 플레이어 순위 먼저 확정
        if (playerEntry != null && playerFinalRank > 0)
        {
            rankAssignments[playerFinalRank] = new RankingEntry(
                playerFinalRank, playerEntry.characterID, playerEntry.characterName,
                playerEntry.benefit, true, playerIsEliminated);
            usedRanks.Add(playerFinalRank);
        }
        
        // 2단계: 보장 캐릭터들(아이콘 캐릭터) 순위 배정
        int iconIndex = 0;
        AssignGuaranteedCharacters(iconCharacters, guaranteedInfos, rankAssignments, usedRanks, 
            playerFinalRank, survivalCount, fixedRanks, ref iconIndex);
        
        // 3단계: 남는 자리에 일반 NPC 채우기
        int normalNPCIndex = 0;
        for (int rank = 1; rank <= MAX_RANK; rank++)
        {
            if (rankAssignments.ContainsKey(rank) || fixedRanks.Contains(rank)) continue;
            
            if (normalNPCIndex < normalNPCs.Count)
            {
                var npc = normalNPCs[normalNPCIndex];
                rankAssignments[rank] = new RankingEntry(rank, npc.characterID, npc.characterName,
                    npc.benefit, false, rank > survivalCount);
                normalNPCIndex++;
            }
        }
        
        // 남은 아이콘 캐릭터들도 빈 자리에 배정
        for (int i = iconIndex; i < iconCharacters.Count; i++)
        {
            for (int rank = 1; rank <= MAX_RANK; rank++)
            {
                if (!rankAssignments.ContainsKey(rank) && !fixedRanks.Contains(rank))
                {
                    var icon = iconCharacters[i];
                    rankAssignments[rank] = new RankingEntry(rank, icon.characterID, icon.characterName,
                        icon.benefit, false, rank > survivalCount);
                    break;
                }
            }
        }
        
        return rankAssignments;
    }
    
    private void AssignGuaranteedCharacters(List<RankingEntry> iconCharacters, List<GuaranteedEntryInfo> guaranteedInfos,
        Dictionary<int, RankingEntry> rankAssignments, HashSet<int> usedRanks,
        int playerFinalRank, int survivalCount, HashSet<int> fixedRanks, ref int iconIndex)
    {
        int currentStage = Managers.Game?.Stage ?? 0;
        int maxRank = currentStage == 4 ? 15 : (currentStage >= 5 ? 6 : 20);
        
        // 보장 캐릭터들을 상위권에 배정
        foreach (var info in guaranteedInfos)
        {
            if (iconIndex >= iconCharacters.Count) break;
            
            // 해당 보장 캐릭터 찾기
            RankingEntry targetIcon = null;
            for (int i = iconIndex; i < iconCharacters.Count; i++)
            {
                var icon = iconCharacters[i];
                if ((info.CharacterID >= 0 && icon.characterID == info.CharacterID) ||
                    (!string.IsNullOrEmpty(info.NameKR) && icon.characterName == info.NameKR))
                {
                    targetIcon = icon;
                    // 아이콘 리스트에서 제거하고 인덱스 조정
                    iconCharacters.RemoveAt(i);
                    break;
                }
            }
            
            if (targetIcon == null) continue;
            
            // 사용 가능한 순위 찾기 (플레이어 순위 제외, 고정 순위 제외, maxRank 이내)
            List<int> availableRanks = new List<int>();
            for (int rank = 1; rank <= maxRank; rank++)
            {
                if (rank != playerFinalRank && !usedRanks.Contains(rank) && !fixedRanks.Contains(rank))
                    availableRanks.Add(rank);
            }
            
            if (availableRanks.Count > 0)
            {
                int targetRank = availableRanks[UnityEngine.Random.Range(0, availableRanks.Count)];
                rankAssignments[targetRank] = new RankingEntry(targetRank, targetIcon.characterID, targetIcon.characterName,
                    targetIcon.benefit, false, targetRank > survivalCount);
                usedRanks.Add(targetRank);
            }
        }
        
        // 나머지 아이콘 캐릭터들도 상위권에 배정
        for (int i = 0; i < iconCharacters.Count && iconIndex < iconCharacters.Count; i++)
        {
            List<int> availableRanks = new List<int>();
            for (int rank = 1; rank <= maxRank; rank++)
            {
                if (rank != playerFinalRank && !usedRanks.Contains(rank) && !fixedRanks.Contains(rank))
                    availableRanks.Add(rank);
            }
            
            if (availableRanks.Count > 0)
            {
                int targetRank = availableRanks[UnityEngine.Random.Range(0, availableRanks.Count)];
                var icon = iconCharacters[iconIndex];
                rankAssignments[targetRank] = new RankingEntry(targetRank, icon.characterID, icon.characterName,
                    icon.benefit, false, targetRank > survivalCount);
                usedRanks.Add(targetRank);
                iconIndex++;
            }
            else
            {
                break; // 더 이상 배정할 자리가 없음
            }
        }
    }

    private void AssignNPCsToRanks(List<RankingEntry> npcs, Dictionary<int, RankingEntry> rankAssignments,
        int startRank, int endRank, int survivalCount, HashSet<int> fixedRanks, ref int npcIndex)
    {
        for (int rank = startRank; rank <= endRank && npcIndex < npcs.Count; rank++)
        {
            if (rankAssignments.ContainsKey(rank) || fixedRanks.Contains(rank)) continue;
            
            rankAssignments[rank] = new RankingEntry(
                rank, npcs[npcIndex].characterID, npcs[npcIndex].characterName,
                npcs[npcIndex].benefit, false, rank > survivalCount);
            npcIndex++;
        }
    }

    private List<RankingEntry> BuildFinalList(
        Dictionary<int, RankingEntry> rankAssignments, List<RankingEntry> eliminatedEntries,
        HashSet<int> fixedRanks, int previousSurvivalCount, int survivalCount, List<GuaranteedEntryInfo> guaranteedInfos)
    {
        List<RankingEntry> survivors = new List<RankingEntry>();
        List<RankingEntry> newEliminated = new List<RankingEntry>();
        
        foreach (var kvp in rankAssignments)
        {
            if (kvp.Value.isEliminated)
                AddEliminatedEntry(newEliminated, kvp.Value);
            else
                survivors.Add(kvp.Value);
        }
        
        eliminatedEntries.AddRange(newEliminated);
        eliminatedEntries.Sort((a, b) => a.rank.CompareTo(b.rank));
        
        if (Managers.Data != null)
        {
            Managers.Data.EnsureRankingData();
            Managers.Data.RankingData.eliminatedEntries = eliminatedEntries;
        }
        
        Dictionary<int, RankingEntry> rankMap = new Dictionary<int, RankingEntry>();
        List<RankingEntry> duplicateEntries = new List<RankingEntry>();
        
        // 이전 탈락자 고정
        foreach (var entry in eliminatedEntries)
        {
            if (entry.rank > previousSurvivalCount && entry.rank <= MAX_RANK && !rankMap.ContainsKey(entry.rank))
            {
                rankMap[entry.rank] = new RankingEntry(entry.rank, entry.characterID, entry.characterName,
                    entry.benefit, entry.isPlayer, true);
            }
        }
        
        // 생존자 배정
        foreach (var entry in survivors)
        {
            if (!rankMap.ContainsKey(entry.rank) && entry.rank <= survivalCount)
                rankMap[entry.rank] = entry;
            else
                duplicateEntries.Add(entry);
        }
        
        // 새 탈락자 배정
        foreach (var entry in eliminatedEntries)
        {
            if (entry.rank <= previousSurvivalCount && !rankMap.ContainsKey(entry.rank))
                rankMap[entry.rank] = entry;
        }
        
        // 최종 리스트 생성
        List<RankingEntry> finalList = new List<RankingEntry>();
        for (int rank = 1; rank <= MAX_RANK; rank++)
        {
            if (rankMap.ContainsKey(rank))
            {
                finalList.Add(rankMap[rank]);
            }
            else if (duplicateEntries.Count > 0)
            {
                var src = duplicateEntries[duplicateEntries.Count - 1];
                duplicateEntries.RemoveAt(duplicateEntries.Count - 1);
                finalList.Add(new RankingEntry(rank, src.characterID, src.characterName,
                    src.benefit, src.isPlayer, rank > survivalCount));
            }
        }
        
        if (guaranteedInfos.Count > 0)
            AdjustFinalListIconCharacters(finalList, guaranteedInfos, fixedRanks, previousSurvivalCount);
        
        return finalList;
    }

    public RankingEntry CreatePlayerOnlyRankingEntry()
    {
        if (Managers.Game?.MainCharacter == null)
        {
            Debug.LogWarning("플레이어 캐릭터가 없습니다.");
            return null;
        }
        
        return new RankingEntry(1, Managers.Game.MainCharacter.ID, Managers.Game.MainCharacter.NameKR,
            CalculatePlayerBenefitForRanking(), true, false);
    }

    private int CalculatePlayerBenefitForRanking()
    {
        return Managers.Game?.CurBenefit ?? 100;
    }

    public bool IsPlayerEliminated()
    {
        if (Managers.Game?.MainCharacter == null) return false;
        
        var rankingData = CreateDummyRankingData();
        foreach (var entry in rankingData)
        {
            if (entry.isPlayer) return entry.isEliminated;
        }
        return false;
    }

    private List<RankingCharacterInfo> GetRankingCharacters()
    {
        if (Managers.Data?.RankingData?.characters != null && Managers.Data.RankingData.characters.Count > 0)
            return Managers.Data.RankingData.characters;
        
        List<RankingCharacterInfo> allCharacters = new List<RankingCharacterInfo>();
        if (Managers.Data?.Characters != null)
        {
            foreach (var kvp in Managers.Data.Characters)
            {
                allCharacters.Add(new RankingCharacterInfo
                {
                    name = kvp.Value.Name,
                    nameKR = kvp.Value.NameKR
                });
            }
        }
        
        return allCharacters;
    }

    private _CharacterData FindCharacterByName(string characterName)
    {
        if (Managers.Data?.Characters == null) return null;
        
        foreach (var kvp in Managers.Data.Characters)
        {
            if (kvp.Value.Name == characterName || kvp.Value.NameKR == characterName)
                return kvp.Value;
        }
        return null;
    }

    private bool IsGuaranteedTopCharacter(_CharacterData charData, RankingCharacterInfo charInfo)
    {
        int stage = Managers.Game?.Stage ?? 0;
        bool limitExtraGuarantee = stage >= 5;
        
        string nameKR = charData?.NameKR ?? charInfo?.nameKR;
        string nameEN = charData?.Name ?? charInfo?.name;
        
        if (limitExtraGuarantee)
        {
            if ((nameKR == "은서" || nameKR == "예슬" || nameKR == "경현") ||
                (nameEN?.Equals("Eunseo", StringComparison.OrdinalIgnoreCase) == true ||
                 nameEN?.Equals("Yesol", StringComparison.OrdinalIgnoreCase) == true ||
                 nameEN?.Equals("Gyeonghyeon", StringComparison.OrdinalIgnoreCase) == true))
                return false;
        }
        
        return (!string.IsNullOrEmpty(nameKR) && GuaranteedTopNamesKR.Contains(nameKR)) ||
               (!string.IsNullOrEmpty(nameEN) && GuaranteedTopNamesEN.Contains(nameEN));
    }

    private bool IsIconCharacter(RankingEntry entry)
    {
        if (entry == null) return false;
        
        if (Managers.Data?.Characters?.ContainsKey(entry.characterID) == true)
        {
            var charData = Managers.Data.Characters[entry.characterID];
            if (charData != null)
            {
                if ((!string.IsNullOrEmpty(charData.NameKR) && IconCharacterNamesKR.Contains(charData.NameKR)) ||
                    (!string.IsNullOrEmpty(charData.Name) && IconCharacterNamesEN.Contains(charData.Name)))
                    return true;
            }
        }
        
        return (!string.IsNullOrEmpty(entry.characterName) &&
                (IconCharacterNamesKR.Contains(entry.characterName) || IconCharacterNamesEN.Contains(entry.characterName)));
    }

    private bool IsCharacterAlreadyEliminated(_CharacterData charData, RankingCharacterInfo charInfo, List<RankingEntry> eliminatedEntries)
    {
        if (eliminatedEntries == null || eliminatedEntries.Count == 0) return false;
        
        int characterID = charData?.ID ?? -1;
        string nameKR = charData?.NameKR ?? charInfo?.nameKR;
        
        foreach (var entry in eliminatedEntries)
        {
            if ((characterID >= 0 && entry.characterID == characterID) ||
                (!string.IsNullOrEmpty(nameKR) && entry.characterName == nameKR))
                return true;
        }
        return false;
    }

    private void AddEliminatedEntry(List<RankingEntry> eliminatedEntries, RankingEntry newEntry)
    {
        if (eliminatedEntries == null || newEntry == null) return;
        
        foreach (var entry in eliminatedEntries)
        {
            if ((newEntry.characterID >= 0 && entry.characterID == newEntry.characterID) ||
                (!string.IsNullOrEmpty(newEntry.characterName) && entry.characterName == newEntry.characterName))
                return;
        }
        
        eliminatedEntries.Add(newEntry);
    }

    private void AdjustGuaranteedTopCharacters(List<RankingEntry> dummyList, List<GuaranteedEntryInfo> infos)
    {
        if (dummyList == null || dummyList.Count == 0 || infos == null || infos.Count == 0) return;
        
        int stage = Managers.Game?.Stage ?? 0;
        int stageMaxRank = stage == 4 ? 15 : (stage >= 5 ? 6 : 20);
        int maxTargetRank = Mathf.Min(stageMaxRank, dummyList.Count);
        if (maxTargetRank <= 0) return;
        
        List<RankingEntry> snapshot = new List<RankingEntry>(dummyList);
        snapshot.Sort((a, b) => b.benefit.CompareTo(a.benefit));
        
        HashSet<int> usedRanks = new HashSet<int>();
        
        foreach (var info in infos)
        {
            int index = FindGuaranteedEntryIndex(dummyList, info);
            if (index < 0) continue;
            
            List<int> availableRanks = new List<int>();
            for (int rank = 1; rank <= maxTargetRank; rank++)
            {
                if (!usedRanks.Contains(rank)) availableRanks.Add(rank);
            }
            
            if (availableRanks.Count == 0) continue;
            
            int targetRank = availableRanks[UnityEngine.Random.Range(0, availableRanks.Count)];
            usedRanks.Add(targetRank);
            int targetIndex = Mathf.Min(targetRank - 1, snapshot.Count - 1);
            
            int referenceBenefit = snapshot[targetIndex].benefit;
            int benefitAbove = targetIndex > 0 ? snapshot[targetIndex - 1].benefit : referenceBenefit + UnityEngine.Random.Range(2000, 4000);
            int adjustedBenefit = Mathf.Clamp(benefitAbove - UnityEngine.Random.Range(500, 3000), referenceBenefit + 1, benefitAbove - 100);
            
            var oldEntry = dummyList[index];
            dummyList[index] = new RankingEntry(oldEntry.rank, oldEntry.characterID, oldEntry.characterName,
                adjustedBenefit, oldEntry.isPlayer, oldEntry.isEliminated);
        }
    }

    private int FindGuaranteedEntryIndex(List<RankingEntry> list, GuaranteedEntryInfo info)
    {
        if (info == null || list == null) return -1;
        
        for (int i = 0; i < list.Count; i++)
        {
            var entry = list[i];
            if (entry.isPlayer) continue;
            
            if ((info.CharacterID >= 0 && entry.characterID == info.CharacterID) ||
                (!string.IsNullOrEmpty(info.NameKR) && entry.characterName == info.NameKR))
                return i;
        }
        return -1;
    }

    private void AssignIconCharactersToTop25(List<RankingEntry> iconCharacters, Dictionary<int, RankingEntry> rankAssignments,
        HashSet<int> usedRanks, int playerFinalRank, int survivalCount, ref int iconIndex)
    {
        const int MAX_RANK = 20;
        
        for (int i = 0; i < iconCharacters.Count && iconIndex < iconCharacters.Count; i++)
        {
            List<int> availableRanks = new List<int>();
            
            if (playerFinalRank > 0)
            {
                for (int rank = 1; rank <= MAX_RANK; rank++)
                {
                    if (rank != playerFinalRank && !usedRanks.Contains(rank))
                        availableRanks.Add(rank);
                }
            }
            else
            {
                for (int rank = 1; rank <= MAX_RANK; rank++)
                {
                    if (!usedRanks.Contains(rank)) availableRanks.Add(rank);
                }
            }
            
            if (availableRanks.Count > 0)
            {
                int targetRank = availableRanks[UnityEngine.Random.Range(0, availableRanks.Count)];
                usedRanks.Add(targetRank);
                
                var icon = iconCharacters[iconIndex];
                rankAssignments[targetRank] = new RankingEntry(targetRank, icon.characterID, icon.characterName,
                    icon.benefit, false, targetRank > survivalCount);
                iconIndex++;
            }
        }
    }

    private void AssignRemainingIconCharacters(List<RankingEntry> iconCharacters, Dictionary<int, RankingEntry> rankAssignments,
        int survivalCount, int iconIndex, HashSet<int> fixedRanks)
    {
        for (int i = iconIndex; i < iconCharacters.Count; i++)
        {
            for (int rank = 1; rank <= MAX_RANK; rank++)
            {
                if (!rankAssignments.ContainsKey(rank) && !fixedRanks.Contains(rank))
                {
                    var icon = iconCharacters[i];
                    rankAssignments[rank] = new RankingEntry(rank, icon.characterID, icon.characterName,
                        icon.benefit, false, rank > survivalCount);
                    break;
                }
            }
        }
    }

    private void AssignRemainingNormalNPCs(List<RankingEntry> normalNPCs, Dictionary<int, RankingEntry> rankAssignments,
        int survivalCount, ref int normalNPCIndex, HashSet<int> fixedRanks)
    {
        for (int rank = 1; rank <= MAX_RANK && normalNPCIndex < normalNPCs.Count; rank++)
        {
            if (!rankAssignments.ContainsKey(rank) && !fixedRanks.Contains(rank))
            {
                var npc = normalNPCs[normalNPCIndex];
                rankAssignments[rank] = new RankingEntry(rank, npc.characterID, npc.characterName,
                    npc.benefit, false, rank > survivalCount);
                normalNPCIndex++;
            }
        }
    }

    private void AdjustFinalListIconCharacters(List<RankingEntry> finalList, List<GuaranteedEntryInfo> infos,
        HashSet<int> fixedRanks, int previousSurvivalCount)
    {
        if (finalList == null || finalList.Count == 0 || infos == null || infos.Count == 0) return;
        
        int stage = Managers.Game?.Stage ?? 0;
        int MAX_RANK = stage == 4 ? 15 : (stage >= 5 ? 6 : 20);
        int survivalCount = GetSurvivalCountForStage(stage);
        
        HashSet<int> usedRanks = new HashSet<int>(fixedRanks); // 고정 순위 추가
        
        foreach (var info in infos)
        {
            for (int i = 0; i < finalList.Count; i++)
            {
                var entry = finalList[i];
                if (entry.isPlayer) continue;
                
                bool isIcon = (info.CharacterID >= 0 && entry.characterID == info.CharacterID) ||
                             (!string.IsNullOrEmpty(info.NameKR) && entry.characterName == info.NameKR);
                
                if (isIcon && entry.rank <= MAX_RANK)
                {
                    usedRanks.Add(entry.rank);
                    break;
                }
            }
        }
        
        foreach (var info in infos)
        {
            int iconIndex = -1;
            for (int i = 0; i < finalList.Count; i++)
            {
                var entry = finalList[i];
                if (entry.isPlayer) continue;
                
                if ((info.CharacterID >= 0 && entry.characterID == info.CharacterID) ||
                    (!string.IsNullOrEmpty(info.NameKR) && entry.characterName == info.NameKR))
                {
                    iconIndex = i;
                    break;
                }
            }
            
            if (iconIndex < 0) continue;
            
            var iconEntry = finalList[iconIndex];
            int currentRank = iconEntry.rank;
            
            // 현재 순위가 고정 순위면 건드리지 않음
            if (fixedRanks.Contains(currentRank)) continue;
            
            if (currentRank > MAX_RANK)
            {
                List<int> availableRanks = new List<int>();
                for (int rank = 1; rank <= MAX_RANK; rank++)
                {
                    if (usedRanks.Contains(rank) || fixedRanks.Contains(rank)) continue; // 고정 순위 제외
                    
                    bool hasPlayer = false;
                    foreach (var entry in finalList)
                    {
                        if (entry.rank == rank && entry.isPlayer)
                        {
                            hasPlayer = true;
                            break;
                        }
                    }
                    if (!hasPlayer) availableRanks.Add(rank);
                }
                
                if (availableRanks.Count == 0) continue;
                
                int targetRank = availableRanks[UnityEngine.Random.Range(0, availableRanks.Count)];
                usedRanks.Add(targetRank);
                
                int targetIndex = finalList.FindIndex(e => e.rank == targetRank);
                if (targetIndex >= 0)
                {
                    var targetEntry = finalList[targetIndex];
                    
                    // 타겟 순위가 고정 순위면 건드리지 않음
                    if (fixedRanks.Contains(targetRank)) continue;
                    
                    finalList[iconIndex] = new RankingEntry(targetRank, iconEntry.characterID, iconEntry.characterName,
                        iconEntry.benefit, iconEntry.isPlayer, targetRank > survivalCount);
                    finalList[targetIndex] = new RankingEntry(currentRank, targetEntry.characterID, targetEntry.characterName,
                        targetEntry.benefit, targetEntry.isPlayer, currentRank > survivalCount);
                }
            }
            else
            {
                usedRanks.Add(currentRank);
            }
        }
        
        if (stage >= 5)
            ForceCoreIconDebutTop6(finalList, survivalCount, fixedRanks);
        
        finalList.Sort((a, b) => a.rank.CompareTo(b.rank));
    }

    private void ForceCoreIconDebutTop6(List<RankingEntry> finalList, int survivalCount, HashSet<int> fixedRanks)
    {
        if (finalList == null || finalList.Count == 0) return;
        
        List<int> coreIndices = new List<int>();
        for (int i = 0; i < finalList.Count; i++)
        {
            var e = finalList[i];
            if (!e.isPlayer && IsIconCharacter(e))
                coreIndices.Add(i);
        }
        
        if (coreIndices.Count == 0) return;
        
        int maxCore = Mathf.Min(coreIndices.Count, 6);
        for (int idx = 0; idx < maxCore; idx++)
        {
            int targetRank = idx + 1;
            int coreIndex = coreIndices[idx];
            if (coreIndex < 0 || coreIndex >= finalList.Count) continue;
            
            var coreEntry = finalList[coreIndex];
            if (coreEntry.rank == targetRank) continue;
            
            // 현재 순위나 타겟 순위가 고정 순위면 건드리지 않음
            if (fixedRanks.Contains(coreEntry.rank) || fixedRanks.Contains(targetRank)) continue;
            
            int targetIndex = finalList.FindIndex(e => e.rank == targetRank);
            if (targetIndex < 0 || finalList[targetIndex].isPlayer) continue;
            
            var targetEntry = finalList[targetIndex];
            int currentRank = coreEntry.rank;
            
            finalList[coreIndex] = new RankingEntry(targetRank, coreEntry.characterID, coreEntry.characterName,
                coreEntry.benefit, coreEntry.isPlayer, targetRank > survivalCount);
            finalList[targetIndex] = new RankingEntry(currentRank, targetEntry.characterID, targetEntry.characterName,
                targetEntry.benefit, targetEntry.isPlayer, currentRank > survivalCount);
        }
    }
}
