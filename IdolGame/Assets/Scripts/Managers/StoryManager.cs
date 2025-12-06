using UnityEngine;
using System;
using System.Collections.Generic;

public class StoryManager
{
    const int first = 1001;
    public int startID;
    public int curID;
    private int _lastID;
    private bool _isEliminationStory = false;
    
    // 탈락 스토리 모드 여부 확인용 프로퍼티
    public bool IsEliminationStory => _isEliminationStory;

    private int lastID
    {
        get { return _lastID; }
        set { _lastID = value; }
    }

    // 현재 스테이지에서 공통→캐릭터 전환 여부
    private bool _didSwitchToCharacter;

    // 대사 히스토리 (지금까지 나온 모든 대사 저장)
    private List<DialogueData> _dialogueHistory = new List<DialogueData>();

    // 대사 히스토리 접근
    public List<DialogueData> DialogueHistory => _dialogueHistory;

    // 현재 대사를 히스토리에 추가 (중복 방지)
    public void AddToHistory(DialogueData dialogue)
    {
        if (dialogue == null)
            return;
            
        // 마지막 대사와 같은 ID면 추가하지 않음 (같은 대사를 다시 보는 경우)
        if (_dialogueHistory.Count > 0)
        {
            var lastDialogue = _dialogueHistory[_dialogueHistory.Count - 1];
            if (lastDialogue != null && lastDialogue.DialogueID == dialogue.DialogueID)
            {
                return;
            }
        }
        
        _dialogueHistory.Add(dialogue);
    }

    // 히스토리 초기화 (새 게임 시작 시)
    public void ClearHistory()
    {
        _dialogueHistory.Clear();
    }

    // 스토리 매니저 완전 초기화 (새 게임 시작 시)
    public void Reset()
    {
        startID = first;
        curID = first;
        _lastID = 0;
        _isEliminationStory = false;
        _didSwitchToCharacter = false;
        _dialogueHistory.Clear();
        Debug.Log("[StoryManager] 스토리 매니저 초기화 완료");
    }

    // 이번 라운드의 모든 스토리(공통+캐릭터)가 끝났는지 확인
    public bool IsRoundComplete
    {
        get
        {
            int round = Managers.Game != null ? Managers.Game.StoryStage : 1;
            if (round == 1)
            {
                // 1회차는 공통만 있으므로 스토리 끝나면 완료
                return didStoryEnd;
            }
            else
            {
                // 2회차 이상은 캐릭터 전환 후 스토리 끝나면 완료
                return _didSwitchToCharacter && didStoryEnd;
            }
        }
    }

    // 스토리 라운드(StoryStage)에 따른 시작 ID 계산 (1회차=1001, 2회차=2001 ...)
    public void UpdateRoundBasedID()
    {
        if (Managers.Game == null)
        {
            Debug.LogWarning("[StoryManager] GameManager가 아직 초기화되지 않았습니다.");
            startID = first;
            curID = first;
            _didSwitchToCharacter = false;
            return;
        }

        int round = Managers.Game.StoryStage;
        Debug.Log($"[StoryManager] UpdateRoundBasedID() 호출 - StoryStage: {round}");
        
        if (round <= 1)
        {
            startID = first; // 1001
            curID = first;
        }
        else
        {
            startID = round * 1000 + 1; // 예: 2회차=2001
            curID = startID;
        }
        _didSwitchToCharacter = false;
        Debug.Log($"[StoryManager] 스토리 라운드 {round} 시작 ID: {startID}, curID: {curID} (공통 먼저)");
    }

    public void StartEliminationStory()
    {
        // 스토리 ID 1부터 시작 (캐릭터 스토리에서 로드)
        StartEliminationStoryWithID(1);
    }

