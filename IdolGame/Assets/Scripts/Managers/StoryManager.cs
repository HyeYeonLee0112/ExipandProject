using UnityEngine;
using System;
using System.Collections.Generic;

public class StoryManager
{
    const int first = 1001;
    public int startID;
    public int curID;
    private int _lastID;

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
            
        // 같은 DialogueID가 이미 히스토리에 있는지 확인 (중복 방지)
        // 마지막 대사와 같은 ID면 추가하지 않음 (같은 대사를 다시 보는 경우)
        if (_dialogueHistory.Count > 0)
        {
            var lastDialogue = _dialogueHistory[_dialogueHistory.Count - 1];
            if (lastDialogue != null && lastDialogue.DialogueID == dialogue.DialogueID)
            {
                // 같은 대사면 추가하지 않음 (PrevLine 후 다시 NextLine하는 경우 방지)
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

    // 스테이지에 따른 시작 ID 계산 (1회차=1001, 2회차 이상=스테이지*1000+1)
    //public void UpdateStageBasedID()
    //{
    //    if (Managers.Game == null)
    //    {
    //        Debug.LogWarning("[StoryManager] GameManager가 아직 초기화되지 않았습니다.");
    //        startID = first;
    //        curID = first;
    //        _didSwitchToCharacter = false;
    //        return;
    //    }

    //    int stage = Managers.Game.Stage;
    //    if (stage <= 1)
    //    {
    //        startID = first; // 1001
    //        curID = first;
    //    }
    //    else
    //    {
    //        startID = stage * 1000 + 1; // 예: 2회차=2001
    //        curID = startID;
    //    }
    //    _didSwitchToCharacter = false;
    //    Debug.Log($"[StoryManager] 스테이지 {stage} 시작 ID: {startID} (공통 먼저)");
    //}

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
        Debug.Log($"[StoryManager] 스토리 라운드 {round} 시작 ID: {startID} (공통 먼저)");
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

    // 캐릭터별 스토리 데이터 로드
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

        Debug.Log($"[StoryManager] 캐릭터별 스토리 로드 시도: {fileBase}");
        
        var characterStoryLoader = Managers.Data.LoadData<DialogueDataLoader>(fileBase);
        if (characterStoryLoader != null && characterStoryLoader.data != null)
        {
            foreach (var dialogue in characterStoryLoader.data)
            {
                if (Managers.Data.Stories.ContainsKey(dialogue.DialogueID))
                    Managers.Data.Stories[dialogue.DialogueID] = dialogue;
                else
                    Managers.Data.Stories.Add(dialogue.DialogueID, dialogue);
            }
            Debug.Log($"[StoryManager] {characterName} 스토리 데이터 로드 완료: {characterStoryLoader.data.Count}개 대화");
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

    // 현재 회차의 공통 스토리만 다시 로드 (캐릭터 스토리 데이터와의 충돌 방지)
    public void ReloadCommonStoryForCurrentStage()
    {
        if (Managers.Game == null || Managers.Data == null)
            return;

        int stage = Managers.Game.StoryStage;
        var storyLoader = Managers.Data.LoadData<DialogueDataLoader>("StoryData");
        
        if (storyLoader != null && storyLoader.data != null)
        {
            int startID = stage <= 1 ? 1001 : stage * 1000 + 1;
            int endID = (stage + 1) * 1000; // 다음 회차 시작 전까지
            
            Debug.Log($"[StoryManager] 공통 스토리 재로드: 스토리 라운드 {stage}, ID 범위 {startID}~{endID}");
            
            foreach (var dialogue in storyLoader.data)
            {
                // 현재 회차 범위의 공통 스토리만 다시 로드
                if (dialogue.DialogueID >= startID && dialogue.DialogueID < endID)
                {
                    if (Managers.Data.Stories.ContainsKey(dialogue.DialogueID))
                    {
                        Managers.Data.Stories[dialogue.DialogueID] = dialogue;
                    }
                    else
                    {
                        Managers.Data.Stories.Add(dialogue.DialogueID, dialogue);
                    }
                }
            }
            
            Debug.Log($"[StoryManager] 공통 스토리 재로드 완료");
        }
    }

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

    // 스토리가 끝나면 false 반환 (공통→캐릭터 전환 지원)
    public bool NextLine()
    {
        ++curID;
        if (didStoryEnd == true)
        {
            int round = Managers.Game != null ? Managers.Game.StoryStage : 1;
            // 2회차 이상, 아직 캐릭터 파트로 전환하지 않았고 캐릭터가 선택되어 있다면
            if (round >= 2 && _didSwitchToCharacter == false && Managers.Game?.MainCharacter != null)
            {
                // 캐릭터 스토리를 이 시점에 로드(공통과 ID 충돌 방지: 캐릭터가 덮어쓰게 됨)
                LoadCharacterStory(Managers.Game.MainCharacter.Name);
                // 동일 회차 시작 ID로 점프 (예: 2회차 = 2001)
                curID = round * 1000 + 1;
                _didSwitchToCharacter = true;
                if (Managers.Data.Stories.ContainsKey(curID))
                    return true;
                else
                {
                    Debug.LogWarning($"[StoryManager] 캐릭터 파트 시작 ID가 없음: {curID}");
                    return false;
                }
            }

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
