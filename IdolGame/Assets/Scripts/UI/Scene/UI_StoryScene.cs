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
        // DataManager가 초기화될 때까지 대기
        while (Managers.Data.Start == null)
        {
            yield return null;
        }

        //Debug.Log("[UI_StoryScene] 데이터 로딩 완료, 스토리 표시 시작");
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

        StoryData currentStory = Managers.Story.GetCurrentStory();
        if (currentStory != null)
        {
            GetText((int)Texts.NameText).text = currentStory.characterStr;
            GetText((int)Texts.DialogueText).text = currentStory.kor;
            //Debug.Log($"[UI_StoryScene] 스토리 표시: {currentStory.kor}");
        }
        else
        {
            Debug.LogWarning("[UI_StoryScene] 현재 스토리가 null입니다!");
            // 기본 텍스트 설정
            GetText((int)Texts.NameText).text = "";
            GetText((int)Texts.DialogueText).text = "스토리를 불러올 수 없습니다.";
        }
    }

    void OnClickBlockPanel(PointerEventData e)
    {
        //Debug.Log("[UI_StoryScene] 블록 패널 클릭");
        if (Managers.Story.NextStory())
        {
            ShowCurrentStory();
        }
        else
        {
            Debug.Log("스토리 끝!");
            Managers.Game.RoutineExcute();
        }
    }

    public void OnClickSkip(PointerEventData e)
    {
        Managers.Game.RoutineExcute();
    }
}