using TMPro;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.UI;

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

    public override bool Init()
    {
        Debug.Log("[UI_StoryScene] 초기화 시작");

        Bind<TextMeshProUGUI>(typeof(Texts));
        Bind<GameObject>(typeof(GameObjects));
        Bind<Button>(typeof(Btns));

        AddUIEvent(GetObject((int)GameObjects.BlockPanel), OnClickBlockPanel);
        AddUIEvent(GetButton((int)Btns.SkipButton).gameObject, OnClickSkip);

        // 데이터 로딩 완료 후 스토리 표시
        StartCoroutine(WaitForDataAndShowStory());

        return true;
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
            //Debug.Log($"[UI_StoryScene] 대화 표시: {currentDialogue.Dialogue}");
        }
        else
        {
            Debug.LogWarning("[UI_StoryScene] 현재 대화가 null입니다!");
            // 기본 텍스트 설정
            GetText((int)Texts.NameText).text = "";
            GetText((int)Texts.DialogueText).text = "대화를 불러올 수 없습니다.";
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
            Managers.Game.RoutineExcute();
        }
    }

    public void OnClickSkip(PointerEventData e)
    {
        Managers.Game.RoutineExcute();
    }
}