using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using TMPro;

public class UI_Ranking : UI_Scene
{
    #region Enum
    enum Btns
    {
        SkipButton,
    }
    enum GameObjects
    {
        CharacterObj,
    }

    enum Trans
    {
        DebutTransform,
        OtherTransform,
    }

    enum Texts
    {
        StageText,      // 스테이지 표시 텍스트
        RankingTitleText, // 순위 제목 텍스트
    }
    #endregion

    private List<GameObject> rankingObjects = new List<GameObject>(); // OtherTransform용 순위 오브젝트 리스트(최대 15)
    private List<GameObject> debutObjects = new List<GameObject>();   // DebutTransform용 오브젝트 리스트(최대 6)
    private Transform _otherTransform;
    private Transform _debutTransform;
    private const int PAGE_OTHER_COUNT = 15; // OtherTransform 1페이지 표시 수
    private const int FINAL_DEBUT_COUNT = 6; // 최종 데뷔 인원 수

    // 페이징 상태
    private List<RankingEntry> _allEntries; // 정렬된 전체 순위 (rank 1이 앞)
    private int _nextExclusiveIndex; // 다음에 소비할 상한 인덱스(Other 영역용), [0, _nextExclusiveIndex) 중 아직 표시 안 한 구간
    private bool _showingDebut = false; // 데뷔 6명 표시 중인지
    private bool _isFinalStage = false; // 최종 스테이지(데뷔)인지
    private int _finalStagePageIndex = 0; // 최종 스테이지에서 페이지 인덱스 (0: 7~21위, 1: 1~6위, 2: 종료)

    public override bool Init()
    {
        Bind<Button>(typeof(Btns));
        Bind<GameObject>(typeof(GameObjects));
        // 비활성 트랜스폼까지 탐색
        Bind<Transform>(typeof(Trans), true);
        Bind<TextMeshProUGUI>(typeof(Texts));
        //AddUIEvent(GetButton((int)Btns.SkipButton).gameObject, OnClickSkip);
        // 아무데나 클릭 시 다음 장으로 진행
        AddUIEvent(this.gameObject, OnClickNextPage);

        // 캐시: 컨테이너
        _otherTransform = FindTransformByNames("OtherTransform", "Other");
        _debutTransform = FindTransformByNames("DebutTransform", "Debut");

        // 순위 오브젝트 생성 (Other 15개, Debut 6개)
        CreateCharacterObjects();
        CreateDebutObjects();

        // 순위 UI 초기화 (나중에 실제 데이터로 교체될 예정)
        InitializeRankingUI();

        return true;
    }

    void CreateCharacterObjects()
    {
        Transform otherTransform = Get<Transform>((int)Trans.OtherTransform);
        if (otherTransform == null)
            otherTransform = FindTransformByNames("OtherTransform", "Other");

        GameObject originalCharacterObj = Get<GameObject>((int)GameObjects.CharacterObj);
        if (originalCharacterObj == null)
            originalCharacterObj = Util.FindChild(this.gameObject, "CharacterObj", true);

        if (otherTransform == null)
        {
            Debug.LogError("OtherTransform을 찾을 수 없습니다.");
            return;
        }

        rankingObjects.Clear();

        // 1) OtherTransform 하위에 이미 배치된 CharacterObj_* 수집
        List<GameObject> existing = new List<GameObject>();
        for (int i = 0; i < otherTransform.childCount; i++)
        {
            Transform child = otherTransform.GetChild(i);
            if (child == null) continue;
            if (child.name.StartsWith("CharacterObj"))
                existing.Add(child.gameObject);
        }
        existing.Sort((a, b) => string.CompareOrdinal(a.name, b.name));

        // 2) 수집된 것을 우선 사용
        for (int i = 0; i < existing.Count && rankingObjects.Count < PAGE_OTHER_COUNT; i++)
        {
            rankingObjects.Add(existing[i]);
        }

        // 3) 부족하면 템플릿에서 복제하여 채움
        if (rankingObjects.Count < PAGE_OTHER_COUNT)
        {
            // 템플릿 찾기: 기존 수집에서 첫 아이템, 없으면 별도 검색한 originalCharacterObj
            GameObject template = existing.Count > 0 ? existing[0] : originalCharacterObj;
            if (template == null)
            {
                Debug.LogError("CharacterObj 템플릿을 찾을 수 없습니다.");
                return;
            }

            int need = PAGE_OTHER_COUNT - rankingObjects.Count;
            for (int i = 0; i < need; i++)
            {
                GameObject clone = Instantiate(template, otherTransform);
                clone.name = $"CharacterObj_{rankingObjects.Count}";
                rankingObjects.Add(clone);
            }
        }
    }