    public void StartEliminationStoryWithID(int storyID = 1)
    {
        _isEliminationStory = (storyID == 1); // ID 1일 때만 탈락 스토리 모드
        int eliminationStoryID = storyID;

        // ID가 8001이면 일반 스토리로 처리 (탈락 스토리 모드 아님)
        if (storyID == 8001)
        {
            _isEliminationStory = false;
            startID = eliminationStoryID;
            curID = eliminationStoryID;
            _didSwitchToCharacter = false;
            
            Debug.Log($"[StoryManager] 최종 탈락 스토리 시작 - ID: {curID}");
            
            if (!Managers.Data.Stories.ContainsKey(eliminationStoryID))
            {
                Debug.LogWarning($"[StoryManager] 탈락 스토리 ID {eliminationStoryID}이 로드되지 않았습니다.");
            }
            return;
        }

        // ID 1인 경우: 캐릭터 스토리에서 ID < 1000인 모든 대사 로드
        if (Managers.Game == null || Managers.Game.MainCharacter == null)
        {
            Debug.LogWarning("[StoryManager] 탈락 스토리를 시작하려면 MainCharacter 정보가 필요합니다.");
            startID = eliminationStoryID;
            curID = eliminationStoryID;
            _didSwitchToCharacter = false;
            return;
        }

        string characterName = Managers.Game.MainCharacter.Name;
        string fileBase = GetCharacterDataFileBase(characterName);
        if (string.IsNullOrEmpty(fileBase))
        {
            Debug.LogWarning($"[StoryManager] 탈락 스토리를 시작할 수 없습니다. 캐릭터({characterName}) 데이터 파일을 찾을 수 없습니다.");
        }
        else
        {
            // 중간 탈락 스토리: 공통 스토리 없이 캐릭터 스토리만 사용
            // 현재 라운드의 공통 스토리 데이터 제거 (ID 1000대 이상)
            int currentRound = Managers.Game.StoryStage;
            int commonStartID = currentRound <= 1 ? 1001 : currentRound * 1000 + 1;
            int commonEndID = (currentRound + 1) * 1000;
            
            // 공통 스토리 범위의 데이터 제거
            List<int> keysToRemove = new List<int>();
            if (Managers.Data != null && Managers.Data.Stories != null)
            {
                foreach (var key in Managers.Data.Stories.Keys)
                {
                    if (key >= commonStartID && key < commonEndID)
                    {
                        keysToRemove.Add(key);
                    }
                }
                
                foreach (var key in keysToRemove)
                {
                    Managers.Data.Stories.Remove(key);
                }
                
                if (keysToRemove.Count > 0)
                {
                    Debug.Log($"[StoryManager] 중간 탈락 스토리 모드 - 공통 스토리 데이터 제거 ({keysToRemove.Count}개, ID 범위: {commonStartID}~{commonEndID - 1})");
                }
            }
            
            // ID < 1000인 모든 대사 로드 (1, 2, 3... 연속적으로 사용)
            LoadEntireCharacterStory(fileBase);
        }

        startID = eliminationStoryID;
        curID = eliminationStoryID;
        _didSwitchToCharacter = true; // 탈락 스토리는 캐릭터 스토리만 사용하므로 true로 설정
        
        Debug.Log($"[StoryManager] 중간 탈락 스토리 시작 - ID: {curID} (캐릭터:{characterName}, 공통 스토리 제외)");
        
        if (!Managers.Data.Stories.ContainsKey(eliminationStoryID))
        {
            Debug.LogWarning($"[StoryManager] 탈락 스토리 ID {eliminationStoryID}이 로드되지 않았습니다. 캐릭터 스토리 파일({fileBase})에 DialogueID=1이 있는지 확인하세요.");
        }
    }


