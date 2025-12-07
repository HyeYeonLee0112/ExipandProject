using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

public class SubUI_Log : UI_Base
{
    #region Enum
    enum GameObjects
    {
        Content,
    }

    enum Btns
    {
        ExitButton,
    }
    #endregion

    [Header("UI Options")]
    [SerializeField] private float itemSpacing = 100f; // 로그 아이템 간 간격
    [SerializeField] private float fixedItemHeight = 150f; // 아이템의 고정 높이 (아이콘 기준)

    private RectTransform contentParent; // 스크롤뷰의 Content 영역
    private List<GameObject> logItems = new List<GameObject>(); // 생성된 로그 아이템들
    private ScrollRect scrollRect; // 스크롤뷰 컴포넌트
    private GameObject originalDialogTemplate; // 원본 다이얼로그 템플릿 (비활성화됨)
    private VerticalLayoutGroup verticalLayoutGroup; // 세로 레이아웃 그룹
    private static bool isLogOpen = false; // 로그창이 열려있는지 확인 (스토리 진행 방지용)
    private static bool ignoreNextMouseUp = false; // 다음 마우스업 이벤트 무시 (클릭 전파 방지)
    private bool isMouseDownOnScrollbar = false; // 마우스 다운 시 스크롤바 위에 있었는지 확인

    public static bool IsLogOpen => isLogOpen; // 로그창 열림 상태
    public static bool ShouldIgnoreMouseUp => ignoreNextMouseUp; // 마우스업 이벤트 무시 여부

    public override bool Init()
    {
        if (!base.Init())
            return false;

        Bind<GameObject>(typeof(GameObjects), true);
        Bind<Button>(typeof(Btns), true);

        // Content 찾기 (여러 경로 시도)
        contentParent = GetObject((int)GameObjects.Content)?.GetComponent<RectTransform>() 
            ?? Util.FindChild<RectTransform>(gameObject, "Content", true, true)
            ?? transform.Find("ScrollView/Viewport/Content")?.GetComponent<RectTransform>();

        if (contentParent == null)
        {
            Debug.LogWarning("[SubUI_Log] Content를 찾을 수 없습니다.");
            return false;
        }

        // 레이아웃 설정 (VerticalLayoutGroup, ContentSizeFitter)
        SetupLayout();

        // ScrollRect 찾기
        scrollRect = GetComponentInChildren<ScrollRect>() ?? Util.FindChild<ScrollRect>(gameObject, "ScrollView", true, true);
        if (scrollRect != null)
        {
            scrollRect.vertical = true;
            scrollRect.horizontal = false;
            scrollRect.scrollSensitivity = 50f; // 스크롤 속도 증가 (기본값은 1)
        }

        // 원본 템플릿 찾기 및 비활성화 (복사용으로만 사용)
        originalDialogTemplate = Util.FindChild(gameObject, "Dialog", true, true);
        if (originalDialogTemplate != null)
            originalDialogTemplate.SetActive(false);

        // 나가기 버튼 이벤트 설정
        var exitBtn = GetButton((int)Btns.ExitButton);
        if (exitBtn != null)
            AddUIEvent(exitBtn.gameObject, OnClickExit);

        gameObject.SetActive(false);
        return true;
    }
    
    void SetupLayout()
    {
        if (contentParent == null) return;

        // VerticalLayoutGroup 설정 (세로 정렬)
        verticalLayoutGroup = contentParent.GetComponent<VerticalLayoutGroup>() ?? contentParent.gameObject.AddComponent<VerticalLayoutGroup>();
        verticalLayoutGroup.spacing = itemSpacing;
        verticalLayoutGroup.childControlWidth = true;
        verticalLayoutGroup.childForceExpandWidth = true;

        // ContentSizeFitter 설정 (Content 크기 자동 조정)
        var sizeFitter = contentParent.GetComponent<ContentSizeFitter>() ?? contentParent.gameObject.AddComponent<ContentSizeFitter>();
        sizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
    }

