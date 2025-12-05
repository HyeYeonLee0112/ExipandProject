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

    // 아이콘이 있는 캐릭터들 (20등 안에만 배정)
    private static readonly HashSet<string> IconCharacterNamesKR = new HashSet<string>
    {
        "초하","지안","연우","승연","차현","희나"
    };

    private static readonly HashSet<string> IconCharacterNamesEN = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "Choha","Jian","Yeonwoo","Seungyeon","Chahyun","Heena"
    };


    public void Init()
    {
        
    }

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

    private int GetStageCutForCurrentStage(int stage)
    {
        // 스테이지별 탈락 컷 가져오기
        // StageCut 배열 인덱스: Stage 1 -> [0], Stage 2 -> [1], ...
        if (Managers.Data == null || Managers.Data.Valance == null || Managers.Data.Valance.StageCut == null)
            return 0;

        int cutIndex = stage - 1;
        if (cutIndex < 0 || cutIndex >= Managers.Data.Valance.StageCut.Length)
            return 0;

        return Managers.Data.Valance.StageCut[cutIndex];
    }

    // 순위 데이터 생성
    public List<RankingEntry> CreateDummyRankingData()
    {
        if (Managers.Data != null)
            Managers.Data.EnsureRankingData();

        List<RankingEntry> eliminatedEntries = new List<RankingEntry>();
        if (Managers.Data?.RankingData?.eliminatedEntries != null)
            eliminatedEntries.AddRange(Managers.Data.RankingData.eliminatedEntries);
        
        // 데이터 로드 확인
        if (Managers.Data == null || Managers.Data.Characters == null || Managers.Data.Characters.Count == 0)
        {
            Debug.LogWarning("캐릭터 데이터가 없어서 더미 데이터를 생성할 수 없습니다.");
            return new List<RankingEntry>();
        }
        
        // 현재 스테이지 가져오기
        int currentStage = Managers.Game != null ? Managers.Game.Stage : 0;
        int survivalCount = GetSurvivalCountForStage(currentStage);
        int stageCut = GetStageCutForCurrentStage(currentStage);
        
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
        const int TARGET_COUNT = 66;
        if (rankingCharacters.Count < TARGET_COUNT)
        {
            int need = TARGET_COUNT - rankingCharacters.Count;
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
        
        // NPC 리스트 생성 (플레이어 제외)
        List<RankingEntry> npcList = new List<RankingEntry>();
        List<GuaranteedEntryInfo> guaranteedInfos = new List<GuaranteedEntryInfo>();
        RankingEntry playerEntry = null;
        
        foreach (RankingCharacterInfo charInfo in rankingCharacters)
        {
            // 캐릭터 이름으로 캐릭터 데이터 찾기
            _CharacterData charData = FindCharacterByName(charInfo.name);
            
            int characterID = charData != null ? charData.ID : -1;
            string characterNameKR = charInfo.nameKR;
            bool isPlayer = (charData != null && charData.ID == playerCharacterID);

            if (IsCharacterAlreadyEliminated(charData, charInfo, eliminatedEntries))
                continue;
            
            // 베네핏 계산
            int benefit;
            if (isPlayer)
            {
                benefit = playerBenefit;
                playerEntry = new RankingEntry(
                    rank: 0, // 임시값, 나중에 설정
                    characterID: characterID,
                    characterName: characterNameKR,
                    benefit: benefit,
                    isPlayer: true,
                    isEliminated: false
                );
            }
            else
            {
                int randomOffset = UnityEngine.Random.Range(-variationRange, variationRange);
                benefit = baseBenefit + randomOffset;
                benefit = Mathf.Max(benefit, 100);
                
                RankingEntry npcEntry = new RankingEntry(
                    rank: 0, // 임시값, 나중에 설정
                    characterID: characterID,
                    characterName: characterNameKR,
                    benefit: benefit,
                    isPlayer: false,
                    isEliminated: false
                );
                
                npcList.Add(npcEntry);
                
                if (IsGuaranteedTopCharacter(charData, charInfo))
                {
                    guaranteedInfos.Add(new GuaranteedEntryInfo
                    {
                        CharacterID = characterID,
                        NameKR = characterNameKR
                    });
                }
            }
        }
        
        // 플레이어 최종 순위 산출 (베네핏 기준)
        int playerFinalRank = -1;
        bool playerIsEliminated = false;
        
        if (playerEntry != null)
        {
            // 강제설정이 있으면 스테이지컷 체크 무시하고 무조건 설정한 순위 사용
            if (forcePlayerRank && targetPlayerRank > 0 && targetPlayerRank <= 66)
            {
                playerFinalRank = targetPlayerRank;
                playerIsEliminated = playerFinalRank > survivalCount;
                Debug.Log($"[RankManager] 디버깅: 플레이어 순위를 {targetPlayerRank}위로 강제 설정했습니다. (탈락: {playerIsEliminated})");
            }
            // 플레이어가 스테이지컷을 못 넘으면 탈락 순위 범위 내에서 랜덤 배정
            else if (stageCut > 0 && playerEntry.benefit < stageCut)
            {
                playerIsEliminated = true;
                // 탈락 순위 범위: survivalCount+1 ~ 66
                int minEliminatedRank = survivalCount + 1;
                int maxEliminatedRank = 66; // 최대 66명
                playerFinalRank = UnityEngine.Random.Range(minEliminatedRank, maxEliminatedRank + 1);
            }
            else
            {
                // NPC들과 함께 정렬하여 플레이어 순위 결정 (베네핏 기준)
                List<RankingEntry> tempList = new List<RankingEntry>(npcList);
                tempList.Add(playerEntry);
                tempList.Sort((a, b) => b.benefit.CompareTo(a.benefit));
                
                // 보장된 캐릭터들 조정
                if (guaranteedInfos.Count > 0)
                {
                    AdjustGuaranteedTopCharacters(tempList, guaranteedInfos);
                    tempList.Sort((a, b) => b.benefit.CompareTo(a.benefit));
                }
                
                // 디버깅: 플레이어 순위 강제 설정
                if (forcePlayerRank && targetPlayerRank > 0 && targetPlayerRank <= tempList.Count)
                {
                    int playerIndex = tempList.FindIndex(e => e.isPlayer);
                    if (playerIndex >= 0)
                    {
                        int targetIndex = targetPlayerRank - 1;
                        if (targetIndex == 0)
                        {
                            int maxBenefit = tempList[0].benefit;
                            playerEntry = new RankingEntry(
                                rank: 0,
                                characterID: playerEntry.characterID,
                                characterName: playerEntry.characterName,
                                benefit: maxBenefit + 10000,
                                isPlayer: true,
                                isEliminated: false
                            );
                        }
                        else if (targetIndex >= tempList.Count - 1)
                        {
                            int minBenefit = tempList[tempList.Count - 1].benefit;
                            playerEntry = new RankingEntry(
                                rank: 0,
                                characterID: playerEntry.characterID,
                                characterName: playerEntry.characterName,
                                benefit: Mathf.Max(1, minBenefit - 10000),
                                isPlayer: true,
                                isEliminated: false
                            );
                        }
                        else
                        {
                            int lowerBenefit = tempList[targetIndex].benefit;
                            playerEntry = new RankingEntry(
                                rank: 0,
                                characterID: playerEntry.characterID,
                                characterName: playerEntry.characterName,
                                benefit: lowerBenefit + 1,
                                isPlayer: true,
                                isEliminated: false
                            );
                        }
                        tempList[playerIndex] = playerEntry;
                        tempList.Sort((a, b) => b.benefit.CompareTo(a.benefit));
                        
                        // 강제설정이 적용되었으므로 바로 순위 설정
                        playerFinalRank = targetPlayerRank;
                        playerIsEliminated = playerFinalRank > survivalCount;
                        Debug.Log($"[RankManager] 디버깅: 플레이어 순위를 {targetPlayerRank}위로 강제 설정했습니다.");

                    }
                }
                
                // 강제설정이 적용되지 않은 경우에만 베네핏 기준으로 순위 찾기
                if (!forcePlayerRank || playerFinalRank <= 0)
                {
                    for (int i = 0; i < tempList.Count; i++)
                    {
                        if (tempList[i].isPlayer)
                        {
                            playerFinalRank = i + 1;
                            playerIsEliminated = playerFinalRank > survivalCount;
                            break;
                        }
                    }
                }
            }
        }
        
        // NPC들을 랜덤으로 섞기 (Fisher-Yates 셔플 알고리즘)
        // 주의: 아이콘 캐릭터들은 셔플 후에 다시 조정됨
        // 강제설정이 있으면 플레이어 순위가 이미 결정되었으므로 셔플만 수행
        for (int i = npcList.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            RankingEntry temp = npcList[i];
            npcList[i] = npcList[j];
            npcList[j] = temp;
        }
        
        // 랜덤 셔플 후 아이콘 캐릭터들을 25등 안으로 다시 조정 (플레이어 순위 조정 직전)
        // 강제설정이 있으면 플레이어 순위는 이미 결정되었으므로 아이콘 캐릭터 조정만 수행
        if (guaranteedInfos.Count > 0)
        {
            AdjustGuaranteedTopCharacters(npcList, guaranteedInfos);
            // benefit 조정 후 다시 정렬
            npcList.Sort((a, b) => b.benefit.CompareTo(a.benefit));
        }

        // 아이콘 캐릭터와 일반 NPC 분리
        List<RankingEntry> iconCharacters = new List<RankingEntry>();
        List<RankingEntry> normalNPCs = new List<RankingEntry>();
        foreach (var npc in npcList)
        {
            if (IsIconCharacter(npc))
                iconCharacters.Add(npc);
            else
                normalNPCs.Add(npc);
        }
        
        // 플레이어 순위를 먼저 배정하고 나머지 빈자리를 NPC로 메우기
        List<RankingEntry> survivors = new List<RankingEntry>();
        Dictionary<int, RankingEntry> rankAssignments = new Dictionary<int, RankingEntry>();
        int iconIndex = 0;
        int normalNPCIndex = 0;
        
        // 플레이어가 생존자 범위에 있는 경우
        if (playerEntry != null && !playerIsEliminated && playerFinalRank > 0)
        {
            // 먼저 아이콘 캐릭터들을 25등 안에 배정 (플레이어 순위 제외)
            HashSet<int> usedRanks = new HashSet<int>();
            usedRanks.Add(playerFinalRank); // 플레이어 순위는 제외
            AssignIconCharactersToTop25(iconCharacters, rankAssignments, usedRanks, playerFinalRank, survivalCount, ref iconIndex);

            // 플레이어 순위 전까지 일반 NPC 배정
            for (int rank = 1; rank < playerFinalRank && normalNPCIndex < normalNPCs.Count; rank++)
            {
                if (rankAssignments.ContainsKey(rank))
                    continue; // 이미 배정된 순위는 스킵
                    
                bool isEliminated = rank > survivalCount;
                rankAssignments[rank] = new RankingEntry(
                    rank: rank,
                    characterID: normalNPCs[normalNPCIndex].characterID,
                    characterName: normalNPCs[normalNPCIndex].characterName,
                    benefit: normalNPCs[normalNPCIndex].benefit,
                    isPlayer: false,
                    isEliminated: isEliminated
                );
                normalNPCIndex++;
            }
            
            // 플레이어 배정
            rankAssignments[playerFinalRank] = new RankingEntry(
                rank: playerFinalRank,
                characterID: playerEntry.characterID,
                characterName: playerEntry.characterName,
                benefit: playerEntry.benefit,
                isPlayer: true,
                isEliminated: false
            );
            
            // 나머지 빈자리를 일반 NPC로 배정 (플레이어 순위 다음부터 66위까지)
            for (int rank = playerFinalRank + 1; rank <= 66 && normalNPCIndex < normalNPCs.Count; rank++)
            {
                if (rankAssignments.ContainsKey(rank))
                    continue; // 이미 배정된 순위는 스킵
                    
                bool isEliminated = rank > survivalCount;
                rankAssignments[rank] = new RankingEntry(
                    rank: rank,
                    characterID: normalNPCs[normalNPCIndex].characterID,
                    characterName: normalNPCs[normalNPCIndex].characterName,
                    benefit: normalNPCs[normalNPCIndex].benefit,
                    isPlayer: false,
                    isEliminated: isEliminated
                );
                normalNPCIndex++;
            }

            // 남은 아이콘 캐릭터들과 일반 NPC 배정
            AssignRemainingIconCharacters(iconCharacters, rankAssignments, survivalCount, iconIndex);
            AssignRemainingNormalNPCs(normalNPCs, rankAssignments, survivalCount, ref normalNPCIndex);
        }
        // 플레이어가 탈락한 경우
        else if (playerEntry != null && playerIsEliminated && playerFinalRank > 0)
        {
            // 먼저 아이콘 캐릭터들을 25등 안에 배정
            HashSet<int> usedRanks = new HashSet<int>();
            usedRanks.Add(playerFinalRank); // 플레이어 순위는 제외
            AssignIconCharactersToTop25(iconCharacters, rankAssignments, usedRanks, playerFinalRank, survivalCount, ref iconIndex);

            // 플레이어 순위 전까지 일반 NPC 배정
            for (int rank = 1; rank < playerFinalRank && normalNPCIndex < normalNPCs.Count; rank++)
            {
                if (rankAssignments.ContainsKey(rank))
                    continue;
                    
                bool isEliminated = rank > survivalCount;
                rankAssignments[rank] = new RankingEntry(
                    rank: rank,
                    characterID: normalNPCs[normalNPCIndex].characterID,
                    characterName: normalNPCs[normalNPCIndex].characterName,
                    benefit: normalNPCs[normalNPCIndex].benefit,
                    isPlayer: false,
                    isEliminated: isEliminated
                );
                normalNPCIndex++;
            }
        
            // 플레이어를 탈락 순위에 배정
            rankAssignments[playerFinalRank] = new RankingEntry(
                rank: playerFinalRank,
                characterID: playerEntry.characterID,
                characterName: playerEntry.characterName,
                benefit: playerEntry.benefit,
                isPlayer: true,
                isEliminated: true
            );

            // 플레이어 순위 다음부터 일반 NPC 배정
            for (int rank = playerFinalRank + 1; rank <= 66 && normalNPCIndex < normalNPCs.Count; rank++)
            {
                if (rankAssignments.ContainsKey(rank))
                    continue;
                    
                bool isEliminated = rank > survivalCount;
                rankAssignments[rank] = new RankingEntry(
                    rank: rank,
                    characterID: normalNPCs[normalNPCIndex].characterID,
                    characterName: normalNPCs[normalNPCIndex].characterName,
                    benefit: normalNPCs[normalNPCIndex].benefit,
                    isPlayer: false,
                    isEliminated: isEliminated
                );
                normalNPCIndex++;
            }

            // 남은 아이콘 캐릭터들과 일반 NPC 배정
            AssignRemainingIconCharacters(iconCharacters, rankAssignments, survivalCount, iconIndex);
            AssignRemainingNormalNPCs(normalNPCs, rankAssignments, survivalCount, ref normalNPCIndex);
        }
        // 플레이어가 없는 경우 (예외 처리)
        else
        {
            // 먼저 아이콘 캐릭터들을 25등 안에 배정
            HashSet<int> usedRanks = new HashSet<int>();
            AssignIconCharactersToTop25(iconCharacters, rankAssignments, usedRanks, 0, survivalCount, ref iconIndex);

            // 나머지 순위에 일반 NPC 배정
            for (int rank = 1; rank <= 66 && normalNPCIndex < normalNPCs.Count; rank++)
            {
                if (rankAssignments.ContainsKey(rank))
                    continue;
                    
                bool isEliminated = rank > survivalCount;
                rankAssignments[rank] = new RankingEntry(
                    rank: rank,
                    characterID: normalNPCs[normalNPCIndex].characterID,
                    characterName: normalNPCs[normalNPCIndex].characterName,
                    benefit: normalNPCs[normalNPCIndex].benefit,
                    isPlayer: false,
                    isEliminated: isEliminated
                );
                normalNPCIndex++;
            }

            // 남은 아이콘 캐릭터 배정
            AssignRemainingIconCharacters(iconCharacters, rankAssignments, survivalCount, iconIndex);
        }
        
        // rankAssignments를 survivors와 eliminatedEntries로 분리
        foreach (var kvp in rankAssignments)
        {
            if (kvp.Value.isEliminated)
                AddEliminatedEntry(eliminatedEntries, kvp.Value);
            else
                survivors.Add(kvp.Value);
        }

        // 디버깅: 최종 플레이어 순위 확인
        if (forcePlayerRank)
        {
            foreach (var entry in survivors)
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

        // 최종 리스트 생성: 1위부터 66위까지 모든 순위를 채워야 함
        List<RankingEntry> finalList = new List<RankingEntry>();
        Dictionary<int, RankingEntry> rankMap = new Dictionary<int, RankingEntry>();
        List<RankingEntry> duplicateEntries = new List<RankingEntry>(); // 중복 발생 시 남는 엔트리들
        
        // 생존자 추가 (중복 체크)
        foreach (var entry in survivors)
        {
            if (!rankMap.ContainsKey(entry.rank))
            {
                rankMap[entry.rank] = entry;
            }
            else
            {
                Debug.LogWarning($"[RankManager] 순위 {entry.rank}위가 중복됩니다! (캐릭터: {entry.characterName}) - 중복 엔트리는 나중에 빈 순위를 채우는 데 사용됩니다.");
                duplicateEntries.Add(entry);
            }
        }
        
        // 탈락자 추가 (중복 체크)
        foreach (var entry in eliminatedEntries)
        {
            if (!rankMap.ContainsKey(entry.rank))
            {
                rankMap[entry.rank] = entry;
            }
            else
            {
                Debug.LogWarning($"[RankManager] 순위 {entry.rank}위가 중복됩니다! (캐릭터: {entry.characterName}) - 중복 엔트리는 나중에 빈 순위를 채우는 데 사용됩니다.");
                duplicateEntries.Add(entry);
            }
        }
        
        // 1위부터 66위까지 순서대로 finalList에 추가
        for (int rank = 1; rank <= 66; rank++)
        {
            if (rankMap.ContainsKey(rank))
            {
                finalList.Add(rankMap[rank]);
            }
            else
            {
                // 빈 순위가 있으면, 중복 엔트리 중 하나를 데려와서 빈자리를 채움
                if (duplicateEntries.Count > 0)
                {
                    var src = duplicateEntries[duplicateEntries.Count - 1];
                    duplicateEntries.RemoveAt(duplicateEntries.Count - 1);

                    bool isEliminatedFixed = rank > survivalCount;
                    var fixedEntry = new RankingEntry(
                        rank: rank,
                        characterID: src.characterID,
                        characterName: src.characterName,
                        benefit: src.benefit,
                        isPlayer: src.isPlayer,
                        isEliminated: isEliminatedFixed
                    );

                    finalList.Add(fixedEntry);
                    rankMap[rank] = fixedEntry;

                    Debug.LogWarning($"[RankManager] 순위 {rank}위가 비어있어 중복 엔트리로 채웠습니다. (캐릭터: {fixedEntry.characterName})");
                }
                else
                {
                    Debug.LogWarning($"[RankManager] 순위 {rank}위가 비어있습니다!");
                }
            }
        }

        // 최종 리스트에서 아이콘 캐릭터들이 25등 밖에 있는지 확인하고 조정
        if (guaranteedInfos.Count > 0)
        {
            AdjustFinalListIconCharacters(finalList, guaranteedInfos);
        }

        // 플레이어 순위 로그 출력
        foreach (var entry in finalList)
        {
            if (entry.isPlayer)
            {
                Debug.Log($"[RankManager] 플레이어 순위: {entry.rank}위 (베네핏: {entry.benefit:N0}, 스테이지컷: {stageCut:N0})");
                break;
            }
        }

        Debug.Log($"[RankManager] 순위 데이터 생성 완료: 생존 {survivors.Count}명, 탈락 {eliminatedEntries.Count}명");
        return finalList;
    }


    //플레이어 전용 순위 엔트리 생성

    public RankingEntry CreatePlayerOnlyRankingEntry()
    {
        if (Managers.Game.MainCharacter == null)
        {
            Debug.LogWarning("플레이어 캐릭터가 없습니다.");
            return null;
        }

        // 플레이어 베네핏 계산 (능력치 훈련, 스테이지컷 등 반영)
        int playerBenefit = CalculatePlayerBenefitForRanking();
        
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


    private int CalculatePlayerBenefitForRanking()
    {
        //플레이어 베네핏 산출 로직 (능력치/스테이지/훈련 반영)
        if (Managers.Game == null)
            return 100;

        return Managers.Game.CurBenefit;
    }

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
        // 스테이지에 따라 보장 대상에서 제외할 캐릭터 (은서/예슬/경현은 최종 데뷔 스테이지에서는 보장하지 않음)
        int stage = Managers.Game != null ? Managers.Game.Stage : 0;
        bool limitExtraGuarantee = stage >= 5; // 5스테이지(최종)부터만 제한

        string nameKR = null;
        string nameEN = null;

        if (charData != null)
        {
            nameKR = charData.NameKR;
            nameEN = charData.Name;
        }
        else if (charInfo != null)
        {
            nameKR = charInfo.nameKR;
            nameEN = charInfo.name;
        }

        if (limitExtraGuarantee)
        {
            // 최종 스테이지에서는 은서/예슬/경현(및 영문 표기)을 보장 목록에서 제외
            if (!string.IsNullOrEmpty(nameKR) &&
                (nameKR == "은서" || nameKR == "예슬" || nameKR == "경현"))
                return false;

            if (!string.IsNullOrEmpty(nameEN) &&
                (string.Equals(nameEN, "Eunseo", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(nameEN, "Yesol", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(nameEN, "Gyeonghyeon", StringComparison.OrdinalIgnoreCase)))
                return false;
        }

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

    bool IsIconCharacter(_CharacterData charData, RankingCharacterInfo charInfo)
    {
        if (charData != null)
        {
            if (!string.IsNullOrEmpty(charData.NameKR) && IconCharacterNamesKR.Contains(charData.NameKR))
                return true;
            if (!string.IsNullOrEmpty(charData.Name) && IconCharacterNamesEN.Contains(charData.Name))
                return true;
        }

        if (charInfo != null)
        {
            if (!string.IsNullOrEmpty(charInfo.nameKR) && IconCharacterNamesKR.Contains(charInfo.nameKR))
                return true;
            if (!string.IsNullOrEmpty(charInfo.name) && IconCharacterNamesEN.Contains(charInfo.name))
                return true;
        }

        return false;
    }

    bool IsIconCharacter(RankingEntry entry)
    {
        if (entry == null)
            return false;

        if (Managers.Data != null && Managers.Data.Characters != null && Managers.Data.Characters.ContainsKey(entry.characterID))
        {
            _CharacterData charData = Managers.Data.Characters[entry.characterID];
            if (charData != null)
            {
                if (!string.IsNullOrEmpty(charData.NameKR) && IconCharacterNamesKR.Contains(charData.NameKR))
                    return true;
                if (!string.IsNullOrEmpty(charData.Name) && IconCharacterNamesEN.Contains(charData.Name))
                    return true;
            }
        }

        if (!string.IsNullOrEmpty(entry.characterName))
        {
            if (IconCharacterNamesKR.Contains(entry.characterName))
                return true;
            if (IconCharacterNamesEN.Contains(entry.characterName))
                return true;
        }

        return false;
    }

    void AdjustGuaranteedTopCharacters(List<RankingEntry> dummyList, List<GuaranteedEntryInfo> infos)
    {
        if (dummyList == null || dummyList.Count == 0 || infos == null || infos.Count == 0)
            return;

        // 스테이지별 보장 캐릭터 상한 순위 (플레이어 제외)
        // - 기본: 20위 이내
        // - 3스테이지: 20위 이내
        // - 4스테이지: 15위 이내
        // - 5스테이지(최종 데뷔): 6위 이내
        int stage = Managers.Game != null ? Managers.Game.Stage : 0;
        int stageMaxRank = 20;
        if (stage == 3) stageMaxRank = 20;
        else if (stage == 4) stageMaxRank = 15;
        else if (stage >= 5) stageMaxRank = 6;

        int maxTargetRank = Mathf.Min(stageMaxRank, dummyList.Count);
        if (maxTargetRank <= 0)
            return;

        List<RankingEntry> snapshot = new List<RankingEntry>(dummyList);
        snapshot.Sort((a, b) => b.benefit.CompareTo(a.benefit));

        // 이미 배정된 순위를 추적 (아이콘 캐릭터들끼리 중복 방지)
        HashSet<int> usedRanks = new HashSet<int>();

        foreach (var info in infos)
        {
            int index = FindGuaranteedEntryIndex(dummyList, info);
            if (index < 0)
                continue;

            RankingEntry oldEntry = dummyList[index];

            // 사용 가능한 순위 목록 생성 (이미 사용된 순위 제외)
            List<int> availableRanks = new List<int>();
            for (int rank = 1; rank <= maxTargetRank; rank++)
            {
                if (!usedRanks.Contains(rank))
                {
                    availableRanks.Add(rank);
                }
            }

            // 사용 가능한 순위가 없으면 스킵
            if (availableRanks.Count == 0)
                continue;

            // 사용 가능한 순위 중 랜덤 선택
            int targetRank = availableRanks[UnityEngine.Random.Range(0, availableRanks.Count)];
            usedRanks.Add(targetRank); // 사용된 순위로 표시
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


    void AssignIconCharactersToTop25(List<RankingEntry> iconCharacters, Dictionary<int, RankingEntry> rankAssignments, 
        HashSet<int> usedRanks, int playerFinalRank, int survivalCount, ref int iconIndex)
    {
        const int MAX_RANK = 20;
        
        for (int i = 0; i < iconCharacters.Count && iconIndex < iconCharacters.Count; i++)
        {
            // 20등 안에서 사용 가능한 순위 찾기
            List<int> availableRanks = new List<int>();
            
            if (playerFinalRank > 0)
            {
                // 플레이어 순위 제외
                for (int rank = 1; rank <= MAX_RANK && rank < playerFinalRank; rank++)
                {
                    if (!usedRanks.Contains(rank))
                        availableRanks.Add(rank);
                }
                for (int rank = playerFinalRank + 1; rank <= MAX_RANK; rank++)
                {
                    if (!usedRanks.Contains(rank))
                        availableRanks.Add(rank);
                }
            }
            else
            {
                // 플레이어가 없는 경우
                for (int rank = 1; rank <= MAX_RANK; rank++)
                {
                    if (!usedRanks.Contains(rank))
                        availableRanks.Add(rank);
                }
            }

            if (availableRanks.Count > 0)
            {
                int targetRank = availableRanks[UnityEngine.Random.Range(0, availableRanks.Count)];
                usedRanks.Add(targetRank);
                bool isEliminated = targetRank > survivalCount;
                
                rankAssignments[targetRank] = new RankingEntry(
                    rank: targetRank,
                    characterID: iconCharacters[iconIndex].characterID,
                    characterName: iconCharacters[iconIndex].characterName,
                    benefit: iconCharacters[iconIndex].benefit,
                    isPlayer: false,
                    isEliminated: isEliminated
                );
                iconIndex++;
            }
        }
    }


    void AssignRemainingIconCharacters(List<RankingEntry> iconCharacters, Dictionary<int, RankingEntry> rankAssignments, 
        int survivalCount, int iconIndex)
    {
        for (int i = iconIndex; i < iconCharacters.Count; i++)
        {
            for (int rank = 1; rank <= 66; rank++)
            {
                if (!rankAssignments.ContainsKey(rank))
                {
                    bool isEliminated = rank > survivalCount;
                    rankAssignments[rank] = new RankingEntry(
                        rank: rank,
                        characterID: iconCharacters[i].characterID,
                        characterName: iconCharacters[i].characterName,
                        benefit: iconCharacters[i].benefit,
                        isPlayer: false,
                        isEliminated: isEliminated
                    );
                    break;
                }
            }
        }
    }


    void AssignRemainingNormalNPCs(List<RankingEntry> normalNPCs, Dictionary<int, RankingEntry> rankAssignments, 
        int survivalCount, ref int normalNPCIndex)
    {
        for (int rank = 1; rank <= 66 && normalNPCIndex < normalNPCs.Count; rank++)
        {
            if (!rankAssignments.ContainsKey(rank))
            {
                bool isEliminated = rank > survivalCount;
                rankAssignments[rank] = new RankingEntry(
                    rank: rank,
                    characterID: normalNPCs[normalNPCIndex].characterID,
                    characterName: normalNPCs[normalNPCIndex].characterName,
                    benefit: normalNPCs[normalNPCIndex].benefit,
                    isPlayer: false,
                    isEliminated: isEliminated
                );
                normalNPCIndex++;
            }
        }
    }

    // 최종 리스트에서 아이콘 / 보장 캐릭터들이 상위 N등 안에 있도록 조정
    // (스테이지별 상한: 기본 20위, 3스테이지 20위, 4스테이지 15위, 5스테이지 6위)
    void AdjustFinalListIconCharacters(List<RankingEntry> finalList, List<GuaranteedEntryInfo> infos)
    {
        if (finalList == null || finalList.Count == 0 || infos == null || infos.Count == 0)
            return;

        int stage = Managers.Game != null ? Managers.Game.Stage : 0;
        int MAX_RANK = 20;
        if (stage == 3) MAX_RANK = 20;
        else if (stage == 4) MAX_RANK = 15;
        else if (stage >= 5) MAX_RANK = 6;

        int survivalCount = GetSurvivalCountForStage(stage);

        // 이미 배정된 순위를 추적 (아이콘 캐릭터들끼리 중복 방지)
        HashSet<int> usedRanks = new HashSet<int>();

        // 먼저 25등 안에 있는 아이콘 캐릭터들의 순위를 기록
        foreach (var info in infos)
        {
            for (int i = 0; i < finalList.Count; i++)
            {
                var entry = finalList[i];
                if (entry.isPlayer)
                    continue;

                bool isIconCharacter = false;
                if (info.CharacterID >= 0 && entry.characterID == info.CharacterID)
                    isIconCharacter = true;
                else if (!string.IsNullOrEmpty(info.NameKR) && entry.characterName == info.NameKR)
                    isIconCharacter = true;

                if (isIconCharacter && entry.rank <= MAX_RANK)
                {
                    usedRanks.Add(entry.rank);
                    break;
                }
            }
        }

        foreach (var info in infos)
        {
            // 아이콘 캐릭터 찾기
            RankingEntry iconEntry = null;
            int iconIndex = -1;
            for (int i = 0; i < finalList.Count; i++)
            {
                var entry = finalList[i];
                if (entry.isPlayer)
                    continue;

                if (info.CharacterID >= 0 && entry.characterID == info.CharacterID)
                {
                    iconEntry = entry;
                    iconIndex = i;
                    break;
                }

                if (!string.IsNullOrEmpty(info.NameKR) && entry.characterName == info.NameKR)
                {
                    iconEntry = entry;
                    iconIndex = i;
                    break;
                }
            }

            if (iconEntry == null || iconIndex < 0)
                continue;

            // 현재 순위 확인
            int currentRank = iconEntry.rank;

            // 상한(MAX_RANK) 밖에 있으면 MAX_RANK 안으로 이동
            if (currentRank > MAX_RANK)
            {
                // 사용 가능한 순위 목록 생성 (플레이어가 아니고 이미 사용되지 않은 순위)
                List<int> availableRanks = new List<int>();
                for (int rank = 1; rank <= MAX_RANK; rank++)
                {
                    // finalList에서 해당 rank를 가진 엔트리 찾기
                    bool rankExists = false;
                    bool isPlayerOrUsed = usedRanks.Contains(rank);
                    
                    if (!isPlayerOrUsed)
                    {
                        foreach (var entry in finalList)
                        {
                            if (entry.rank == rank)
                            {
                                if (entry.isPlayer)
                                {
                                    isPlayerOrUsed = true;
                                }
                                rankExists = true;
                                break;
                            }
                        }
                    }
                    
                    if (rankExists && !isPlayerOrUsed)
                    {
                        availableRanks.Add(rank);
                    }
                }

                // 사용 가능한 순위가 없으면 스킵
                if (availableRanks.Count == 0)
                    continue;

                // 사용 가능한 순위 중 랜덤 선택
                int targetRank = availableRanks[UnityEngine.Random.Range(0, availableRanks.Count)];
                usedRanks.Add(targetRank); // 사용된 순위로 표시
                
                // finalList에서 targetRank를 가진 엔트리 찾기
                int targetIndex = -1;
                for (int i = 0; i < finalList.Count; i++)
                {
                    if (finalList[i].rank == targetRank)
                    {
                        targetIndex = i;
                        break;
                    }
                }

                if (targetIndex >= 0 && targetIndex < finalList.Count)
                {
                    // 순위 교환
                    RankingEntry targetEntry = finalList[targetIndex];
                    
                    // 새 순위 기준으로 탈락 여부 재계산
                    bool iconEliminated = survivalCount > 0 ? targetRank > survivalCount : iconEntry.isEliminated;
                    bool targetEliminated = survivalCount > 0 ? currentRank > survivalCount : targetEntry.isEliminated;

                    finalList[iconIndex] = new RankingEntry(
                        rank: targetRank,
                        characterID: iconEntry.characterID,
                        characterName: iconEntry.characterName,
                        benefit: iconEntry.benefit,
                        isPlayer: iconEntry.isPlayer,
                        isEliminated: iconEliminated
                    );

                    finalList[targetIndex] = new RankingEntry(
                        rank: currentRank,
                        characterID: targetEntry.characterID,
                        characterName: targetEntry.characterName,
                        benefit: targetEntry.benefit,
                        isPlayer: targetEntry.isPlayer,
                        isEliminated: targetEliminated
                    );
                }
            }
            else if (currentRank <= MAX_RANK)
            {
                // 이미 25등 안에 있으면 사용된 순위로 표시
                usedRanks.Add(currentRank);
            }
        }

        // 파이널 스테이지(5)에서는 핵심 아이콘 6명(지안/초하/연우/승연/차현/희나)이
        // 반드시 1~6위 안에 들어가도록 한 번 더 강제 정렬
        if (stage >= 5)
        {
            ForceCoreIconDebutTop6(finalList, survivalCount);
        }

        // rank 순으로 다시 정렬
        finalList.Sort((a, b) => a.rank.CompareTo(b.rank));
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

    void ForceCoreIconDebutTop6(List<RankingEntry> finalList, int survivalCount)
    {
        if (finalList == null || finalList.Count == 0)
            return;

        // 파이널이 아니면 실행하지 않음
        int stage = Managers.Game != null ? Managers.Game.Stage : 0;
        if (stage < 5)
            return;

        // 핵심 아이콘 캐릭터: IconCharacterNamesKR/EN 기준으로 판별 (데이터 이름 오차 대비)
        List<int> coreIndices = new List<int>();
        for (int i = 0; i < finalList.Count; i++)
        {
            var e = finalList[i];
            if (e.isPlayer)
                continue;

            if (IsIconCharacter(e))
                coreIndices.Add(i);
        }

        if (coreIndices.Count == 0)
            return;

        // 목표 순위: 1~6 (핵심 아이콘 수만큼만 사용)
        int maxCore = Mathf.Min(coreIndices.Count, 6);
        for (int idx = 0; idx < maxCore; idx++)
        {
            int targetRank = idx + 1; // 1~6

            int coreIndex = coreIndices[idx];
            if (coreIndex < 0 || coreIndex >= finalList.Count)
                continue;

            var coreEntry = finalList[coreIndex];

            // 이미 원하는 순위면 탈락 여부만 보정
            if (coreEntry.rank == targetRank)
            {
                bool coreEliminated = survivalCount > 0 ? targetRank > survivalCount : coreEntry.isEliminated;
                finalList[coreIndex] = new RankingEntry(
                    rank: targetRank,
                    characterID: coreEntry.characterID,
                    characterName: coreEntry.characterName,
                    benefit: coreEntry.benefit,
                    isPlayer: coreEntry.isPlayer,
                    isEliminated: coreEliminated
                );
                continue;
            }

            // targetRank 에 있는 엔트리 찾기
            int targetIndex = -1;
            for (int i = 0; i < finalList.Count; i++)
            {
                if (finalList[i].rank == targetRank)
                {
                    targetIndex = i;
                    break;
                }
            }

            if (targetIndex < 0 || targetIndex >= finalList.Count)
                continue;

            var targetEntry = finalList[targetIndex];

            // 플레이어 순위는 건드리지 않음
            if (targetEntry.isPlayer)
                continue;

            int currentRank = coreEntry.rank;

            bool coreEliminated2 = survivalCount > 0 ? targetRank > survivalCount : coreEntry.isEliminated;
            bool targetEliminated2 = survivalCount > 0 ? currentRank > survivalCount : targetEntry.isEliminated;

            // 핵심 아이콘을 targetRank 로 올리고, 기존 엔트리는 내려보냄
            finalList[coreIndex] = new RankingEntry(
                rank: targetRank,
                characterID: coreEntry.characterID,
                characterName: coreEntry.characterName,
                benefit: coreEntry.benefit,
                isPlayer: coreEntry.isPlayer,
                isEliminated: coreEliminated2
            );

            finalList[targetIndex] = new RankingEntry(
                rank: currentRank,
                characterID: targetEntry.characterID,
                characterName: targetEntry.characterName,
                benefit: targetEntry.benefit,
                isPlayer: targetEntry.isPlayer,
                isEliminated: targetEliminated2
            );
        }
    }
}