    public void StartStoryWithID(int storyID)
    {
        _isEliminationStory = false;

        // 엔딩/특수 스토리(7001, 8001 등)는 공통→캐릭터 전환 로직을 타지 않도록
        // 이미 캐릭터 파트로 전환된 상태로 취급한다.
        // (NextLine()에서 공통 스토리 체크 분기를 건너뛰게 하기 위함)
        if (storyID >= 7001 && storyID < 9000)
            _didSwitchToCharacter = true;
        else
            _didSwitchToCharacter = false;

        startID = storyID;
        curID = storyID;

        Debug.Log($"[StoryManager] 스토리 시작 - ID: {curID}");
        
        if (!Managers.Data.Stories.ContainsKey(storyID))
        {
            Debug.LogWarning($"[StoryManager] 스토리 ID {storyID}이 로드되지 않았습니다. 스토리 데이터 파일에 해당 ID가 있는지 확인하세요.");
        }
    }

    // 캐릭터 이름 → JSON 파일 베이스명 매핑
    private string GetCharacterDataFileBase(string characterName)
    {
        if (string.IsNullOrEmpty(characterName))
            return null;

        // Name 값 기준(Define.Characters): Choha, Jian, Yeonwoo, Seungyeon, Chahyun, Heena
        #region 캐릭터 이름
        switch (characterName)
        {
            case "Choha": return "ChohaData";
            case "Jian": return "JianData";
            case "Yeonwoo": return "YeonWooData";   // 파일은 YeonWooData.json
            case "Seungyeon": return "SeungYeonData"; // 파일은 SeungYeonData.json
            case "Chahyun": return "ChaHyunData";   // 파일은 ChaHyunData.json
            case "Heena": return "HeeNaData";       // 파일은 HeeNaData.json
            default:
                // 혹시 모를 변형값(한글표기 등) 간단 보정
                string lower = characterName.ToLowerInvariant();
                if (lower.Contains("choha")) return "ChohaData";
                if (lower.Contains("jian")) return "JianData";
                if (lower.Contains("yeonwoo") || lower.Contains("yeon-woo")) return "YeonWooData";
                if (lower.Contains("seungyeon") || lower.Contains("seung-yeon")) return "SeungYeonData";
                if (lower.Contains("chahyun") || lower.Contains("cha-hyun")) return "ChaHyunData";
                if (lower.Contains("heena") || lower.Contains("hee-na")) return "HeeNaData";
                return null;
        }
        #endregion
    }

    private void LoadEntireCharacterStory(string fileBase)
    {
        if (Managers.Data == null)
            return;

        var characterStoryLoader = Managers.Data.LoadData<DialogueDataLoader>(fileBase);
        if (characterStoryLoader == null || characterStoryLoader.data == null)
        {
            Debug.LogWarning($"[StoryManager] {fileBase} 파일을 찾을 수 없거나 데이터가 비었습니다.");
            return;
        }

        int loadedCount = 0;
        foreach (var dialogue in characterStoryLoader.data)
        {
            if (dialogue == null)
                continue;

            // 중간 탈락 스토리는 ID < 1000인 대사만 로드 (1, 2, 3...)
            if (dialogue.DialogueID >= 1000)
                continue;

            if (Managers.Data.Stories.ContainsKey(dialogue.DialogueID))
                Managers.Data.Stories[dialogue.DialogueID] = dialogue;
            else
                Managers.Data.Stories.Add(dialogue.DialogueID, dialogue);

            loadedCount++;
        }

        Debug.Log($"[StoryManager] 탈락 스토리용 캐릭터 데이터 로드 완료: {fileBase} (ID < 1000, {loadedCount}개 대사)");
    }