    void BuildLogItems()
    {
        // 기존 항목 제거
        foreach (var item in logItems)
            if (item != null) Destroy(item);
        logItems.Clear();

        if (Managers.Story?.DialogueHistory == null || Managers.Story.DialogueHistory.Count == 0)
        {
            CreateEmptyMessage();
            return;
        }

        // 간격 업데이트
        if (verticalLayoutGroup != null)
            verticalLayoutGroup.spacing = itemSpacing;

        // 히스토리에서 각 대사를 로그 아이템으로 생성
        foreach (var dialogue in Managers.Story.DialogueHistory)
        {
            var item = CreateLogItem(dialogue);
            if (item != null)
            {
                logItems.Add(item);
                SetupItemLayout(item);
            }
        }

        // 스크롤을 맨 아래로 이동 (최신 대사 표시)
        if (gameObject.activeSelf)
            StartCoroutine(ScrollToBottom());
    }

    IEnumerator ScrollToBottom()
    {
        // 레이아웃 계산 완료 대기
        yield return null;
        yield return null;

        if (scrollRect != null && contentParent != null)
        {
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(contentParent);
            // 스크롤을 맨 아래로 (0 = 아래, 1 = 위)
            scrollRect.verticalNormalizedPosition = 0f;
        }
    }

    void SetupItemLayout(GameObject item)
    {
        if (item == null) return;

        // LayoutElement로 일정한 높이 설정
        var layout = item.GetComponent<LayoutElement>() ?? item.AddComponent<LayoutElement>();
        layout.minHeight = fixedItemHeight;
        layout.preferredHeight = fixedItemHeight;
        layout.flexibleHeight = 0;

        // VerticalLayoutGroup과 충돌 방지를 위해 주석처리
        // RectTransform 높이도 설정
        // var rect = item.GetComponent<RectTransform>();
        // rect.sizeDelta = new Vector2(rect.sizeDelta.x, fixedItemHeight);
    }
    
    GameObject CreateLogItem(DialogueData dialogue)
    {
        if (contentParent == null || dialogue == null || originalDialogTemplate == null)
            return null;

        // 원본 템플릿 복사
        var item = Instantiate(originalDialogTemplate, contentParent);
        item.SetActive(true);
        
        // 모든 자식도 활성화
        foreach (Transform child in item.transform)
            child.gameObject.SetActive(true);

        // 대사 데이터 적용
        ApplyData(item, dialogue);
        return item;
    }
    
    void ApplyData(GameObject item, DialogueData dialogue)
    {
        if (item == null || dialogue == null) return;

        var allTexts = item.GetComponentsInChildren<TextMeshProUGUI>();
        TextMeshProUGUI nameText = null;
        TextMeshProUGUI dialogueText = null;

        // 텍스트 컴포넌트 찾기 (이름, 대사)
        foreach (var text in allTexts)
        {
            if (text == null) continue;
            string name = text.gameObject.name;

            if (name.Contains("CharacterText"))
                dialogueText = text; // CharacterText는 대사로 사용
            else if (name.Contains("Name") && nameText == null)
                nameText = text;
        }

        // CharacterText 직접 찾기
        if (dialogueText == null)
            dialogueText = item.transform.Find("CharacterText")?.GetComponent<TextMeshProUGUI>();

        // 이름 텍스트 찾기
        if (nameText == null)
        {
            var paths = new[] { "NameText", "Name", "CharText" };
            foreach (var path in paths)
            {
                nameText = item.transform.Find(path)?.GetComponent<TextMeshProUGUI>();
                if (nameText != null && nameText != dialogueText) break;
            }
        }

        // 대사 텍스트 (CharacterText가 아니면 첫 번째 텍스트 사용)
        if (dialogueText == null)
            foreach (var text in allTexts)
                if (text != nameText) { dialogueText = text; break; }

        // 아이콘 이미지 찾기
        Image iconImage = null;
        var allImages = item.GetComponentsInChildren<Image>();
        foreach (var img in allImages)
        {
            if (img == null) continue;
            string name = img.gameObject.name;
            // Icon, Profile, CharacterIcon 등의 이름을 가진 Image 찾기
            if (name.Contains("Icon") || name.Contains("Profile") || name.Contains("Character"))
            {
                iconImage = img;
                break;
            }
        }
        
        // 직접 찾기 시도
        if (iconImage == null)
        {
            var paths = new[] { "Icon", "Profile", "CharacterIcon", "Image" };
            foreach (var path in paths)
            {
                var found = item.transform.Find(path)?.GetComponent<Image>();
                if (found != null) { iconImage = found; break; }
            }
        }

        // 데이터 적용
        if (nameText != null)
        {
            // 캐릭터 이름 한글 변환
            string displayName = GetCharacterDisplayName(dialogue.Char);
            nameText.text = displayName ?? "";
        }

        if (dialogueText != null)
        {
            dialogueText.text = dialogue.Dialogue ?? "";
            dialogueText.ForceMeshUpdate();
        }

        // 프로필 아이콘 적용
        if (iconImage != null)
        {
            // 나레이션이거나 캐릭터 이름이 없으면 아이콘 숨김
            if (string.IsNullOrEmpty(dialogue.Char))
            {
                iconImage.enabled = false;
            }
            else
            {
                Sprite profileSprite = GetCharacterProfileIcon(dialogue.Char);
                if (profileSprite != null)
                {
                    iconImage.sprite = profileSprite;
                    iconImage.color = Color.white;
                    iconImage.enabled = true;
                }
                else
                {
                    // 아이콘이 없으면 숨김
                    iconImage.enabled = false;
                }
            }
        }
    }

