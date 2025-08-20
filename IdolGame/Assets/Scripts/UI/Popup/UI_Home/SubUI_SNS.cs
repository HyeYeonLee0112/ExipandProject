using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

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

public class SubUI_SNS : UI_Base
{
    #region 하이어라키 바인딩
    // 프리팹 내 이름과 일치해야 함
    private enum Objs
    {
        Content,
    }
    private enum Btns
    {
        ExitButton,
    }
    #endregion

    [Header("Hierarchy")]
    [SerializeField] private RectTransform contentParent; // ScrollView/Viewport/Content

    [Header("UI Options")]
    [SerializeField] private TMP_FontAsset uiKoreanFont;  // 한글 지원 TMP 폰트 에셋
    [SerializeField] private Sprite defaultAvatar;
    [SerializeField] private float avatarSize = 96f;
    [SerializeField] private float itemPadding = 12f;
    [SerializeField] private float hSpacing = 8f;
    [SerializeField] private float vSpacing = 6f;
    [SerializeField] private float scrollSensitivity = 2f; // 스크롤 속도(기본 1 → 빠르게)

    private const string JsonPath = "2Data/Json/SNSData"; // Resources 상대 경로(확장자 제외)

    public override bool Init()
    {
        if (!base.Init())
            return false;

        // 프리팹 이름 기반 바인딩
        Bind<RectTransform>(typeof(Objs), true);
        contentParent = contentParent != null ? contentParent : Get<RectTransform>((int)Objs.Content);
        Bind<Button>(typeof(Btns), true);

        // 나가기 버튼 → 홈으로
        var exitBtn = GetButton((int)Btns.ExitButton);
        if (exitBtn != null)
        {
            AddUIEvent(exitBtn.gameObject, e =>
                GetComponentInParent<UI_Home>()?.togglePanel((int)UI_Home.Panels.BasicPanel));
        }

        // 스크롤 속도 조정
        var scrollRect = contentParent != null ? contentParent.GetComponentInParent<ScrollRect>() : null;
        if (scrollRect != null)
        {
            scrollRect.scrollSensitivity = scrollSensitivity;
        }

        BuildFeedFromJson();
        return true;
    }

    private void BuildFeedFromJson()
    {
        // 기존 항목 정리
        if (contentParent != null)
        {
            for (int i = contentParent.childCount - 1; i >= 0; i--)
                GameObject.Destroy(contentParent.GetChild(i).gameObject);
        }

        // JSON 로드 및 파싱
        var asset = Managers.Resource.Load<TextAsset>(JsonPath);
        if (asset == null)
        {
            Debug.LogError($"[SubUI_SNS] JSON 파일을 찾을 수 없습니다: {JsonPath}");
            return;
        }

        SNSDataRoot root = null;
        try
        {
            root = JsonUtility.FromJson<SNSDataRoot>(asset.text);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SubUI_SNS] JSON 파싱 실패: {e.Message}");
            return;
        }

        if (root?.data == null || root.data.Length == 0)
        {
            Debug.LogWarning("[SubUI_SNS] 데이터가 비어 있습니다.");
            return;
        }

