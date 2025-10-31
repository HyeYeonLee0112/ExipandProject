using TMPro;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UI_StoryScene : UI_Scene
{
    #region Enum
    enum GameObjects
    {
        BlockPanel,
        CharacterImage_R,
        CharacterImage_L,
        DialoguePanel,
        NamePanel,
    }

    enum Btns
    {
        LogButton,
        SaveButton,
        SkipButton,
        SettingButton,
        AutoButton,
    }

    enum Texts
    {
        DialogueText,
        NameText,
    }
    #endregion

		// 이름-스프라이트 매핑 캐시
		Dictionary<string, Sprite> _portraitByName;
		Image _imageLeft;
		Image _imageRight;

		// Standing 이미지가 들어있는 리소스 경로 (Resources/ 하위)
		const string StandingResourceRoot = "4Art/Standing";

		bool _didBindUpdate;

    public override bool Init()
    {
        Debug.Log("[UI_StoryScene] 초기화 시작");

        Bind<TextMeshProUGUI>(typeof(Texts));
        Bind<GameObject>(typeof(GameObjects));
        Bind<Button>(typeof(Btns));

        AddUIEvent(GetObject((int)GameObjects.BlockPanel), OnClickBlockPanel);
        AddUIEvent(GetButton((int)Btns.SkipButton).gameObject, OnClickSkip);

			// 이미지 캐시 준비
			_imageLeft = GetObject((int)GameObjects.CharacterImage_L).GetComponent<Image>();
			_imageRight = GetObject((int)GameObjects.CharacterImage_R).GetComponent<Image>();
			BuildPortraitMap();
			ClearPortraits();

        // 데이터 로딩 완료 후 스토리 표시
        StartCoroutine(WaitForDataAndShowStory());

        return true;
    }

		void Update()
		{
			// 입력 처리: 마우스/키보드로 앞/뒤 이동
			if (Managers.Story == null)
				return;

			// 앞으로: 마우스 왼쪽, Space, RightArrow
			if (Input.GetMouseButtonUp(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.RightArrow))
			{
				if (Managers.Story.NextLine())
					ShowCurrentStory();
				else
					Managers.Game.RoutineExcute();
			}

			// 뒤로: 마우스 오른쪽, LeftArrow
			if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.LeftArrow))
			{
				if (Managers.Story.PrevLine())
					ShowCurrentStory();
			}
		}

		void BuildPortraitMap()
		{
			// 필요 캐릭터들의 스탠딩 이미지를 미리 로드
			_portraitByName = new Dictionary<string, Sprite>();

			// 리소스 파일명 주의: 확장자 제외, 정확히 파일명과 일치해야 함
			TryAddPortrait("Chahyun", $"{StandingResourceRoot}/Chahyun_School");
			TryAddPortrait("차현", $"{StandingResourceRoot}/Chahyun_School");

			TryAddPortrait("Jian", $"{StandingResourceRoot}/Jian_School");
			TryAddPortrait("지안", $"{StandingResourceRoot}/Jian_School");

			TryAddPortrait("Seungyeon", $"{StandingResourceRoot}/Seungyeon_School");
			TryAddPortrait("승연", $"{StandingResourceRoot}/Seungyeon_School");
		}

		void TryAddPortrait(string key, string resourcePath)
		{
			if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(resourcePath))
				return;

			// 프로젝트의 리소스 매니저를 우선 사용
			Sprite sprite = Managers.Resource != null
				? Managers.Resource.Load<Sprite>(resourcePath)
				: Resources.Load<Sprite>(resourcePath);

			if (sprite != null)
			{
				_portraitByName[key] = sprite;
			}
			else
			{
				Debug.LogWarning($"[UI_StoryScene] 스탠딩 이미지 로드 실패: {key} -> {resourcePath}");
			}
		}

    System.Collections.IEnumerator WaitForDataAndShowStory()
    {
        while (Managers.Data.Start == null ||
               Managers.Data.Stories == null ||
               Managers.Data.Stories.Count == 0 ||
               Managers.Story == null ||
               Managers.Data.Stories.ContainsKey(Managers.Story.startID) == false)
        {
            yield return null;
        }
        ShowCurrentStory();
    }

    void ShowCurrentStory()
    {
        //Debug.Log("[UI_StoryScene] ShowCurrentStory 호출");

        // StoryManager가 초기화되었는지 확인
        if (Managers.Story == null)
        {
            Debug.LogError("[UI_StoryScene] Managers.Story가 null입니다!");
            return;
        }

        DialogueData currentDialogue = Managers.Story.Line;
        if (currentDialogue != null)
        {
            GetText((int)Texts.NameText).text = currentDialogue.Char;
            GetText((int)Texts.DialogueText).text = currentDialogue.Dialogue;

				// 화자 스탠딩 이미지 갱신
				SetSpeakerPortrait(currentDialogue.Char);
            //Debug.Log($"[UI_StoryScene] 대화 표시: {currentDialogue.Dialogue}");
        }
        else
        {
            Debug.LogWarning("[UI_StoryScene] 현재 대화가 null입니다!");
            // 기본 텍스트 설정
            GetText((int)Texts.NameText).text = "";
            GetText((int)Texts.DialogueText).text = "대화를 불러올 수 없습니다.";
				ClearPortraits();
        }
    }

		void SetSpeakerPortrait(string speakerName)
		{
			if (_portraitByName == null)
				BuildPortraitMap();

			// 좌우 정책: 현재 화자를 오른쪽에, 왼쪽은 비워두기 (간단 정책)
			ClearPortraits();

			if (string.IsNullOrEmpty(speakerName))
				return;

			if (_portraitByName.TryGetValue(speakerName, out var sprite))
			{
				_imageRight.sprite = sprite;
				_imageRight.color = Color.white;
				_imageRight.enabled = true;
			}
			else
			{
				// 매핑이 없으면 로그만 남기고 이미지는 비움
				Debug.LogWarning($"[UI_StoryScene] 화자에 대한 스탠딩 이미지 없음: {speakerName}");
			}
		}

		void ClearPortraits()
		{
			if (_imageLeft != null)
			{
				_imageLeft.sprite = null;
				_imageLeft.color = new Color(1, 1, 1, 0);
				_imageLeft.enabled = false;
			}
			if (_imageRight != null)
			{
				_imageRight.sprite = null;
				_imageRight.color = new Color(1, 1, 1, 0);
				_imageRight.enabled = false;
			}
		}

    void OnClickBlockPanel(PointerEventData e)
    {
        //Debug.Log("[UI_StoryScene] 블록 패널 클릭");
        if (Managers.Story.NextLine())
        {
            ShowCurrentStory();
        }
        else
        {
            Debug.Log("대화 끝!");
			End();
        }
    }

	public void OnClickSkip(PointerEventData e)
	{
		End();
	}


    void End()
	{
        if (Managers.Game.HasCompletedOnboarding == true 
			|| Managers.Instance.주인공_테스트 == true)
            Managers.Game.RoutineExcute();
		else
		{
            Managers.UI.CloseSceneUI();
            Managers.UI.ClosePopupUI();
            Managers.UI.ShowSceneUI<UI_Character>();

        }
    }
}