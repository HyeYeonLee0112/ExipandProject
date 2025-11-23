using TMPro;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.UI;
using System;

public class UI_StoryScene : UI_Scene
{
    #region Enum
    enum GameObjects
    {
        Background,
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
        ExitButton,
        AutoButton,
    }

    enum Texts
    {
        DialogueText,
        NameText,
        VolumeText,
        BGMText,
        SEText,
    }
    enum Panels
    {
        Panel,
    }

    enum Sliders
    {
        VolumeSlider,
        BGMSlider,
        SESlider,
    }

		enum Images
		{
			Background,
		}

    #endregion
    Image _imageLeft;
		Image _imageRight;
		Image _backgroundImage;

		// 설정 패널 (SubUI_Setting)
		GameObject _settingPanel;
		// 로그 패널 (SubUI_Log)
		SubUI_Log _logPanel;

		bool _didBindUpdate;

    public override bool Init()
    {
        Debug.Log("[UI_StoryScene] 초기화 시작");

        Bind<TextMeshProUGUI>(typeof(Texts));
        Bind<GameObject>(typeof(GameObjects));
        Bind<Image>(typeof(Images));
        Bind<Button>(typeof(Btns), true);

        AddUIEvent(GetObject((int)GameObjects.Background), OnClickBlockPanel);
        AddUIEvent(GetButton((int)Btns.SkipButton).gameObject, OnClickSkip);
        AddUIEvent(GetButton((int)Btns.LogButton).gameObject, OnClickLog);
        AddUIEvent(GetButton((int)Btns.SettingButton).gameObject, OnClickSetting);
        AddUIEvent(GetButton((int)Btns.ExitButton).gameObject, OnClickExitSetting);

			// 설정 패널 캐시 및 기본 비활성화 보장
			var settingTf = transform.Find("BlockPanel/SubUI_Setting");
			if (settingTf != null)
			{
				_settingPanel = settingTf.gameObject;
				_settingPanel.SetActive(false);
			}

			// 로그 패널 캐시 및 초기화 (비활성 오브젝트도 찾기)
			_logPanel = GetComponentInChildren<SubUI_Log>(true);
			if (_logPanel == null)
			{
				// 컴포넌트가 없으면 GameObject를 찾아서 추가
				var logGo = Util.FindChild(gameObject, "SubUI_Log", true, true);
				if (logGo != null)
				{
					_logPanel = logGo.AddComponent<SubUI_Log>();
				}
			}
			
			if (_logPanel != null)
			{
				_logPanel.Init();
				_logPanel.gameObject.SetActive(false);
			}
			else
			{
				Debug.LogWarning("[UI_StoryScene] SubUI_Log를 찾을 수 없습니다. 프리팹에 'SubUI_Log' 이름의 GameObject가 있는지 확인하세요.");
			}

			// 이미지 캐시 준비
			_imageLeft = GetObject((int)GameObjects.CharacterImage_L).GetComponent<Image>();
			_imageRight = GetObject((int)GameObjects.CharacterImage_R).GetComponent<Image>();
			_backgroundImage = GetImage((int)Images.Background);
			if (_backgroundImage == null)
			{
				var bgTf = transform.Find("Background");
				if (bgTf != null)
					_backgroundImage = bgTf.GetComponent<Image>();
			}
			ClearPortraits();

			// 네임패널 기본 비활성화(나레이션이 많은 것 같아서..)
			var namePanel = GetObject((int)GameObjects.NamePanel);
			if (namePanel != null)
				namePanel.SetActive(false);

        // 데이터 로딩 완료 후 스토리 표시
        StartCoroutine(WaitForDataAndShowStory());

        return true;
    }