        foreach (var item in root.data)
            CreateFeedItem(item);
    }

    private void CreateFeedItem(SNSDataItem data)
    {
        // ---------- 0) 루트(아이템) ----------
        RectTransform rootRect = CreateUIObject("FeedItem", contentParent).GetComponent<RectTransform>();
        // 부모 가로 전체를 먹도록 스트레치
        rootRect.anchorMin = new Vector2(0, 1);
        rootRect.anchorMax = new Vector2(1, 1);
        rootRect.pivot = new Vector2(0.5f, 1f);
        rootRect.sizeDelta = new Vector2(0, 0);

        // 가로 레이아웃: 왼쪽(아바타) / 오른쪽(텍스트 묶음)
        var h = rootRect.gameObject.AddComponent<HorizontalLayoutGroup>();
        h.childControlWidth = true;
        h.childControlHeight = true;
        h.childForceExpandWidth = false; // 아이콘 패널이 가로로 퍼지지 않게
        h.childForceExpandHeight = false;
        h.spacing = 30f; // 기존: h.spacing = hSpacing;
        h.padding = new RectOffset((int)itemPadding, (int)itemPadding, (int)itemPadding, (int)itemPadding);

        // ---------- 1) 왼쪽 패널(아바타) ----------
        RectTransform leftRect = CreateUIObject("LeftPanel", rootRect).GetComponent<RectTransform>();
        var leftLE = leftRect.gameObject.AddComponent<LayoutElement>();
        // 높이만 고정하고, 너비는 비율로 결정되게 둔다
        leftLE.minHeight = avatarSize;
        leftLE.preferredHeight = avatarSize;
        leftLE.flexibleHeight = 0;
        leftLE.minWidth = avatarSize;   // 아이콘 폭 고정
        leftLE.preferredWidth = avatarSize;
        leftLE.flexibleWidth = 0;

        var aspect = leftRect.gameObject.AddComponent<AspectRatioFitter>();
        aspect.aspectMode = AspectRatioFitter.AspectMode.HeightControlsWidth; // 그룹이 정한 높이에 맞춰 너비를 동일하게
        aspect.aspectRatio = 1f; // 정사각형
        leftLE.flexibleWidth = 0;   // 추가: 크기 늘어남 방지
        leftLE.flexibleHeight = 0;  // 추가: 크기 늘어남 방지

        leftRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, avatarSize); // 선택
        leftRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, avatarSize);   // 선택

        var avatar = leftRect.gameObject.AddComponent<Image>();
        avatar.sprite = defaultAvatar;
        avatar.type = Image.Type.Sliced;

        // ---------- 2) 오른쪽 패널(닉/아이디/본문/좋아요) ----------
        RectTransform rightRect = CreateUIObject("RightPanel", rootRect).GetComponent<RectTransform>();
        var rightLE = rightRect.gameObject.AddComponent<LayoutElement>();
        rightLE.flexibleWidth = 1;  // 남은 가로 100%
        rightLE.minWidth = 0; rightLE.preferredWidth = 0;

        var v = rightRect.gameObject.AddComponent<VerticalLayoutGroup>();
        v.childControlWidth = true;
        v.childControlHeight = true;
        v.childForceExpandWidth = true;
        v.childForceExpandHeight = false;
        v.spacing = vSpacing;
        v.padding = new RectOffset(0, 0, 0, 0);

        // ---------- 2-1) 닉/아이디 가로 배치 ----------
        RectTransform topRow = CreateUIObject("TopRow", rightRect).GetComponent<RectTransform>();
        var topH = topRow.gameObject.AddComponent<HorizontalLayoutGroup>();
        topH.childControlWidth = true; topH.childControlHeight = true;
        topH.childForceExpandWidth = false; topH.childForceExpandHeight = false;
        topH.spacing = 10f;

        TMP_Text nicknameText = CreateTMPText("Nickname", topRow, data.nickname, 34, FontStyles.Bold);
        nicknameText.alignment = TextAlignmentOptions.Left;
        var nameLE = nicknameText.GetComponent<LayoutElement>() ?? nicknameText.gameObject.AddComponent<LayoutElement>();
        nameLE.minWidth = 0; nameLE.preferredWidth = -1; nameLE.flexibleWidth = 0;

        TMP_Text idText = CreateTMPText("Id", topRow, data.userId, 28, FontStyles.Italic);
        idText.alignment = TextAlignmentOptions.Left;
        var idLE = idText.GetComponent<LayoutElement>() ?? idText.gameObject.AddComponent<LayoutElement>();
        idLE.minWidth = 0; idLE.preferredWidth = -1; idLE.flexibleWidth = 0;

        // ---------- 2-2) 본문(자동 줄바꿈) ----------
        TMP_Text contentText = CreateTMPText("Content", rightRect, data.content, 32, FontStyles.Normal);
        contentText.alignment = TextAlignmentOptions.TopLeft;
        contentText.enableWordWrapping = true;
        contentText.overflowMode = TextOverflowModes.Truncate;

        var cRect = contentText.rectTransform; // 가로 스트레치 → 부모폭 인지
        cRect.anchorMin = new Vector2(0, 1);
        cRect.anchorMax = new Vector2(1, 1);
        cRect.pivot = new Vector2(0.5f, 1f);
        cRect.sizeDelta = new Vector2(0, 0);

        // ---------- 2-3) 좋아요 ----------
        TMP_Text likesText = CreateTMPText("LikesText", rightRect, $"♥ {data.likes}", 30, FontStyles.Normal);
        likesText.alignment = TextAlignmentOptions.MidlineLeft;

        // 하단 여백
        var spacer = CreateUIObject("Spacer", rightRect).AddComponent<LayoutElement>();
        spacer.minHeight = 4f;
    }

    // ===== 유틸 =====
    private GameObject CreateUIObject(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.localScale = Vector3.one;
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(0, 1);
        rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = Vector2.zero;
        return go;
    }

    private TMP_Text CreateTMPText(string name, Transform parent, string text, float fontSize, FontStyles style)
    {
        var go = CreateUIObject(name, parent);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text ?? string.Empty;
        tmp.fontSize = fontSize;
        tmp.fontStyle = style;
        tmp.color = Color.white;
        tmp.raycastTarget = false;
        tmp.enableWordWrapping = false; // 기본은 꺼두고 본문에서만 켠다
        tmp.overflowMode = TextOverflowModes.Overflow;
        tmp.alignment = TextAlignmentOptions.TopLeft;

        if (uiKoreanFont != null) tmp.font = uiKoreanFont; // 한글 폰트 적용(네모방지)

        go.AddComponent<LayoutElement>();
        return tmp;
    }
}