    /// <summary>
    /// 특정 ID부터 연속된 캐릭터 스토리 로드 (데뷔/최종탈락 스토리용)
    /// </summary>
    public void LoadCharacterStoryForSpecificID(string characterName, int startStoryID)
    {
        if (string.IsNullOrEmpty(characterName))
        {
            Debug.LogWarning("[StoryManager] 캐릭터 이름이 비어있습니다.");
            return;
        }

        string fileBase = GetCharacterDataFileBase(characterName);
        if (string.IsNullOrEmpty(fileBase))
        {
            Debug.LogWarning($"[StoryManager] 지원되지 않는 캐릭터 이름: {characterName}");
            return;
        }

        Debug.Log($"[StoryManager] 연속 ID 캐릭터 스토리 로드 시도: {fileBase}, 시작 ID: {startStoryID}");
        
        var characterStoryLoader = Managers.Data.LoadData<DialogueDataLoader>(fileBase);
        if (characterStoryLoader != null && characterStoryLoader.data != null)
        {
            int loadedCount = 0;
            int maxCharacterID = -1;

            // 1) 캐릭터 스토리 로드 (시작 ID 이후 연속 구간)
            foreach (var dialogue in characterStoryLoader.data)
            {
                // 시작 ID부터 연속된 ID들만 로드 (다음 1000대 시작 전까지, 예: 7001~7999, 8001~8999)
                int dialogueID = dialogue.DialogueID;
                int baseID = (startStoryID / 1000) * 1000; // 7001 -> 7000, 8001 -> 8000
                int nextBaseID = baseID + 1000;           // 8000, 9000
                
                if (dialogueID >= startStoryID && dialogueID < nextBaseID)
                {
                    if (Managers.Data.Stories.ContainsKey(dialogue.DialogueID))
                        Managers.Data.Stories[dialogue.DialogueID] = dialogue;
                    else
                        Managers.Data.Stories.Add(dialogue.DialogueID, dialogue);

                    if (dialogueID > maxCharacterID)
                        maxCharacterID = dialogueID;

                    loadedCount++;
                }
            }

            // 2) 캐릭터 스토리가 끝난 이후의 공통 스토리는 제거
            //    → 예: 공통 4004가 남아 있어도, 캐릭터 스토리가 4003에서 끝나면 4004는 보여주지 않도록 제거
            if (maxCharacterID >= startStoryID)
            {
                int baseID = (startStoryID / 1000) * 1000;
                int nextBaseID = baseID + 1000;

                for (int id = maxCharacterID + 1; id < nextBaseID; id++)
                {
                    if (Managers.Data.Stories.ContainsKey(id))
                    {
                        Managers.Data.Stories.Remove(id);
                    }
                }
            }

            Debug.Log($"[StoryManager] 연속 ID 캐릭터 스토리 로드 완료: {fileBase} (시작 ID: {startStoryID}, {loadedCount}개 대사, 마지막 ID: {maxCharacterID})");
        }
        else
        {
            Debug.LogWarning($"[StoryManager] {fileBase} 파일을 찾을 수 없거나 데이터가 비었습니다.");
        }
    }

    // 캐릭터별 스토리 데이터 로드 (현재 회차에 해당하는 ID만)
    public void LoadCharacterStory(string characterName)
    {
        if (string.IsNullOrEmpty(characterName))
        {
            Debug.LogWarning("[StoryManager] 캐릭터 이름이 비어있습니다.");
            return;
        }

        string fileBase = GetCharacterDataFileBase(characterName);
        if (string.IsNullOrEmpty(fileBase))
        {
            Debug.LogWarning($"[StoryManager] 지원되지 않는 캐릭터 이름: {characterName}");
            return;
        }

        int round = Managers.Game != null ? Managers.Game.StoryStage : 1;
        int startID = round <= 1 ? 1001 : round * 1000 + 1;
        int endID = (round + 1) * 1000; // 다음 회차 시작 전까지

        Debug.Log($"[StoryManager] 캐릭터별 스토리 로드 시도: {fileBase}, 회차: {round}, ID 범위: {startID}~{endID - 1}");
        
        var characterStoryLoader = Managers.Data.LoadData<DialogueDataLoader>(fileBase);
        if (characterStoryLoader != null && characterStoryLoader.data != null)
        {
            int loadedCount = 0;
            foreach (var dialogue in characterStoryLoader.data)
            {
                // 현재 회차에 해당하는 ID만 로드
                if (dialogue.DialogueID >= startID && dialogue.DialogueID < endID)
                {
                    if (Managers.Data.Stories.ContainsKey(dialogue.DialogueID))
                        Managers.Data.Stories[dialogue.DialogueID] = dialogue;
                    else
                        Managers.Data.Stories.Add(dialogue.DialogueID, dialogue);
                    loadedCount++;
                }
            }
            Debug.Log($"[StoryManager] {characterName} 스토리 데이터 로드 완료: {loadedCount}개 대화 (회차 {round})");
        }
        else
        {
            Debug.LogWarning($"[StoryManager] {fileBase} 파일을 찾을 수 없거나 데이터가 비어있습니다.");
        }
    }