		void Update()
		{
			// 입력 처리: 마우스/키보드로 앞/뒤 이동
			if (Managers.Story == null)
				return;

			// 로그 창이나 설정 창이 열려있으면 스토리 진행하지 않음
			bool isPanelOpen = SubUI_Log.IsLogOpen ||
			                   (_settingPanel != null && _settingPanel.activeSelf) ||
			                   (_logPanel != null && _logPanel.gameObject.activeSelf);
			
			if (isPanelOpen)
				return;

			// 앞으로: 마우스 왼쪽, Space, RightArrow
			// 로그창을 닫을 때 발생한 마우스업은 무시
			if (Input.GetMouseButtonUp(0))
			{
				// 로그창에서 마우스업 이벤트를 무시해야 하는 경우
				if (SubUI_Log.ShouldIgnoreMouseUp)
					return;
				
				// UI 오브젝트를 클릭한 경우는 OnClickBlockPanel에서 처리하므로 무시
				// (Background 클릭 시 중복 방지)
				if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
					return;
					
				if (Managers.Story.NextLine())
					ShowCurrentStory();
				else
					End();
			}
			
			if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.RightArrow))
			{
				if (Managers.Story.NextLine())
					ShowCurrentStory();
				else
					End();
			}

			// 뒤로: 마우스 오른쪽, LeftArrow
			if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.LeftArrow))
			{
				if (Managers.Story.PrevLine())
					ShowCurrentStory();
			}
		}


    System.Collections.IEnumerator WaitForDataAndShowStory()
    {
        while (Managers.Data.Start == null ||
               Managers.Data.Stories == null ||
               Managers.Data.Stories.Count == 0 ||
               Managers.Story == null ||
               Managers.Game == null)
        {
            yield return null;
        }
        
        // 탈락 스토리인지 확인 (curID가 1이면 탈락 스토리)
        bool isEliminationStory = Managers.Story.curID == 1 && Managers.Story.startID == 1;
        
        if (isEliminationStory)
        {
            // 탈락 스토리는 이미 StartEliminationStory()에서 설정되었으므로 그대로 사용
            Debug.Log($"[UI_StoryScene] 탈락 스토리 표시 - startID: {Managers.Story.startID}, curID: {Managers.Story.curID}");
        }
        else
        {
            // 일반 스토리: 스토리 라운드(StoryStage) 기반 시작 ID 설정 및 공통 스토리 로드
            int currentRound = Managers.Game != null ? Managers.Game.StoryStage : 1;
            Debug.Log($"[UI_StoryScene] WaitForDataAndShowStory() - 현재 StoryStage: {currentRound}");
            Managers.Story.UpdateRoundBasedID();
            Debug.Log($"[UI_StoryScene] UpdateRoundBasedID() 후 - startID: {Managers.Story.startID}, curID: {Managers.Story.curID}");
            
            // 캐릭터 스토리는 공통 종료 시점에 StoryManager가 로드/전환함
            Managers.Story.ReloadCommonStoryForCurrentRound();
            
            // 시작 ID가 존재하지 않으면 경고만 출력하고 진행(StoryManager.Line에서 재시도/체크)
            if (Managers.Data.Stories.ContainsKey(Managers.Story.startID) == false)
            {
                Debug.LogWarning($"[UI_StoryScene] 시작 ID {Managers.Story.startID}가 데이터에 없음. 데이터 확인 필요");
            }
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
            // 현재 대사를 히스토리에 추가
            Managers.Story.AddToHistory(currentDialogue);

            // 캐릭터 이름 한글 변환 (MC, RapM, VocalM, DanceM 제외)
            string displayName = GetCharacterDisplayName(currentDialogue.Char);
            GetText((int)Texts.NameText).text = displayName;
            GetText((int)Texts.DialogueText).text = currentDialogue.Dialogue;

				// 네임패널 이름이 있을 때만 표시
				var hasName = string.IsNullOrEmpty(displayName) == false;
				var namePanelGo = GetObject((int)GameObjects.NamePanel);
				if (namePanelGo != null)
					namePanelGo.SetActive(hasName);

				// 배경 이미지 변경 (이미지 방식)
				if (_backgroundImage != null && string.IsNullOrEmpty(currentDialogue.Background) == false)
				{
					var bg = GetBackground(currentDialogue.Background);
					if (bg != null)
					{
						_backgroundImage.sprite = bg;
						_backgroundImage.color = Color.white;
						_backgroundImage.enabled = true;
					}
					else
					{
						Debug.LogWarning($"[UI_StoryScene] 배경 스프라이트 로드 실패: '{currentDialogue.Background}'");
					}
				}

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
			// 현재 화자를 오른쪽에
			ClearPortraits();

			if (string.IsNullOrEmpty(speakerName))
				return;

        // GetCharacter 메서드를 사용하여 동적으로 이미지 로드
        Enum.TryParse(speakerName, out Define.Characters character);
        Sprite sprite = GetCharacter(character);

        if (sprite != null)
        {
            _imageRight.sprite = sprite;
            _imageRight.color = Color.white;
            _imageRight.enabled = true;
        }
        else
        {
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

		// 캐릭터 이름을 한글로 변환 (MC, RapM, VocalM, DanceM 제외)
		string GetCharacterDisplayName(string characterName)
		{
			if (string.IsNullOrEmpty(characterName))
				return characterName;

			// MC, RapM, VocalM, DanceM은 영어로 그대로 표시
			if (characterName == "MC" || characterName == "RapM" || 
			    characterName == "VocalM" || characterName == "DanceM")
				return characterName;

			// Define.Characters enum으로 파싱 시도
			if (Enum.TryParse(characterName, true, out Define.Characters character))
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

    void OnClickBlockPanel(PointerEventData e)
    {
        // 로그 창이나 설정 창이 열려있으면 스토리 진행하지 않음
        bool isPanelOpen = SubUI_Log.IsLogOpen ||
                           (_settingPanel != null && _settingPanel.activeSelf) ||
                           (_logPanel != null && _logPanel.gameObject.activeSelf);
        
        if (isPanelOpen)
            return;
            
        // 로그창을 닫을 때 발생한 클릭은 무시
        if (SubUI_Log.ShouldIgnoreMouseUp)
            return;
            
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
		// 스토리 스킵 시 스토리 라운드 증가 후 종료 처리
		if (Managers.Game != null)
			Managers.Game.StoryStage++;
		
		// 로그 데이터 초기화
		if (Managers.Story != null)
			Managers.Story.ClearHistory();
		
		End();
    }


    void End()
	{
		// 로그 데이터 초기화 (스토리 종료 시)
		if (Managers.Story != null)
			Managers.Story.ClearHistory();
		
        // 스토리 라운드 증가 (온보딩 완료 여부와 관계없이)
        if (Managers.Game != null)
        {
            int currentStage = Managers.Game.StoryStage;
            Debug.Log($"[UI_StoryScene] End() 호출 - 현재 StoryStage: {currentStage}, HasCompletedOnboarding: {Managers.Game.HasCompletedOnboarding}");
            
            // 1회차는 스토리가 끝나면 무조건 증가
            // 2회차 이상은 공통+캐릭터 스토리가 모두 끝났을 때만 증가
            if (currentStage == 1)
            {
                Managers.Game.StoryStage++;
                Debug.Log($"[UI_StoryScene] 1회차 완료 - StoryStage를 {currentStage}에서 {Managers.Game.StoryStage}로 증가");
            }
            else if (Managers.Story != null && Managers.Story.IsRoundComplete)
            {
                Managers.Game.StoryStage++;
                Debug.Log($"[UI_StoryScene] {currentStage}회차 완료 (IsRoundComplete) - StoryStage를 {currentStage}에서 {Managers.Game.StoryStage}로 증가");
            }
            else
            {
                Debug.Log($"[UI_StoryScene] {currentStage}회차 - StoryStage 증가 안 함 (IsRoundComplete: {Managers.Story?.IsRoundComplete})");
            }
        }
		
        if (Managers.Game.HasCompletedOnboarding == false)
		{
            Managers.UI.CloseSceneUI();
            Managers.UI.ClosePopupUI();
            Managers.UI.ShowSceneUI<UI_Character>();
        }
		else if(Managers.Game.DidEnd == true)
        {
			Debug.Log("게임 엔딩 스토리 종료");
			Managers.UI.CloseSceneUI();
			if (Managers.Game.EndRountine == 0)
            {
				Managers.UI.ShowSceneUI<UI_Ranking>();
				Debug.Log("최종 순위 발표식");

			}
			else
				Managers.UI.ShowSceneUI<UI_TitleScene>();
        }
		else
		{
			Managers.Game.RoutineExcute();
        }
    }

		void OnClickSetting(PointerEventData e)
		{
			if (_settingPanel == null)
			{
				var settingTf = transform.Find("BlockPanel/SubUI_Setting");
				if (settingTf != null)
					_settingPanel = settingTf.gameObject;
			}

			if (_settingPanel != null)
				_settingPanel.SetActive(true);
		}

		void OnClickExitSetting(PointerEventData e)
		{
			if (_settingPanel == null)
			{
				var settingTf = transform.Find("BlockPanel/SubUI_Setting");
				if (settingTf != null)
					_settingPanel = settingTf.gameObject;
			}

			if (_settingPanel != null)
				_settingPanel.SetActive(false);
		}

		void OnClickLog(PointerEventData e)
		{
			if (_logPanel != null)
			{
				// OnEnable()에서 자동으로 RefreshLog()가 호출되므로 여기서는 활성화만
				_logPanel.gameObject.SetActive(true);
			}
			else
			{
				Debug.LogWarning("[UI_StoryScene] SubUI_Log를 찾을 수 없습니다. 프리팹에 SubUI_Log가 있는지 확인하세요.");
			}
		}
}