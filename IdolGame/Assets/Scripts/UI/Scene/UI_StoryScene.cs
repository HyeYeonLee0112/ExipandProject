using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// 스토리 데이터 클래스 추가
[System.Serializable]
public class StoryData
{
    public int ID;
    public string characterStr;
    public string background;
    public string branchID;
    public string kor;
}

[System.Serializable]
public class StoryDataList
{
    public List<StoryData> data;
}

public class UI_StoryScene : UI_Scene
{

    enum GameObjects
    {
        BlockPanel,
        CharacterImage_R,
        CharacterImage_L,
        DialoguePanel,
        NamePanel,

    }

    enum Btns {
        LogButton,
        SaveButton,
        SkipButton,
        SettingButton,
        AutoButton,
    }

    enum Texts
    {
        DialogueText, // DialoguePanel/Text (TMP)
        NameText,     // NamePanel/Text (TMP)
    }

    List<StoryData> storyList = new List<StoryData>();
    int storyIndex = 0;

    public override bool Init()
    {
        Bind<TextMeshProUGUI>(typeof(Texts));
        Bind<GameObject>(typeof(GameObjects));
        Bind<Button>(typeof(Btns));

        AddUIEvent(GetObject((int)GameObjects.BlockPanel), OnClickBlockPanel);
        AddUIEvent(GetButton((int)Btns.SkipButton).gameObject, OnClickSkip);
        
        /// <이혜연>
        /// 로드 기능 관련 스크립트
        /// DataManagers.cs
        /// StoryManager.cs
        /// StoryData.cs
        /// StoryData.json
        /// BranchData.cs //분기점 판단 관련 데이터
        LoadStoryData();
        Reset();

        return true;
    }

    void LoadStoryData()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>("2Data/Json/StoryData");
        if (jsonFile != null)
        {
            StoryDataList loaded = JsonUtility.FromJson<StoryDataList>(jsonFile.text);
            storyList = loaded.data;
        }
        else
        {
            Debug.LogError("StoryData.json 파일을 찾을 수 없습니다!");
        }
    }

    void ShowStory(StoryData data)
    {
        GetText((int)Texts.NameText).text = data.characterStr;
        GetText((int)Texts.DialogueText).text = data.kor;
        // 캐릭터 이미지, 배경 등은 필요에 따라 추가
    }

    void OnClickBlockPanel(PointerEventData e)
    {
        storyIndex++;
        if (storyIndex < storyList.Count)
        {
            ShowStory(storyList[storyIndex]);
        }
        else
        {
            Debug.Log("스토리 끝!");
            
            //루틴 진행
            Managers.Game.RoutineExcute();

        }
    }

    private void Reset()
    {
        storyIndex = 0;
        if (storyList.Count > 0)
        {
            ShowStory(storyList[0]);
        }
    }


    // 스킵 버튼용: 다음 루틴 강제 진행
    public void OnClickSkip(PointerEventData e)
    {
        Managers.Game.RoutineExcute();
    }
}