    // 캐릭터 프로필 아이콘 로드
    Sprite GetCharacterProfileIcon(string characterName)
    {
        if (string.IsNullOrEmpty(characterName))
            return null;

        // T나 S 제거 (의상 타입 정보 제거)
        string cleanName = characterName;
        if (characterName.Length > 0)
        {
            char lastChar = characterName[characterName.Length - 1];
            if (lastChar == 'S' || lastChar == 's' || lastChar == 'T' || lastChar == 't')
            {
                cleanName = characterName.Substring(0, characterName.Length - 1);
            }
        }

        // MC, RapM, VocalM, DanceM은 프로필 아이콘 없음 (또는 별도 처리)
        if (cleanName == "MC" || cleanName == "RapM" || cleanName == "VocalM" || cleanName == "DanceM")
        {
            // 마스터들은 프로필 아이콘 없음
            return null;
        }

        // Define.Characters enum으로 파싱 시도
        if (System.Enum.TryParse(cleanName, true, out Define.Characters character))
        {
            // 프로필 아이콘 로드
            Sprite profileIcon = Managers.Resource.LoadSprite($"Characters/Profiles/{cleanName}");
            return profileIcon;
        }

        return null;
    }

    void CreateEmptyMessage()
    {
        // 히스토리가 없을 때 표시할 빈 메시지
        if (contentParent == null) return;

        var empty = new GameObject("EmptyMessage");
        empty.transform.SetParent(contentParent, false);

        var rect = empty.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(400, 100);
        // VerticalLayoutGroup과 충돌 방지를 위해 주석처리
        // rect.anchoredPosition = Vector2.zero;

        var text = empty.AddComponent<TextMeshProUGUI>();
        text.text = "아직 대사가 없습니다.";
        text.fontSize = 24;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.gray;

        logItems.Add(empty);
    }

    void OnEnable()
    {
        // 로그창 열림 상태 설정
        isLogOpen = true;
        RefreshLog(); // 히스토리 갱신
    }

    void OnDisable()
    {
        // 로그창 닫힘 상태 설정
        isLogOpen = false;
        ignoreNextMouseUp = false; // 플래그 해제 (게임오브젝트 비활성화 시 코루틴 중단됨)
    }

    void Update()
    {
        if (!gameObject.activeSelf) return;

        // 마우스 다운 시 스크롤바 위에 있는지 확인
        if (Input.GetMouseButtonDown(0))
        {
            isMouseDownOnScrollbar = IsMouseOverScrollbar();
        }

        // 마우스업 시 로그창 닫기 (스크롤바 제외)
        if (Input.GetMouseButtonUp(0))
        {
            // 스크롤바를 클릭했거나 드래그했으면 창 닫지 않음
            if (IsMouseOverScrollbar() || isMouseDownOnScrollbar)
            {
                isMouseDownOnScrollbar = false; // 플래그 리셋
                return;
            }

            ignoreNextMouseUp = true; // 마우스업 이벤트 무시 플래그 설정 (스토리 진행 방지)
            gameObject.SetActive(false);
        }
    }

