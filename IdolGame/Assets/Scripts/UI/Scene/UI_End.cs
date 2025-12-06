using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;
using System.Collections;

public class UI_End : UI_Scene
{
    #region Enum
    enum GameObjects
    {
        ScrollView,
        Content,
    }

    enum Images
    {
        CreditImage,
    }

    enum Btns
    {
        SkipButton,
    }
    #endregion

    private RectTransform _contentRect;
    private ScrollRect _scrollRect;
    private Image _creditImage;
    private float _scrollSpeed = 120f; // 픽셀/초
    private Tween _scrollTween;
    private bool _isScrolling = false;

    public override bool Init()
    {
        Bind<GameObject>(typeof(GameObjects));
        Bind<Image>(typeof(Images));
        Bind<Button>(typeof(Btns), true);

        // ScrollView와 Content 참조 가져오기
        GameObject scrollViewObj = GetObject((int)GameObjects.ScrollView);
        if (scrollViewObj == null)
            scrollViewObj = Util.FindChild(this.gameObject, "Scroll View", true);
        
        if (scrollViewObj != null)
        {
            _scrollRect = scrollViewObj.GetComponent<ScrollRect>();
            if (_scrollRect == null)
            {
                Debug.LogError("[UI_End] ScrollView에 ScrollRect 컴포넌트가 없습니다.");
                return false;
            }
        }
        else
        {
            Debug.LogError("[UI_End] Scroll View 오브젝트를 찾을 수 없습니다.");
            return false;
        }

        GameObject contentObj = GetObject((int)GameObjects.Content);
        if (contentObj == null)
            contentObj = Util.FindChild(this.gameObject, "Content", true);
        
        if (contentObj != null)
        {
            _contentRect = contentObj.GetComponent<RectTransform>();
            if (_contentRect == null)
            {
                Debug.LogError("[UI_End] Content에 RectTransform이 없습니다.");
                return false;
            }
        }
        else
        {
            Debug.LogError("[UI_End] Content 오브젝트를 찾을 수 없습니다.");
            return false;
        }

        _creditImage = GetImage((int)Images.CreditImage);
        if (_creditImage == null)
        {
            GameObject imageObj = Util.FindChild(this.gameObject, "Image", true);
            if (imageObj != null)
                _creditImage = imageObj.GetComponent<Image>();
        }

        //// 스킵 버튼 이벤트 추가
        //Button skipButton = GetButton((int)Btns.SkipButton);
        //if (skipButton != null)
        //{
        //    AddUIEvent(skipButton.gameObject, OnClickSkip);
        //}

        // 아무데나 클릭 시 스킵
        AddUIEvent(this.gameObject, OnClickSkip);

        // 초기 위치 설정 전까지 Content 비활성화 (깜빡임 방지)
        if (_contentRect != null)
        {
            _contentRect.gameObject.SetActive(false);
        }

        // 크레딧 스크롤 시작
        StartCoroutine(StartCreditScroll());

        return true;
    }

    private IEnumerator StartCreditScroll()
    {
        // 한 프레임 대기 (레이아웃 계산 완료 대기)
        yield return null;

        if (_contentRect == null || _creditImage == null)
        {
            Debug.LogError("[UI_End] Content 또는 CreditImage가 없습니다.");
            GoToTitle();
            yield break;
        }

        // 크레딧 이미지 높이 확인
        float creditImageHeight = 6000;
        //if (creditImageHeight <= 0)
        //{
        //    // 이미지 높이가 0이면 스프라이트에서 가져오기
        //    if (_creditImage.sprite != null)
        //    {
        //        creditImageHeight = _creditImage.sprite.rect.height;
        //    }
        //    else
        //    {
        //        Debug.LogWarning("[UI_End] 크레딧 이미지가 할당되지 않았습니다.");
        //        GoToTitle();
        //        yield break;
        //    }
        //}

        // Content 높이는 프리팹 설정 그대로 사용 (필요시에만 조정)
        Canvas canvas = GetComponentInParent<Canvas>();
        float screenHeight = canvas != null ? canvas.pixelRect.height : Screen.height;
        
        float startY = _contentRect.anchoredPosition.y;
        
        // 초기 위치 설정 후 Content 활성화 (깜빡임 방지)
        _contentRect.gameObject.SetActive(true);

        // 페이드 인 효과를 위한 CanvasGroup 추가 또는 가져오기
        CanvasGroup contentCanvasGroup = _contentRect.GetComponent<CanvasGroup>();
        if (contentCanvasGroup == null)
        {
            contentCanvasGroup = _contentRect.gameObject.AddComponent<CanvasGroup>();
        }
        
        // 초기 불투명도 0으로 설정
        contentCanvasGroup.alpha = 0f;

        // 목표 위치 계산 (이미지가 완전히 화면 위로 나갈 때까지)

        float targetY = startY + creditImageHeight * 1.01f;
        
        // 디버그: 위치 정보 출력
        Debug.Log($"[UI_End] 크레딧 스크롤 - 시작: {startY}, 목표: {targetY}, 이미지 높이: {creditImageHeight}, 화면 높이: {screenHeight}, 거리: {targetY - startY}");

        // 스크롤 시간 계산
        float scrollDistance = targetY - startY;
        float scrollDuration = scrollDistance / _scrollSpeed;

        // 페이드 인 효과 (1초 동안)
        float fadeInDuration = 1f;
        contentCanvasGroup.DOFade(1f, fadeInDuration)
            .SetEase(Ease.InQuad)
            .OnComplete(() =>
            {
                // 페이드 인 완료 후 스크롤 시작
                _isScrolling = true;
                
                // DOTween으로 스크롤 애니메이션
                _scrollTween = _contentRect.DOAnchorPosY(targetY, scrollDuration)
                    .SetEase(Ease.Linear)
                    .OnComplete(() =>
                    {
                        _isScrolling = false;
                        // 스크롤 완료 후 타이틀 씬으로 이동
                        GoToTitle();
                    });
            });

        Debug.Log($"[UI_End] 크레딧 스크롤 시작 - 거리: {scrollDistance}, 시간: {scrollDuration}초");
    }

    private void OnClickSkip(PointerEventData eventData)
    {
        if (_isScrolling)
        {
            // 스크롤 중이면 중단하고 바로 타이틀으로
            if (_scrollTween != null && _scrollTween.IsActive())
            {
                _scrollTween.Kill();
            }
            _isScrolling = false;
            GoToTitle();
        }
    }

    private void GoToTitle()
    {
        Debug.Log("[UI_End] 크레딧 종료 - 타이틀 씬으로 이동");
        Managers.UI.CloseSceneUI();
        Managers.UI.ClosePopupUI();
        Managers.UI.ShowSceneUI<UI_TitleScene>();
    }

    private void OnDestroy()
    {
        // 씬이 파괴될 때 Tween 정리
        if (_scrollTween != null && _scrollTween.IsActive())
        {
            _scrollTween.Kill();
        }
    }
}

