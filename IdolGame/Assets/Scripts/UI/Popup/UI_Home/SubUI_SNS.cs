using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System.Collections;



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
    [SerializeField] private float scrollSensitivity = 200f; // 스크롤 속도(기본 1 → 빠르게)

    private const string JsonPath = "2Data/Json/SNSData"; // Resources 상대 경로(확장자 제외)

    public override bool Init()
    {
        Debug.Log("[SubUI_SNS] Init 시작");
        
        if (!base.Init())
        {
            Debug.LogError("[SubUI_SNS] base.Init() 실패");
            return false;
        }

        // 프리팹 이름 기반 바인딩
        Bind<RectTransform>(typeof(Objs), true);
        contentParent = contentParent != null ? contentParent : Get<RectTransform>((int)Objs.Content);
        
        Debug.Log($"[SubUI_SNS] contentParent 설정: {(contentParent != null ? "성공" : "실패")}");
        
        Bind<Button>(typeof(Btns), true);

        // 나가기 버튼 → 홈으로
        var exitBtn = GetButton((int)Btns.ExitButton);
        if (exitBtn != null)
        {
            AddUIEvent(exitBtn.gameObject, e =>
                GetComponentInParent<UI_Home>()?.togglePanel((int)UI_Home.Objects.BasicPanel));
        }
        else
        {
            Debug.LogWarning("[SubUI_SNS] 나가기 버튼을 찾을 수 없습니다!");
        }

        // 스크롤 속도 조정
        var scrollRect = contentParent != null ? contentParent.GetComponentInParent<ScrollRect>() : null;
        if (scrollRect != null)
        {
            scrollRect.scrollSensitivity = scrollSensitivity;
        }
        else
        {
            Debug.LogWarning("[SubUI_SNS] ScrollRect를 찾을 수 없습니다!");
        }
        
        BuildFeedFromJson();
        return true;
    }

    private void BuildFeedFromJson()
    {
        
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
        
        Debug.Log($"[SubUI_SNS] 데이터 로드 성공: {root.data.Length}개 항목");

        // Content 오브젝트 찾기 (Panel → Scroll View → Viewport → Content 구조)
        var panel = transform.Find("Panel");
        if (panel == null)
        {
            Debug.LogError("[SubUI_SNS] Panel을 찾을 수 없습니다!");
            return;
        }
        
        var scrollView = panel.Find("Scroll View");
        if (scrollView == null)
        {
            Debug.LogError("[SubUI_SNS] Scroll View를 찾을 수 없습니다!");
            return;
        }
        
        var viewport = scrollView.Find("Viewport");
        if (viewport == null)
        {
            Debug.LogError("[SubUI_SNS] Viewport를 찾을 수 없습니다!");
            return;
        }
        
        var content = viewport.Find("Content");
        if (content == null)
        {
            Debug.LogError("[SubUI_SNS] Content를 찾을 수 없습니다!");
            return;
        }

        Debug.Log($"[SubUI_SNS] Content 찾음: {content.name}");

        // 기존 feedItem들 정리 (Content 안의 모든 자식 제거)
        Debug.Log($"[SubUI_SNS] 기존 feedItem 정리 중... (개수: {content.childCount})");
        for (int i = content.childCount - 1; i >= 0; i--)
        {
            var child = content.GetChild(i);
            if (child.name.StartsWith("feedItem_"))
            {
                GameObject.Destroy(child.gameObject);
            }
        }

        // 원본 요소들 미리 찾기 (복제 전에)
        var originalSNSIcon = content.Find("SNSIcon");
        var originalWidthGroup = content.Find("WidthGroup");
        var originalHeightGroup = content.Find("HeightGroup");
        
        if (originalWidthGroup == null || originalHeightGroup == null)
        {
            Debug.LogError("[SubUI_SNS] 원본 WidthGroup 또는 HeightGroup을 찾을 수 없습니다!");
            return;
        }
        
        if (originalSNSIcon == null)
        {
            Debug.LogWarning("[SubUI_SNS] 원본 SNSIcon을 찾을 수 없습니다!");
        }
        
        Debug.Log("[SubUI_SNS] 원본 WidthGroup, HeightGroup, SNSIcon 찾음");

        // 스크롤바 활성화 확인
        var scrollbarVertical = scrollView.Find("Scrollbar Vertical");
        var scrollbarHorizontal = scrollView.Find("Scrollbar Horizontal");
        
        if (scrollbarVertical != null)
        {
            scrollbarVertical.gameObject.SetActive(true);
            Debug.Log("[SubUI_SNS] Scrollbar Vertical 활성화");
        }
        else
        {
            Debug.LogWarning("[SubUI_SNS] Scrollbar Vertical을 찾을 수 없습니다!");
        }
        
        if (scrollbarHorizontal != null)
        {
            scrollbarHorizontal.gameObject.SetActive(true);
            Debug.Log("[SubUI_SNS] Scrollbar Horizontal 활성화");
        }
        else
        {
            Debug.LogWarning("[SubUI_SNS] Scrollbar Horizontal을 찾을 수 없습니다!");
        }
        

        // 각 데이터 항목에 대해 feedItem 복제
        for (int i = 0; i < root.data.Length; i++)
        {
            CreateFeedItem(i, root.data[i], content, originalWidthGroup, originalHeightGroup, originalSNSIcon);
        }
        
        // 모든 복제가 완료된 후 원본만 비활성화
        originalWidthGroup.gameObject.SetActive(false);
        originalHeightGroup.gameObject.SetActive(false);
        if (originalSNSIcon != null)
        {
            originalSNSIcon.gameObject.SetActive(false);
        }
        
        // Content 크기를 피드아이템 개수에 맞게 조정 (스크롤바가 나타나도록)
        var contentRect = content.GetComponent<RectTransform>();
        if (contentRect != null)
        {
            // 각 feedItem의 실제 높이를 계산해서 총 높이 계산
            float totalHeight = 0f;
            float spacing = 100f; // 아이템 간 간격 (50에서 100으로 증가)
            
            for (int i = 0; i < root.data.Length; i++)
            {
                // 기본 feedItem 높이 (NameText, IDText, SNSIcon 등)
                float baseHeight = 100f; // 기본 높이 증가
                
                // SNSText의 실제 높이 계산 (텍스트 길이에 따라 달라짐)
                float snsTextHeight = CalculateSNSTextHeight(root.data[i].content);
                
                // LikesText 높이
                float likesTextHeight = 40f; // LikesText 높이 증가
                
                // 각 feedItem의 총 높이 = 기본 높이 + SNSText 높이 + LikesText 높이 + 여백
                float itemHeight = baseHeight + snsTextHeight + likesTextHeight + 40f; // 여백을 40f로 증가
                
                totalHeight += itemHeight + spacing;
                
            }
            
            contentRect.sizeDelta = new Vector2(contentRect.sizeDelta.x, totalHeight);
        }
        
    }

    // SNSText의 높이를 텍스트 길이 기반으로 추정하는 메서드
    private float CalculateSNSTextHeight(string content)
    {
        // SNSText 설정값들
        float fontSize = 24f; // SNSText 폰트 크기
        float textWidth = 900f; // SNSText 너비
        float lineHeight = fontSize * 1.4f; // 줄 높이 (폰트 크기의 1.4배로 증가)
        
        // 한 줄에 들어갈 수 있는 문자 수 추정 (더 보수적으로 계산)
        float charsPerLine = textWidth / (fontSize * 0.5f); // 문자 너비를 더 작게 계산
        
        // 텍스트 줄 수 계산
        float lineCount = Mathf.CeilToInt(content.Length / charsPerLine);
        
        // 최소 1줄, 최대 15줄로 제한 (더 여유있게)
        lineCount = Mathf.Clamp(lineCount, 1f, 15f);
        
        // 총 높이 계산 (여백 추가)
        float totalHeight = lineCount * lineHeight + 10f; // 10px 여백 추가
        
        
        return totalHeight;
    }

    private void CreateFeedItem(int index, SNSDataItem data, Transform content, Transform originalWidthGroup, Transform originalHeightGroup, Transform originalSNSIcon)
    {

        // 새로운 feedItem 컨테이너 생성
        var feedItem = new GameObject($"feedItem_{index}");
        feedItem.transform.SetParent(content, false);
        
        // feedItem RectTransform 설정 (SNSText 길이에 따라 동적 높이 조정)
        var feedItemRect = feedItem.AddComponent<RectTransform>();
        feedItemRect.anchorMin = new Vector2(0, 1);
        feedItemRect.anchorMax = new Vector2(1, 1);
        feedItemRect.pivot = new Vector2(0.5f, 1);
        
        // SNSText 길이에 따라 feedItem 높이 동적 조정
        float snsTextHeight = CalculateSNSTextHeight(data.content);
        float baseHeight = 200f; // 기본 높이
        float dynamicHeight = baseHeight;
        
        // SNSText가 3줄 이상이면 높이 추가
        if (snsTextHeight > 24f * 1.4f * 2) // 2줄 높이보다 크면
        {
            dynamicHeight = baseHeight + (snsTextHeight - 24f * 1.4f * 2) + 50f; // 추가 높이 + 여백
        }
        
        feedItemRect.sizeDelta = new Vector2(0, dynamicHeight);
        feedItemRect.anchoredPosition = new Vector2(0, -index * 300); // 간격을 250에서 300으로 증가
        
        // SNSIcon 복제 및 위치 조정
        if (originalSNSIcon != null)
        {
            var newSNSIcon = GameObject.Instantiate(originalSNSIcon.gameObject, feedItem.transform, false);
            newSNSIcon.name = "SNSIcon";
            
            // SNSIcon 위치 조정 (다른 텍스트들과 정렬되도록)
            var iconRect = newSNSIcon.GetComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0, 1);
            iconRect.anchorMax = new Vector2(0, 1);
            iconRect.pivot = new Vector2(0, 1);
            iconRect.anchoredPosition = new Vector2(10, -20); // 상단에서 20px 아래로
            iconRect.sizeDelta = new Vector2(200, 200);
            
            //Debug.Log($"[SubUI_SNS] feedItem_{index} SNSIcon 복제 및 위치 조정 완료");
        }
        
        // WidthGroup 복제 (프리팹 설정 그대로 사용)
        var newWidthGroup = GameObject.Instantiate(originalWidthGroup.gameObject, feedItem.transform, false);
        newWidthGroup.name = "WidthGroup";
        
        // HeightGroup 복제 (프리팹 설정 그대로 사용)
        var newHeightGroup = GameObject.Instantiate(originalHeightGroup.gameObject, feedItem.transform, false);
        newHeightGroup.name = "HeightGroup";
        
        //Debug.Log($"[SubUI_SNS] feedItem_{index} 구조 생성 완료");
        
        // JSON 데이터 설정 (프리팹에서 설정한 위치 그대로 사용)
        var nameText = newWidthGroup.transform.Find("NameText")?.GetComponent<TMP_Text>();
        var idText = newWidthGroup.transform.Find("IDText")?.GetComponent<TMP_Text>();
        var snsText = newHeightGroup.transform.Find("SNSText")?.GetComponent<TMP_Text>();
        var likesText = newHeightGroup.transform.Find("LikesText")?.GetComponent<TMP_Text>();

        // 텍스트 내용 설정 및 너비만 조절 (폰트 크기는 고정)
        
        // WidthGroup의 HorizontalLayoutGroup spacing 설정
        if (newWidthGroup != null)
        {
            var layoutGroup = newWidthGroup.GetComponent<HorizontalLayoutGroup>();
            if (layoutGroup != null)
            {
                layoutGroup.spacing = 15f; // NameText와 IDText 사이 간격
            }
        }
        
        if (nameText != null)
        {
            nameText.text = data.nickname;
            
            // 폰트 크기는 고정하고 너비만 조절
            nameText.ForceMeshUpdate();
            var nameRect = nameText.GetComponent<RectTransform>();
            float nameWidth = Mathf.Max(nameText.preferredWidth + 5f, 20f); // 최소 20px 보장
            nameRect.sizeDelta = new Vector2(nameWidth, nameRect.sizeDelta.y);
            
            // LayoutElement로 최소 너비 설정
            var nameLayoutElement = nameText.GetComponent<LayoutElement>();
            if (nameLayoutElement == null)
                nameLayoutElement = nameText.gameObject.AddComponent<LayoutElement>();
            nameLayoutElement.minWidth = nameWidth;
            nameLayoutElement.preferredWidth = nameWidth;
            nameLayoutElement.flexibleWidth = 0; // 고정 너비
            
        }
        
        if (idText != null)
        {
            idText.text = data.userId;
            
            // 폰트 크기는 고정하고 너비만 조절
            idText.ForceMeshUpdate();
            var idRect = idText.GetComponent<RectTransform>();
            float idWidth = Mathf.Max(idText.preferredWidth + 5f, 30f); // 최소 30px
            idRect.sizeDelta = new Vector2(idWidth, idRect.sizeDelta.y);
            
            // LayoutElement로 최소 너비 설정
            var idLayoutElement = idText.GetComponent<LayoutElement>();
            if (idLayoutElement == null)
                idLayoutElement = idText.gameObject.AddComponent<LayoutElement>();
            idLayoutElement.minWidth = idWidth;
            idLayoutElement.preferredWidth = idWidth;
            idLayoutElement.flexibleWidth = 0; // 고정 너비
            
        }
        
        if (snsText != null)
        {
            snsText.text = data.content;
            
            // SNSText는 고정 너비, 높이는 실제 텍스트에 맞게 동적 조정
            var snsRect = snsText.GetComponent<RectTransform>();
            snsRect.sizeDelta = new Vector2(900f, snsRect.sizeDelta.y); // 너비는 고정
            
            // 텍스트 메시 업데이트 후 실제 높이 계산
            snsText.ForceMeshUpdate();
            float actualHeight = snsText.preferredHeight;
            
            // SNSText 높이를 실제 텍스트 높이에 맞게 조정
            snsRect.sizeDelta = new Vector2(900f, actualHeight);
            
            // SNSText 위치를 NameText와 같은 x축에 배치
            if (nameText != null)
            {
                var nameRect = nameText.GetComponent<RectTransform>();
                snsRect.anchoredPosition = new Vector2(nameRect.anchoredPosition.x, 0); // NameText와 같은 x축, HeightGroup 위쪽
            }
            else
            {
                snsRect.anchoredPosition = new Vector2(0, 0); // 기본값
            }
        }
        
        if (likesText != null)
        {
            likesText.text = $"♥ {data.likes}";
            
            // 폰트 크기는 고정하고 너비만 조절
            likesText.ForceMeshUpdate();
            var likesRect = likesText.GetComponent<RectTransform>();
            float likesWidth = Mathf.Max(likesText.preferredWidth + 5f, 30f); // 최소 30px
            likesRect.sizeDelta = new Vector2(likesWidth, likesRect.sizeDelta.y);
            
            // LikesText를 HeightGroup에서 제거하고 feedItem의 직접 자식으로 이동
            likesText.transform.SetParent(feedItem.transform, false);
            
            // LikesText 위치를 SNSText 밑에 30px 간격으로 화면 가운데에 배치
            if (snsText != null)
            {
                var snsRect = snsText.GetComponent<RectTransform>();
                float spacing = 30f; // SNSText와 LikesText 사이 간격 (더 넉넉하게)
                
                // LikesText의 anchor와 pivot 설정
                likesRect.anchorMin = new Vector2(0.5f, 0.5f); // 가운데 앵커
                likesRect.anchorMax = new Vector2(0.5f, 0.5f); // 가운데 앵커
                likesRect.pivot = new Vector2(0.5f, 0.5f); // 가운데 피벗
                
                // SNSText의 실제 텍스트 높이를 강제로 다시 계산
                snsText.ForceMeshUpdate(); // 텍스트 메시 강제 업데이트
                float snsActualHeight = snsText.preferredHeight; // 실제 텍스트 높이
                
                // SNSText의 맨 아래 위치 계산 (중앙에서 높이의 절반을 빼면 맨 아래)
                float snsBottomY = snsRect.anchoredPosition.y - snsActualHeight/2;
                
                // LikesText 위치 계산 (SNSText 맨 아래에서 30px 더 아래)
                float likesY = snsBottomY - spacing - likesRect.sizeDelta.y/2;
                
                likesRect.anchoredPosition = new Vector2(0, likesY); // 화면 가운데 (x=0)
                
            }
        } 
    } 
}