    /* Init함수의 기능을 초기값 할당으로 대체함
     * public void Init()
        {
            curID = startID;
            Debug.Log($"[StoryManager] 초기화 완료 - 시작 ID: {startID}");
        }*/

    // 스토리 라운드 기준 공통 스토리만 다시 로드
    public void ReloadCommonStoryForCurrentRound()
    {
        if (Managers.Game == null || Managers.Data == null)
            return;

        int round = Managers.Game.StoryStage;
        var storyLoader = Managers.Data.LoadData<DialogueDataLoader>("StoryData");

        if (storyLoader != null && storyLoader.data != null)
        {
            int startID = round <= 1 ? 1001 : round * 1000 + 1;
            int endID = (round + 1) * 1000; // 다음 회차 시작 전까지

            Debug.Log($"[StoryManager] 공통 스토리 재로드: 라운드 {round}, ID 범위 {startID}~{endID}");

            foreach (var dialogue in storyLoader.data)
            {
                if (dialogue.DialogueID >= startID && dialogue.DialogueID < endID)
                {
                    if (Managers.Data.Stories.ContainsKey(dialogue.DialogueID))
                        Managers.Data.Stories[dialogue.DialogueID] = dialogue;
                    else
                        Managers.Data.Stories.Add(dialogue.DialogueID, dialogue);
                }
            }

            Debug.Log("[StoryManager] 공통 스토리 재로드 완료 (라운드)");
        }
    }

    // 현재 대화 라인 프로퍼티
    public DialogueData Line
    {
        get
        {
            if (Managers.Data.Stories != null &&
                Managers.Data.Stories.TryGetValue(curID, out var dlg))
                return dlg;

            Debug.LogWarning($"대화 데이터[{curID}] 없음 → 라운드 기반 시작 ID 시도");
            UpdateRoundBasedID();

            if (Managers.Data.Stories != null &&
                Managers.Data.Stories.TryGetValue(curID, out var fallback))
                return fallback;

            Debug.LogWarning($"[StoryManager] 스토리 라운드 {Managers.Game?.StoryStage} 기반 시작 ID도 없음. 스토리 데이터/키 확인 필요");
            return null;
        }
    }

    bool didSuccess;

    private bool didStoryEnd
    {
        get { return (Managers.Data.Stories.ContainsKey(curID) == false); }
    }

    // 공통 스토리에 특정 ID가 존재하는지 확인 (캐릭터 스토리와 구분)
    private bool IsCommonStoryID(int dialogueID)
    {
        if (Managers.Data == null)
            return false;
            
        int round = Managers.Game != null ? Managers.Game.StoryStage : 1;
        var storyLoader = Managers.Data.LoadData<DialogueDataLoader>("StoryData");
        
        if (storyLoader == null || storyLoader.data == null)
            return false;
            
        int startID = round <= 1 ? 1001 : round * 1000 + 1;
        int endID = (round + 1) * 1000;
        
        // 공통 스토리 범위 내에서만 확인
        if (dialogueID < startID || dialogueID >= endID)
            return false;
            
        // 공통 스토리 데이터에서 직접 확인
        foreach (var dialogue in storyLoader.data)
        {
            if (dialogue.DialogueID == dialogueID)
                return true;
        }
        
        return false;
    }