    void CreateDebutObjects()
    {
        // 1) DebutTransform 찾기 (비활성 포함)
        Transform debutTransform = Get<Transform>((int)Trans.DebutTransform);
        if (debutTransform == null)
            debutTransform = FindTransformByNames("DebutTransform", "Debut");
        if (debutTransform == null)
        {
            Debug.LogError("[UI_Ranking] DebutTransform을 찾을 수 없습니다. 프리팹 이름을 확인하세요.");
            return;
        }

        debutObjects.Clear();

        // 2) DebutTransform 하위에 이미 배치된 CharacterObj_0~5를 우선 사용
        List<GameObject> existing = new List<GameObject>();
        for (int i = 0; i < debutTransform.childCount; i++)
        {
            Transform child = debutTransform.GetChild(i);
            if (child == null) continue;
            if (child.name.StartsWith("CharacterObj"))
            {
                existing.Add(child.gameObject);
            }
        }

        // 이름 뒤에 인덱스가 붙은 경우(예: CharacterObj_0~5), 숫자 추출하여 정렬
        existing.Sort((a, b) =>
        {
            int indexA = ExtractNumberFromName(a.name);
            int indexB = ExtractNumberFromName(b.name);
            return indexA.CompareTo(indexB);
        });

        // 최대 6개만 사용
        for (int i = 0; i < Mathf.Min(FINAL_DEBUT_COUNT, existing.Count); i++)
        {
            existing[i].SetActive(false);
            debutObjects.Add(existing[i]);
        }
    }

    private int ExtractNumberFromName(string name)
    {
        // 이름에서 숫자 추출 (예: "CharacterObj_0" -> 0, "CharacterObj_5" -> 5)
        int lastUnderscore = name.LastIndexOf('_');
        if (lastUnderscore >= 0 && lastUnderscore < name.Length - 1)
        {
            string numberPart = name.Substring(lastUnderscore + 1);
            if (int.TryParse(numberPart, out int result))
            {
                return result;
            }
        }
        // 숫자를 찾을 수 없으면 이름 전체를 비교 (fallback)
        return int.MaxValue;
    }

    private Transform FindTransformByNames(params string[] names)
    {
        foreach (var n in names)
        {
            var t = Util.FindChild<Transform>(this.gameObject, n, true);
            if (t != null) return t;
        }
        return null;
    }

