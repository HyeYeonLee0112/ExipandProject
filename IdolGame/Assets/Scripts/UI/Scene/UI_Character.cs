using TMPro;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Unity.VisualScripting;

public class UI_Character : UI_Scene
{
    #region Enum
    enum Images
    {
        CharacterImage,
    }

    enum CharacterIcons
    {
        CharacterIcon_0,
        CharacterIcon_1,
        CharacterIcon_2,
        CharacterIcon_3,
        CharacterIcon_4,
        CharacterIcon_5,
    }

    enum Texts
    {
        NameText,
        InfoText,
        TypeText,
    }

    enum Btns
    {
        SelectButton,
    }

    enum GameObjects
    {
        SelectFrame,
    }
    #endregion

    private int _selectedCharacterIndex = 0;
    private _CharacterData[] _characters;

    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        Bind<Image>(typeof(Images));
        Bind<Transform>(typeof(CharacterIcons));
        Bind<TextMeshProUGUI>(typeof(Texts));
        Bind<GameObject>(typeof(GameObjects));
        Bind<Button>(typeof(Btns));
        
        GetButton((int)Btns.SelectButton).onClick.AddListener(OnSelectButtonClick);

        StartCoroutine(WaitForDataAndInitialize());
        return true;
    }

    private IEnumerator WaitForDataAndInitialize()
    {
        while (Managers.Data.Characters == null || Managers.Data.Characters.Count == 0)
        {
            yield return null;
        }

        LoadCharacterData();
        SetupUIEvents();
        SetupCharacterIcons();
        
        yield return null;
        
        // 선택 프레임을 첫 번째 캐릭터 위치로 설정
        UpdateSelectionFrame();
        
        // 초기 캐릭터 선택
        SelectCharacter(_selectedCharacterIndex);
    }

    private void LoadCharacterData()
    {
        if (Managers.Data.Characters != null && Managers.Data.Characters.Count > 0)
        {
            _characters = new _CharacterData[Managers.Data.Characters.Count];
            int index = 0;
            foreach (var character in Managers.Data.Characters.Values)
            {
                _characters[index] = character;
                index++;
            }
        }
        else
        {
            _characters = new _CharacterData[6];
        }
    }

    private void SetupCharacterIcons()
    {
        for (int i = 0; i < Util.GetEnumSize<CharacterIcons>(); i++)
        {
            if (i < _characters.Length && _characters[i] != null)
            {
                Transform iconTransform = Get<Transform>(i);
                if (iconTransform != null)
                {
                    Image iconImage = iconTransform.GetComponent<Image>();
                    if (iconImage != null)
                    {
                        Sprite characterIcon = /*GetCharacter(_characters[i].NameEnum);
                        //Sprite characterSprite =*/ Managers.Resource.LoadSprite($"Characters/Profiles/{_characters[i].NameEnum}");

                        if (characterIcon != null)
                        {
                            iconImage.sprite = characterIcon;
                        }
                    }
                }
            }
        }
    }

    private void SetupUIEvents()
    {
        for (int i = 0; i < Util.GetEnumSize<CharacterIcons>(); i++)
        {
            int index = i;
            Transform iconTransform = Get<Transform>(index);
            if (iconTransform != null)
            {
                AddUIEvent(iconTransform.gameObject, (PointerEventData e) => OnCharacterIconClick(index));
            }
        }
    }

    private void OnCharacterIconClick(int characterIndex)
    {
        if (characterIndex >= 0 && characterIndex < _characters.Length)
        {
            SelectCharacter(characterIndex);
        }
    }

    private void SelectCharacter(int index)
    {
        if (index < 0 || index >= _characters.Length)
            return;

        _selectedCharacterIndex = index;
        UpdateSelectionFrame();
        UpdateCharacterInfo();
        UpdateCharacterImage();
    }

    private void OnSelectButtonClick()
    {
        ConfirmSelection();
        //튜토리얼
        Managers.UI.CloseSceneUI();
        Managers.UI.ShowSceneUI<UI_Home>();
        Managers.UI.ShowPopupUI<UI_TutorialPopup>();
    }

    private void UpdateSelectionFrame()
    {
        GameObject selectFrame = GetObject((int)GameObjects.SelectFrame);
        if (selectFrame != null)
        {
            RectTransform selectFrameRect = selectFrame.GetComponent<RectTransform>();
            int iconIndex = (int)CharacterIcons.CharacterIcon_0 + _selectedCharacterIndex;
            Transform selectedIconTransform = Get<Transform>(iconIndex);

            if (selectFrameRect != null && selectedIconTransform != null)
            {
                RectTransform iconRect = selectedIconTransform.GetComponent<RectTransform>();

                // 부모를 아이콘으로 변경
                selectFrameRect.SetParent(iconRect, false);
                selectFrameRect.localPosition = Vector3.zero;
                selectFrameRect.sizeDelta = iconRect.sizeDelta;

                selectFrame.SetActive(true);
            }
        }
    }


    private void UpdateCharacterInfo()
    {
        if (_characters[_selectedCharacterIndex] != null)
        {
            GetText((int)Texts.NameText).text = _characters[_selectedCharacterIndex].NameKR;
            GetText((int)Texts.TypeText).text = $"속성: {_characters[_selectedCharacterIndex].ConceptKR}";
            GetText((int)Texts.InfoText).text = _characters[_selectedCharacterIndex].Info;
        }
    }

    private void UpdateCharacterImage()
    {
        if (_characters[_selectedCharacterIndex] != null)
        {
            //Sprite characterSprite = GetCharacter($"School/{_characters[_selectedCharacterIndex].Name}");
            Sprite characterSprite = GetCharacter(_characters[_selectedCharacterIndex].NameEnum);
            GetImage((int)Images.CharacterImage).sprite = characterSprite;

        }
    }


    private void Update()
    {
        HandleKeyboardInput();
    }

    private void HandleKeyboardInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            int newIndex = _selectedCharacterIndex - 1;
            if (newIndex < 0)
                newIndex = _characters.Length - 1;
            SelectCharacter(newIndex);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            int newIndex = _selectedCharacterIndex + 1;
            if (newIndex >= _characters.Length)
                newIndex = 0;
            SelectCharacter(newIndex);
        }
    }

    public void ConfirmSelection()
    {
        if (_characters[_selectedCharacterIndex] != null)
        {
            Managers.Game.MainCharacter = _characters[_selectedCharacterIndex];
            Debug.Log($"캐릭터 선택 완료: {_characters[_selectedCharacterIndex].Name}");
            
            // 선택한 캐릭터의 스토리 데이터 로드
            Managers.Story.LoadCharacterStory(_characters[_selectedCharacterIndex].Name);
        }
    }
}