    bool IsMouseOverScrollbar()
    {
        // EventSystem이 없으면 확인 불가
        if (EventSystem.current == null || scrollRect == null)
            return false;

        // ScrollRect의 verticalScrollbar 직접 확인
        if (scrollRect.verticalScrollbar == null)
            return false;

        var scrollbar = scrollRect.verticalScrollbar;
        if (!scrollbar.gameObject.activeInHierarchy)
            return false;

        // 마우스 위치에서 UI Raycast 수행
        PointerEventData pointerData = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };

        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);

        // 마우스 위치의 UI 요소가 스크롤바나 그 자식인지 확인
        foreach (var result in results)
        {
            if (result.gameObject == null) continue;

            var clickedTransform = result.gameObject.transform;
            var scrollbarTransform = scrollbar.transform;

            // 클릭된 오브젝트가 스크롤바 자체이거나 스크롤바의 자식인지 확인
            // 부모를 따라 올라가면서 스크롤바를 만나는지 확인
            var current = clickedTransform;
            while (current != null)
            {
                // 스크롤바 자체를 만나면 true
                if (current == scrollbarTransform)
                    return true;
                
                current = current.parent;
            }

            // Scrollbar 컴포넌트가 있는지 확인
            if (clickedTransform.GetComponent<Scrollbar>() != null)
            {
                // 같은 스크롤바인지 확인
                current = clickedTransform;
                while (current != null)
                {
                    if (current == scrollbarTransform)
                        return true;
                    current = current.parent;
                }
            }

            // ScrollRect나 Viewport도 스크롤 관련이므로 제외할 수 있지만
            // 여기서는 Scrollbar만 확인
        }

        return false;
    }

    void OnClickExit(PointerEventData e)
    {
        // 나가기 버튼 클릭
        ignoreNextMouseUp = true;
        gameObject.SetActive(false);
    }

    public void RefreshLog()
    {
        // Content 다시 찾기 (필요시)
        if (contentParent == null)
            contentParent = GetObject((int)GameObjects.Content)?.GetComponent<RectTransform>() 
                ?? Util.FindChild<RectTransform>(gameObject, "Content", true, true);

        // 레이아웃 설정 (필요시)
        if (verticalLayoutGroup == null)
            SetupLayout();
        else
            verticalLayoutGroup.spacing = itemSpacing; // 간격 업데이트

        // ScrollRect 설정 (필요시)
        if (scrollRect == null)
        {
            scrollRect = GetComponentInChildren<ScrollRect>();
            if (scrollRect != null)
            {
                scrollRect.vertical = true;
                scrollRect.horizontal = false;
                scrollRect.scrollSensitivity = 50f; // 스크롤 속도 증가 (기본값은 1)
            }
        }
        else
        {
            // ScrollRect가 이미 있으면 스크롤 속도만 업데이트
            scrollRect.scrollSensitivity = 50f;
        }

        // 로그 아이템 재생성
        BuildLogItems();
    }

    // 캐릭터 이름을 한글로 변환
    string GetCharacterDisplayName(string characterName)
    {
        if (string.IsNullOrEmpty(characterName))
            return characterName;

        // MC는 영어로 그대로 표시
        if (characterName == "MC")
            return characterName;

        // RapM, VocalM, DanceM은 한글로 변환
        if (characterName == "RapM")
            return "랩 마스터";
        if (characterName == "VocalM")
            return "보컬 마스터";
        if (characterName == "DanceM")
            return "댄스 마스터";

        // Define.Characters enum으로 파싱 시도
        if (System.Enum.TryParse(characterName, true, out Define.Characters character))
        {
            // CharacterData에서 한글 이름 찾기
            if (Managers.Data?.Characters != null)
            {
                foreach (var charData in Managers.Data.Characters.Values)
                {
                    if (charData.NameEnum == character && !string.IsNullOrEmpty(charData.NameKR))
                        return charData.NameKR;
                }
            }
        }

        // 변환 실패하면 원본 반환
        return characterName;
    }
}