    /// <summary>
    /// 순위 UI 초기화 (나중에 실제 순위 데이터로 교체)
    /// </summary>
    void InitializeRankingUI()
    {
        // 현재 스테이지 확인
        int currentStage = Managers.Game != null ? Managers.Game.Stage : 0;
        bool isFinalStage = currentStage >= 5; // 마지막 스테이지(데뷔) 확인

        _isFinalStage = isFinalStage;
        _finalStagePageIndex = 0;

        // 스테이지 텍스트 표시
        if (GetText((int)Texts.StageText) != null)
        {
            if (isFinalStage)
                GetText((int)Texts.StageText).text = "최종 데뷔";
            else
                GetText((int)Texts.StageText).text = $"{currentStage + 1}차 경연 순위";
        }

        if (GetText((int)Texts.RankingTitleText) != null)
        {
            GetText((int)Texts.RankingTitleText).text = isFinalStage ? "데뷔" : "순위";
        }

        // RankManager에서 순위 생성 (rank 1이 앞에 오는 내림차순 구조)
        _allEntries = Managers.Rank.CreateDummyRankingData();

        if (isFinalStage)
        {
            // 최종 스테이지: 7~21위 → 1~6위 순서로 두 페이지만 사용
            _showingDebut = false;
            ShowNextPage();
        }
        else
        {
            // OtherTransform에서는 끝에서부터 15명씩 보여주고, 마지막 6명은 DebutTransform에 표시
            // 마지막 순위(최하위)부터 표시하기 위해 끝 인덱스부터 시작
            _nextExclusiveIndex = _allEntries.Count; // 전체 끝에서부터 15명씩 소비, 남은 인원이 6 이하면 데뷔 페이지
            _showingDebut = false;

            // 첫 페이지 표시
            ShowNextPage();
        }
    }

    /// <summary>
    /// 순위 데이터를 받아서 UI에 표시하는 메서드 (틀만 잡아둠)
    /// </summary>
    /// <param name="rankingList">순위 리스트 (베네핏 내림차순 정렬된 상태로 받을 예정)</param>
    public void UpdateRankingDisplay(List<RankingEntry> rankingList)
    {
        if (rankingList == null || rankingList.Count == 0)
        {
            // 임시 데이터로 표시 (나중에 제거)
            DisplayTempRanking();
            return;
        }

        // 순위 개수만큼만 표시
        int displayCount = Mathf.Min(rankingList.Count, PAGE_OTHER_COUNT);

        for (int i = 0; i < displayCount; i++)
        {
            if (i >= rankingObjects.Count) break;

            RankingEntry entry = rankingList[i];
            UpdateRankingItem(rankingObjects[i], entry);
        }

        // 나머지는 비활성화
        for (int i = displayCount; i < rankingObjects.Count; i++)
        {
            rankingObjects[i].SetActive(false);
        }
    }

    /// <summary>
    /// NPC 캐릭터에게 NPC1~NPC6 중 하나의 아이콘 번호를 반환 (일관성 유지)
    /// </summary>
    /// <param name="entry">순위 데이터</param>
    /// <returns>1~6 사이의 NPC 아이콘 번호</returns>
    int GetNPCIconNumber(RankingEntry entry)
    {
        // characterID나 characterName의 해시값을 사용해서 1~6 사이의 숫자 결정
        // 같은 NPC는 항상 같은 이미지를 사용하도록 일관성 유지
        int hashValue = 0;
        
        if (entry.characterID != -1)
        {
            // characterID가 있으면 ID 기반
            hashValue = entry.characterID;
        }
        else if (!string.IsNullOrEmpty(entry.characterName))
        {
            // characterName 기반 해시
            hashValue = entry.characterName.GetHashCode();
        }
        else
        {
            // 둘 다 없으면 rank 기반
            hashValue = entry.rank;
        }
        
        // 1~6 사이의 숫자로 변환
        int npcNumber = (Mathf.Abs(hashValue) % 6) + 1;
        return npcNumber;
    }