    // 스토리가 끝나면 false 반환 (공통→캐릭터 전환 지원)
    public bool NextLine()
    {
        // 탈락 스토리 모드일 때는 공통 스토리 전환 로직을 건너뛰고 바로 다음 대사로 진행
        if (_isEliminationStory)
        {
            ++curID;
            Debug.Log($"[StoryManager] NextLine() - 탈락 스토리 모드, curID 증가: {curID}");
            
            // 탈락 스토리 끝 체크
            if (didStoryEnd == true)
            {
                Debug.LogWarning($"탈락 스토리 끝 : {curID}");
                return false;
            }
            
            return true;
        }
        
        int round = Managers.Game != null ? Managers.Game.StoryStage : 1;
        
        // 2회차 이상이고 아직 캐릭터 파트로 전환하지 않았고 캐릭터가 선택되어 있다면
        // 공통 스토리가 끝나는지 확인 (증가 전에 먼저 체크)
        if (round >= 2 && _didSwitchToCharacter == false && Managers.Game?.MainCharacter != null)
        {
            // 다음 ID가 공통 스토리에 있는지 확인 (공통 스토리 데이터만 직접 확인)
            int nextID = curID + 1;
            bool nextIDInCommonStory = IsCommonStoryID(nextID);
            
            Debug.Log($"[StoryManager] 공통 스토리 체크 - curID: {curID}, nextID: {nextID}, 공통 스토리에 존재: {nextIDInCommonStory}");
            
            // 다음 ID가 공통 스토리에 없으면 공통 스토리 종료
            if (!nextIDInCommonStory)
            {
                // 공통 스토리 종료 - 캐릭터 스토리로 전환
                int targetID = round * 1000 + 1; // 2회차 = 2001
                Debug.Log($"[StoryManager] 공통 스토리 종료 감지 - curID: {curID}, nextID: {nextID}, 캐릭터 스토리로 전환: {round}회차, 시작 ID: {targetID}");
                
                // 캐릭터 스토리를 이 시점에 로드(공통과 ID 충돌 방지: 캐릭터가 덮어쓰게 됨)
                LoadCharacterStory(Managers.Game.MainCharacter.Name);
                
                // 캐릭터 스토리 시작 ID로 설정 (증가하지 않고 바로 설정)
                curID = targetID;
                _didSwitchToCharacter = true;
                
                Debug.Log($"[StoryManager] curID를 {targetID}로 설정 완료, 로드된 데이터 확인 중...");
                
                if (Managers.Data.Stories.ContainsKey(curID))
                {
                    Debug.Log($"[StoryManager] 캐릭터 스토리 시작 ID {curID} 확인 완료 - 대사: {(Managers.Data.Stories[curID]?.Dialogue ?? "null").Substring(0, Mathf.Min(20, Managers.Data.Stories[curID]?.Dialogue?.Length ?? 0))}...");
                    return true;
                }
                else
                {
                    Debug.LogWarning($"[StoryManager] 캐릭터 파트 시작 ID가 없음: {curID}. 로드된 데이터를 확인하세요.");
                    return false;
                }
            }
        }
        
        // 일반적인 경우: ID 증가
        ++curID;
        Debug.Log($"[StoryManager] NextLine() - curID 증가: {curID}");
        
        // 일반적인 스토리 끝 체크
        if (didStoryEnd == true)
        {
            Debug.LogWarning($"스토리 끝 : {curID}");
            return false;
        }

        return true;
    }

	// 이전 대사로 이동, 이동 성공 시 true
	public bool PrevLine()
	{
		if (curID <= startID)
		{
			Debug.Log("첫 대사입니다. 더 뒤로 갈 수 없습니다.");
			return false;
		}

		--curID;
		if (Managers.Data.Stories.ContainsKey(curID) == false)
		{
			// 비정상 ID라면 다시 앞으로 복원
			++curID;
			return false;
		}
		return true;
	}
}
