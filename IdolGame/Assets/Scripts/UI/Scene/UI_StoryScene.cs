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
        
        // 탈락 스토리(1) 또는 데뷔/최종탈락 스토리(7001, 8001)인지 확인
        int currentID = Managers.Story.curID;
        bool isEliminationStory = Managers.Story != null && Managers.Story.IsEliminationStory; // 탈락 스토리 모드 확인
        bool isDebutOrFinalEliminationStory = currentID == 7001 || currentID == 8001;
        
        if (isEliminationStory)
        {
            // 중간 탈락 스토리: 공통 스토리 없이 캐릭터 스토리만 표시
            // 이미 StartEliminationStory()에서 캐릭터 스토리만 로드되었으므로 그대로 사용
            Debug.Log($"[UI_StoryScene] 중간 탈락 스토리 표시 - startID: {Managers.Story.startID}, curID: {Managers.Story.curID} (공통 스토리 제외)");
        }
        else if (isDebutOrFinalEliminationStory)
        {
            // 데뷔 성공(7001) 또는 최종 탈락(8001) 스토리: 캐릭터 스토리만 사용 (공통 스토리 로드 안 함)
            // 캐릭터 스토리 파일에서 해당 ID 로드
            if (Managers.Game != null && Managers.Game.MainCharacter != null)
            {
                Managers.Story.LoadCharacterStoryForSpecificID(Managers.Game.MainCharacter.Name, currentID);
            }
            Debug.Log($"[UI_StoryScene] 데뷔/최종탈락 스토리 표시 - startID: {Managers.Story.startID}, curID: {Managers.Story.curID}");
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
        // 디버그: 현재 스토리 ID 로그
        if (Managers.Story != null)
            Debug.Log($"[UI_StoryScene] ShowCurrentStory 호출 - curID: {Managers.Story.curID}");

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

				// 화자 스탠딩 이미지 갱신 (양쪽 지원)
				SetPortraits(currentDialogue);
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

		// 캐릭터 이름과 의상 정보 파싱 (S/T 형식만 지원)
		private (string characterName, string costumeType) ParseCharacterInfo(string charInfo)
		{
			if (string.IsNullOrEmpty(charInfo))
				return (null, null);

			string characterName = null;
			string costumeType = null;

			// 짧은 형식 확인 (예: "ChohaS", "ChohaT")
			char lastChar = charInfo[charInfo.Length - 1];
			if (lastChar == 'S' || lastChar == 's')
			{
				// 마지막 문자가 S면 School
				characterName = charInfo.Substring(0, charInfo.Length - 1);
				costumeType = "School";
			}
			else if (lastChar == 'T' || lastChar == 't')
			{
				// 마지막 문자가 T면 Training
				characterName = charInfo.Substring(0, charInfo.Length - 1);
				costumeType = "Training";
			}
			else
			{
				// 의상 타입 없음 (기본값)
				characterName = charInfo;
				costumeType = null;
			}

			return (characterName, costumeType);
		}

		// 양쪽 캐릭터 포트레이트 설정
		void SetPortraits(DialogueData dialogue)
		{
			if (dialogue == null)
			{
				ClearPortraits();
				return;
			}

			// LeftChar와 RightChar가 있으면 우선 사용, 없으면 기존 Character 사용
			string leftCharInfo = !string.IsNullOrEmpty(dialogue.LeftChar) ? dialogue.LeftChar : null;
			string rightCharInfo = !string.IsNullOrEmpty(dialogue.RightChar) ? dialogue.RightChar : dialogue.Char;

			Debug.Log($"[UI_StoryScene] SetPortraits - LeftChar: '{dialogue.LeftChar}', RightChar: '{dialogue.RightChar}', Character: '{dialogue.Char}'");
			Debug.Log($"[UI_StoryScene] 파싱된 값 - leftCharInfo: '{leftCharInfo}', rightCharInfo: '{rightCharInfo}'");

			// 화자 이름 파싱 (Character 필드에서)
			string speakerName = null;
			if (!string.IsNullOrEmpty(dialogue.Char))
			{
				var (parsedName, _) = ParseCharacterInfo(dialogue.Char);
				speakerName = parsedName;
			}

			// 왼쪽 캐릭터 이름 파싱 (중복 체크용)
			string leftCharName = null;
			if (!string.IsNullOrEmpty(leftCharInfo))
			{
				var (parsedName, _) = ParseCharacterInfo(leftCharInfo);
				leftCharName = parsedName;
			}

			// 둘 다 비어있으면 모두 지움
			if (string.IsNullOrEmpty(leftCharInfo) && string.IsNullOrEmpty(rightCharInfo))
			{
				ClearPortraits();
				return;
			}

			// 왼쪽 캐릭터 설정
			if (!string.IsNullOrEmpty(leftCharInfo))
			{
				var (charName, costumeType) = ParseCharacterInfo(leftCharInfo);
				Debug.Log($"[UI_StoryScene] 왼쪽 파싱 결과 - charName: '{charName}', costumeType: '{costumeType}'");
				
				if (!string.IsNullOrEmpty(charName) && Enum.TryParse(charName, true, out Define.Characters leftCharacter))
				{
					Sprite leftSprite = !string.IsNullOrEmpty(costumeType) 
						? GetCharacter(leftCharacter, costumeType) 
						: GetCharacter(leftCharacter);
					
					Debug.Log($"[UI_StoryScene] 왼쪽 스프라이트 로드 - character: {leftCharacter}, costumeType: '{costumeType}', sprite: {(leftSprite != null ? "있음" : "없음")}");
					
					if (leftSprite != null)
					{
						_imageLeft.sprite = leftSprite;
						// 나레이션이면 모든 캐릭터 밝게, 화자가 있으면 화자만 밝게
						bool isSpeaker = string.IsNullOrEmpty(speakerName) || // 나레이션이면 밝게
						                 charName.Equals(speakerName, System.StringComparison.OrdinalIgnoreCase);
						_imageLeft.color = isSpeaker ? Color.white : new Color(0.5f, 0.5f, 0.5f, 1f); // 화자가 아니면 어둡게
						_imageLeft.enabled = true;
						Debug.Log($"[UI_StoryScene] 왼쪽 캐릭터 표시 성공: {leftCharacter} (화자: {isSpeaker}, 나레이션: {string.IsNullOrEmpty(speakerName)})");
					}
					else
					{
						Debug.LogWarning($"[UI_StoryScene] 왼쪽 캐릭터 스탠딩 이미지 없음: {leftCharInfo}");
						// 이미지가 없으면 왼쪽 지움
						if (_imageLeft != null)
						{
							_imageLeft.sprite = null;
							_imageLeft.color = new Color(1, 1, 1, 0);
							_imageLeft.enabled = false;
						}
					}
				}
				else
				{
					Debug.LogWarning($"[UI_StoryScene] 왼쪽 캐릭터 파싱 실패 - charName: '{charName}'");
					// 파싱 실패 시 왼쪽 지움
					if (_imageLeft != null)
					{
						_imageLeft.sprite = null;
						_imageLeft.color = new Color(1, 1, 1, 0);
						_imageLeft.enabled = false;
					}
				}
			}
			else
			{
				// LeftChar가 비어있으면 왼쪽 지움
				if (_imageLeft != null)
				{
					_imageLeft.sprite = null;
					_imageLeft.color = new Color(1, 1, 1, 0);
					_imageLeft.enabled = false;
				}
			}

			// 오른쪽 캐릭터 설정
			if (!string.IsNullOrEmpty(rightCharInfo))
			{
				var (charName, costumeType) = ParseCharacterInfo(rightCharInfo);
				Debug.Log($"[UI_StoryScene] 오른쪽 파싱 결과 - charName: '{charName}', costumeType: '{costumeType}'");
				
				// LeftChar와 Character가 같은 캐릭터면 오른쪽에 표시하지 않음
				if (!string.IsNullOrEmpty(leftCharName) && 
				    !string.IsNullOrEmpty(charName) && 
				    leftCharName.Equals(charName, System.StringComparison.OrdinalIgnoreCase))
				{
					Debug.Log($"[UI_StoryScene] 왼쪽과 오른쪽이 같은 캐릭터({charName})이므로 오른쪽 표시 안 함");
					if (_imageRight != null)
					{
						_imageRight.sprite = null;
						_imageRight.color = new Color(1, 1, 1, 0);
						_imageRight.enabled = false;
					}
				}
				else if (!string.IsNullOrEmpty(charName) && Enum.TryParse(charName, true, out Define.Characters rightCharacter))
				{
					Debug.Log($"[UI_StoryScene] 오른쪽 Enum 파싱 성공 - character: {rightCharacter}");
					Sprite rightSprite = !string.IsNullOrEmpty(costumeType) 
						? GetCharacter(rightCharacter, costumeType) 
						: GetCharacter(rightCharacter);
					
					Debug.Log($"[UI_StoryScene] 오른쪽 스프라이트 로드 - character: {rightCharacter}, costumeType: '{costumeType}', sprite: {(rightSprite != null ? "있음" : "없음")}");
					
					if (rightSprite != null)
					{
						_imageRight.sprite = rightSprite;
						// 나레이션이면 모든 캐릭터 밝게, 화자가 있으면 화자만 밝게
						bool isSpeaker = string.IsNullOrEmpty(speakerName) || // 나레이션이면 밝게
						                 charName.Equals(speakerName, System.StringComparison.OrdinalIgnoreCase);
						_imageRight.color = isSpeaker ? Color.white : new Color(0.5f, 0.5f, 0.5f, 1f); // 화자가 아니면 어둡게
						_imageRight.enabled = true;
						Debug.Log($"[UI_StoryScene] 오른쪽 캐릭터 표시 성공: {rightCharacter} (화자: {isSpeaker}, 나레이션: {string.IsNullOrEmpty(speakerName)})");
					}
					else
					{
						Debug.LogWarning($"[UI_StoryScene] 오른쪽 캐릭터 스탠딩 이미지 없음: {rightCharInfo} (character: {rightCharacter}, costumeType: '{costumeType}')");
						// 이미지가 없으면 오른쪽 지움
						if (_imageRight != null)
						{
							_imageRight.sprite = null;
							_imageRight.color = new Color(1, 1, 1, 0);
							_imageRight.enabled = false;
						}
					}
				}
				else
				{
					Debug.LogWarning($"[UI_StoryScene] 오른쪽 캐릭터 Enum 파싱 실패 - charName: '{charName}'");
					// 파싱 실패 시 오른쪽 지움
					if (_imageRight != null)
					{
						_imageRight.sprite = null;
						_imageRight.color = new Color(1, 1, 1, 0);
						_imageRight.enabled = false;
					}
				}
			}
			else
			{
				// RightChar와 Character가 모두 비어있으면 오른쪽 지움
				if (_imageRight != null)
				{
					_imageRight.sprite = null;
					_imageRight.color = new Color(1, 1, 1, 0);
					_imageRight.enabled = false;
				}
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

			// T나 S가 붙어있으면 제거 (의상 타입 정보 제거)
			string cleanName = characterName;
			if (characterName.Length > 0)
			{
				char lastChar = characterName[characterName.Length - 1];
				if (lastChar == 'S' || lastChar == 's' || lastChar == 'T' || lastChar == 't')
				{
					cleanName = characterName.Substring(0, characterName.Length - 1);
				}
			}

			// Define.Characters enum으로 파싱 시도
			if (Enum.TryParse(cleanName, true, out Define.Characters character))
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
		// 탈락 스토리 모드일 때는 스토리 라운드 증가하지 않음
		bool isEliminationStory = Managers.Story != null && Managers.Story.IsEliminationStory;
		
		// 스토리 스킵 시 스토리 라운드 증가 후 종료 처리 (탈락 스토리 제외)
		if (Managers.Game != null && !isEliminationStory)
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
		
        // 중간 탈락 스토리(1)는 크레딧 없이 바로 타이틀씬으로
        // 데뷔 성공(7001), 최종 탈락(8001)만 크레딧 씬으로
        int currentID = Managers.Story != null ? Managers.Story.curID : -1;
        bool isEliminationStory = Managers.Story != null && Managers.Story.IsEliminationStory; // 중간 탈락 스토리 모드 확인
        bool isDebutOrFinalEliminationStory = currentID == 7001 || currentID == 8001;
        
        // 중간 탈락 스토리: 크레딧 없이 바로 타이틀씬으로
        if (isEliminationStory)
        {
            Debug.Log($"[UI_StoryScene] 중간 탈락 스토리 종료 - 타이틀씬으로 이동 (curID: {currentID})");
            Managers.UI.CloseSceneUI();
            Managers.UI.ClosePopupUI();
            Managers.UI.ShowSceneUI<UI_TitleScene>();
            return;
        }
        
        // 데뷔 성공/최종 탈락: 크레딧 씬으로
        if (isDebutOrFinalEliminationStory)
        {
            Debug.Log($"[UI_StoryScene] 데뷔/최종탈락 스토리 종료 - 크레딧 씬으로 이동");
            Managers.UI.CloseSceneUI();
            Managers.UI.ClosePopupUI();
            Managers.UI.ShowSceneUI<UI_End>();
            return;
        }
		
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