    /// <summary>
    /// 개별 순위 아이템 UI 업데이트
    /// UI 구조: CharacterObj -> CharacterIcon, CharacterRank/Text (TMP), CharacterName/Text (TMP)
    /// </summary>
    /// <param name="itemObj">순위 아이템 GameObject (CharacterObj)</param>
    /// <param name="entry">순위 데이터</param>
    void UpdateRankingItem(GameObject itemObj, RankingEntry entry)
    {
        if (itemObj == null) return;

        itemObj.SetActive(true);

        // 캐릭터 데이터 (아이콘 로딩용)
        _CharacterData charData = null;
        if (Managers.Data != null && Managers.Data.Characters != null && Managers.Data.Characters.ContainsKey(entry.characterID))
            charData = Managers.Data.Characters[entry.characterID];

        // 탈락 여부에 따른 색상 처리
        bool isEliminated = entry.isEliminated;
        bool isPlayer = entry.isPlayer;
        Color nameColor = isPlayer
            ? (ColorUtility.TryParseHtmlString("#9520b6", out var c) ? c : new Color(149f / 255f, 32f / 255f, 182f / 255f, 1f))
            : Color.black;
        Color eliminatedColor = Color.gray; // 탈락 시 회색 (플레이어는 예외적으로 보라색 유지)

        // 순위 번호 표시: CharacterRank -> Text (TMP)
        GameObject rankObj = Util.FindChild(itemObj, "CharacterRank", true);
        if (rankObj != null)
        {
            TextMeshProUGUI rankText = Util.FindChild<TextMeshProUGUI>(rankObj, "Text (TMP)", true) ?? rankObj.GetComponentInChildren<TextMeshProUGUI>();
            if (rankText != null)
            {
                rankText.text = $"{entry.rank}위";
                // 순위 텍스트는 구분 없이 항상 동일한 색상 사용 (가독성 우선)
                rankText.color = Color.black;
                rankObj.SetActive(true);
            }
        }

        // 캐릭터 이름 표시: CharacterName -> Text (TMP)
        GameObject nameObj = Util.FindChild(itemObj, "CharacterName", true);
        if (nameObj != null)
        {
            nameObj.SetActive(true);
            TextMeshProUGUI nameText =
                Util.FindChild<TextMeshProUGUI>(nameObj, "Text (TMP)", true) ||
                Util.FindChild<TextMeshProUGUI>(nameObj, "Text", true) ?
                Util.FindChild<TextMeshProUGUI>(nameObj, "Text (TMP)", true) ?? Util.FindChild<TextMeshProUGUI>(nameObj, "Text", true) :
                nameObj.GetComponentInChildren<TextMeshProUGUI>(true);

                if (nameText != null)
                {
                    nameText.text = entry.characterName;
                    nameText.gameObject.SetActive(true);
                    // 플레이어는 탈락해도 보라색 유지, 그 외는 탈락 시 회색
                    nameText.color = isEliminated && !isPlayer ? eliminatedColor : nameColor;
                }

            // 이름 패널(배경) 색상: 탈락 시 살짝 회색, 생존 시 흰색
            Image nameBg = nameObj.GetComponent<Image>() ?? nameObj.GetComponentInChildren<Image>(true);
            if (nameBg != null)
            {
                // 너무 진하지 않게 약간만 어둡게
                nameBg.color = isEliminated
                    ? new Color(0.9f, 0.9f, 0.9f, 1f)
                    : Color.white;
            }
        }

        // 전체 오브젝트 투명도 설정 (현재는 모두 불투명 유지)
        CanvasGroup canvasGroup = itemObj.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = itemObj.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 1.0f; // 탈락 여부와 관계없이 항상 불투명

        // 캐릭터 아이콘 표시: CharacterIcon -> Image
        // 특정 캐릭터들만 아이콘 적용 (Choha, Jian, Yeonwoo, Seungyeon, Chahyun, Heena)
        GameObject iconObj = Util.FindChild(itemObj, "CharacterIcon", true);
        if (iconObj != null)
        {
            Image characterImage = iconObj.GetComponent<Image>();
            if (characterImage == null)
                characterImage = iconObj.GetComponentInChildren<Image>();
            
            if (characterImage != null)
            {
                // 아이콘을 적용할 캐릭터 목록
                HashSet<string> iconCharacters = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase)
                {
                    "Choha", "Jian", "Yeonwoo", "Seungyeon", "Chahyun", "Heena"
                };

                bool hasIcon = false;

                // 캐릭터 데이터가 있고 해당 캐릭터인 경우에만 아이콘 로드
                if (charData != null)
                {
                    // 캐릭터 이름 확인 (영문 이름 우선)
                    string characterName = charData.Name;
                    if (string.IsNullOrEmpty(characterName))
                        characterName = charData.NameKR;

                    // 해당 캐릭터인 경우에만 아이콘 로드
                    if (!string.IsNullOrEmpty(characterName) && iconCharacters.Contains(characterName))
                    {
                        try
                        {
                            // Rank 폴더에서 캐릭터 이름으로 아이콘 로드
                            Sprite characterIcon = Managers.Resource.LoadSprite($"Characters/Rank/{characterName}");
                            if (characterIcon != null)
                            {
                                characterImage.sprite = characterIcon;
                                hasIcon = true;
                            }
                        }
                        catch
                        {
                            // 에러 발생 시 기본 상태로
                        }
                    }
                }

                // NPC 캐릭터인 경우 NPC1~NPC6 이미지 랜덤 배정
                if (!hasIcon && !isPlayer)
                {
                    // NPC인지 확인
                    // 1. charData가 null이거나 characterID가 -1인 경우
                    // 2. charData가 있지만 특정 캐릭터 목록에 없는 경우
                    bool isNPC = false;
                    
                    if (charData == null || entry.characterID == -1)
                    {
                        isNPC = true;
                    }
                    else if (charData != null)
                    {
                        // 캐릭터 이름 확인
                        string characterName = charData.Name;
                        if (string.IsNullOrEmpty(characterName))
                            characterName = charData.NameKR;
                        
                        // 특정 캐릭터 목록에 없으면 NPC로 간주
                        if (string.IsNullOrEmpty(characterName) || !iconCharacters.Contains(characterName))
                        {
                            isNPC = true;
                        }
                    }
                    
                    if (isNPC)
                    {
                        try
                        {
                            // characterID나 characterName의 해시값을 사용해서 NPC1~6 중 하나 결정
                            // 같은 NPC는 항상 같은 이미지를 사용하도록 일관성 유지
                            int npcNumber = GetNPCIconNumber(entry);
                            Sprite npcIcon = Managers.Resource.LoadSprite($"Characters/Rank/NPC{npcNumber}");
                            if (npcIcon != null)
                            {
                                characterImage.sprite = npcIcon;
                                hasIcon = true;
                            }
                        }
                        catch
                        {
                            // 에러 발생 시 기본 상태로
                        }
                    }
                }

                // 아이콘이 없는 경우 스프라이트를 null로 설정하여 이전 아이콘이 남지 않도록 함
                if (!hasIcon)
                {
                    characterImage.sprite = null;
                }

                // 아이콘 스프라이트는 그대로 두고, 탈락 여부에 따라 색상(밝기)만 조절
                if (isEliminated)
                {
                    // 탈락자는 약간 어둡게 (회색 톤)
                    characterImage.color = new Color(0.6f, 0.6f, 0.6f, 1f);
                }
                else
                {
                    // 생존자는 원래 색상 (흰색)
                    characterImage.color = Color.white;
                }
                
                // 아이콘 오브젝트는 항상 활성화 상태 유지
                iconObj.SetActive(true);
            }
        }
    }

    /// <summary>
    /// 임시 순위 표시 (데이터가 없을 때 사용)
    /// </summary>
    void DisplayTempRanking()
    {
        if (rankingObjects.Count > 0)
        {
            RankingEntry playerEntry = Managers.Rank.CreatePlayerOnlyRankingEntry();
            if (playerEntry != null)
            {
                UpdateRankingItem(rankingObjects[0], playerEntry);
                for (int i = 1; i < rankingObjects.Count; i++)
                    rankingObjects[i].SetActive(false);
            }
        }
    }

    // 스킵 버튼용: 다음 루틴 강제 진행
    public void OnClickSkip(PointerEventData e)
    {
        CheckPlayerEliminationAndProceed();
    }

    // 아무데나 클릭 시 다음 페이지
    private void OnClickNextPage(PointerEventData e)
    {
        ShowNextPage();
    }

    /// <summary>
    /// 플레이어 탈락 확인 후 다음 진행 (탈락했으면 스토리씬, 아니면 루틴 진행)
    /// </summary>
    private void CheckPlayerEliminationAndProceed()
    {
        // 현재 스테이지 확인
        int currentStage = Managers.Game != null ? Managers.Game.Stage : 0;
        bool isFinalStage = currentStage >= 5; // 마지막 스테이지(데뷔) 확인

        // 최종 스테이지(데뷔)는 GameManagerEx.RoutineExcute()에서
        // 데뷔/최종탈락 스토리 분기를 모두 처리하므로 여기서는 그냥 루틴만 진행한다.
        if (isFinalStage)
        {
            Debug.Log("[UI_Ranking] 최종 스테이지 - 데뷔/탈락 분기는 GameManagerEx에서 처리");
            Managers.Game.RoutineExcute();
            return;
        }

        // 중간 스테이지인 경우: 기존 로직 유지
        bool isPlayerEliminated = Managers.Rank.IsPlayerEliminated();
        if (isPlayerEliminated)
        {
            Debug.Log("[UI_Ranking] 플레이어가 탈락했습니다. 탈락 스토리를 표시합니다.");
            // 탈락 스토리 시작 (스토리 ID 1부터)
            Managers.Story.StartEliminationStory();
            // 스토리씬 표시
            Managers.UI.CloseSceneUI();
            Managers.UI.ShowSceneUI<UI_StoryScene>();
        }
        else
        {
            // 탈락하지 않았으면 정상적으로 루틴 진행
            Managers.Game.RoutineExcute();
        }
    }

    // 페이지 전환 로직: 끝 순위부터 15명씩 OtherTransform에, 마지막 6명 DebutTransform에
    private void ShowNextPage()
    {
        if (_allEntries == null || _allEntries.Count == 0)
            return;

        // 최종 스테이지(데뷔)인 경우: 7~21위 → 1~6위 → 루틴 진행
        if (_isFinalStage)
        {
            if (_finalStagePageIndex == 0)
            {
                // 첫 페이지: 7~21위만 표시
                ShowFinalStageRanking();
                _finalStagePageIndex = 1;
                return;
            }
            else if (_finalStagePageIndex == 1)
            {
                // 두 번째 페이지: 1~6위(데뷔)만 표시
                ShowDebutTop6();
                _finalStagePageIndex = 2;
                _showingDebut = true;
                return;
            }
            else
            {
                // 그 이후 클릭: 루틴 진행
                CheckPlayerEliminationAndProceed();
                return;
            }
        }

        // 이미 데뷔 페이지를 보여줬으면 다음 루틴으로 (중간 스테이지용)
        if (_showingDebut)
        {
            CheckPlayerEliminationAndProceed();
            return;
        }

        // 남은 인원이 6 이하이면 데뷔 페이지로 전환
        if (_nextExclusiveIndex <= FINAL_DEBUT_COUNT)
        {
            ShowDebutTop6();
            _showingDebut = true;
            return;
        }

        // 이번 페이지에 표시할 인원 수 (OtherTransform)
        int take = Mathf.Min(PAGE_OTHER_COUNT, _nextExclusiveIndex);
        int start = _nextExclusiveIndex - take;           // 포함
        int endExclusive = _nextExclusiveIndex;           // 미포함

        // 페이지 내에서 rank 오름차순으로 배치 (탈락된 캐릭터도 포함, 회색으로 표시됨)
        List<RankingEntry> page = new List<RankingEntry>();
        for (int i = start; i < endExclusive; i++)
        {
            if (i < _allEntries.Count)
            {
                page.Add(_allEntries[i]);
            }
        }
        page.Sort((a, b) => a.rank.CompareTo(b.rank));

        // 컨테이너 활성/비활성 상태 (바인딩 우선 사용)
        var otherTransform = Get<Transform>((int)Trans.OtherTransform) ?? FindTransformByNames("OtherTransform", "Other");
        var debutTransform = Get<Transform>((int)Trans.DebutTransform) ?? FindTransformByNames("DebutTransform", "Debut");
        if (otherTransform != null) otherTransform.gameObject.SetActive(true);
        if (debutTransform != null) debutTransform.gameObject.SetActive(false);

        // OtherTransform에 표시
        for (int i = 0; i < rankingObjects.Count; i++)
        {
            if (i < page.Count)
            {
                UpdateRankingItem(rankingObjects[i], page[i]);
                rankingObjects[i].SetActive(true);
            }
            else
                rankingObjects[i].SetActive(false);
        }

        // Debut 오브젝트는 숨김
        foreach (var go in debutObjects)
            go.SetActive(false);

        // 다음 페이지를 위해 인덱스 갱신
        _nextExclusiveIndex = start;
    }

    private void ShowDebutTop6()
    {
        // OtherTransform 오브젝트 숨김
        foreach (var go in rankingObjects)
            go.SetActive(false);

        var otherTransform2 = Get<Transform>((int)Trans.OtherTransform) ?? FindTransformByNames("OtherTransform", "Other");
        var debutTransform2 = Get<Transform>((int)Trans.DebutTransform) ?? FindTransformByNames("DebutTransform", "Debut");
        if (otherTransform2 != null) otherTransform2.gameObject.SetActive(false);
        if (debutTransform2 != null)
            debutTransform2.gameObject.SetActive(true);
        else
        {
            Debug.LogError("[UI_Ranking] DebutTransform 을 찾지 못해 데뷔 페이지 활성화에 실패했습니다. 이름을 확인하세요.");
            return;
        }

        // 상위 6명 (rank 1~6)을 rank 오름차순으로 DebutTransform에 표시 (탈락자도 포함)
        List<RankingEntry> top6 = new List<RankingEntry>();
        for (int i = 0; i < _allEntries.Count && top6.Count < FINAL_DEBUT_COUNT; i++)
        {
            top6.Add(_allEntries[i]);
        }
        top6.Sort((a, b) => a.rank.CompareTo(b.rank));

        for (int i = 0; i < debutObjects.Count; i++)
        {
            if (i < top6.Count)
            {
                UpdateRankingItem(debutObjects[i], top6[i]);
            }
            debutObjects[i].SetActive(i < top6.Count);
        }
    }

    private void ShowFinalStageRanking()
    {
        if (_allEntries == null || _allEntries.Count == 0)
            return;

        // 7~21위 (최대 15명)
        List<RankingEntry> next15 = new List<RankingEntry>();

        foreach (var entry in _allEntries)
        {
            if (entry.rank >= 7 && entry.rank <= 21)
                next15.Add(entry);
        }

        next15.Sort((a, b) => a.rank.CompareTo(b.rank));

        var otherTransform = Get<Transform>((int)Trans.OtherTransform) ?? FindTransformByNames("OtherTransform", "Other");
        var debutTransform = Get<Transform>((int)Trans.DebutTransform) ?? FindTransformByNames("DebutTransform", "Debut");

        if (otherTransform != null) otherTransform.gameObject.SetActive(true);
        if (debutTransform != null) debutTransform.gameObject.SetActive(false);

        // OtherTransform: 7~21위 표시
        for (int i = 0; i < rankingObjects.Count; i++)
        {
            if (i < next15.Count)
            {
                UpdateRankingItem(rankingObjects[i], next15[i]);
                rankingObjects[i].SetActive(true);
            }
            else
            {
                rankingObjects[i].SetActive(false);
            }
        }

        // DebutTransform은 이 단계에서는 숨김 (다음 페이지에서 ShowDebutTop6()로 표시)
        foreach (var go in debutObjects)
            go.SetActive(false);
    }
}