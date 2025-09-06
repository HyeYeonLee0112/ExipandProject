using UnityEngine;
using System;
using System.Collections.Generic;

public class StoryManager
{
    // 스토리 데이터 관련
    private List<StoryData> storyList = new List<StoryData>();
    private int storyIndex = 0;

    // 분기 시스템 관련
    public int startID = 1001;
    public int curID;
    private int _lastID;
    public bool didBranchStart;

    private int lastID
    {
        get { return _lastID; }
        set { _lastID = value; }
    }

    public void Init()
    {
        //Debug.Log("[StoryManager] 초기화 시작");
        curID = startID;
        LoadStoryData();
        Reset();
        //Debug.Log($"[StoryManager] 초기화 완료 - 스토리 개수: {storyList.Count}");
    }

    void LoadStoryData()
    {
        //Debug.Log("[StoryManager] 스토리 데이터 로딩 시작");
        TextAsset jsonFile = Managers.Resource.Load<TextAsset>("2Data/Json/StoryData");
        if (jsonFile != null)
        {
            Debug.Log($"[StoryManager] JSON 파일 로드 성공: {jsonFile.text.Length} 문자");
            StoryDataList loaded = JsonUtility.FromJson<StoryDataList>(jsonFile.text);
            storyList = loaded.data;
            Debug.Log($"[StoryManager] 스토리 데이터 로드 완료: {storyList.Count}개");

            //if (storyList.Count > 0)
            //{
            //    Debug.Log($"[StoryManager] 첫 번째 스토리: {storyList[0].kor}");
            //}
        }
        else
        {
            Debug.LogError("[StoryManager] StoryData.json 파일을 찾을 수 없습니다!");
        }
    }

    public StoryData GetCurrentStory()
    {
        //Debug.Log($"[StoryManager] GetCurrentStory 호출 - storyIndex: {storyIndex}, storyList.Count: {storyList.Count}");

        if (storyList == null || storyList.Count == 0)
        {
            Debug.LogError("[StoryManager] storyList가 비어있습니다!");
            return null;
        }

        if (storyIndex < storyList.Count)
        {
            StoryData story = storyList[storyIndex];
            //Debug.Log($"[StoryManager] 현재 스토리: {story.kor}");
            return story;
        }
        Debug.LogWarning($"[StoryManager] 스토리 인덱스가 범위를 벗어남 - storyIndex: {storyIndex}, storyList.Count: {storyList.Count}");
        return null;
    }

    public bool NextStory()
    {
        storyIndex++;
        //Debug.Log($"[StoryManager] NextStory - 새로운 인덱스: {storyIndex}");
        return storyIndex < storyList.Count;
    }

    public void Reset()
    {
        storyIndex = 0;
        //Debug.Log($"[StoryManager] 스토리 인덱스 리셋 - storyIndex: {storyIndex}");
    }

    // 기존 분기 시스템 메서드들
    public DialogueData Line
    {
        get
        {
            try
            {
                return Managers.Data.Stories[curID];
            }
            catch (Exception e)
            {
                Debug.LogWarning($"대화 데이터[{curID}]를 찾을 수 없어 임시 대화[1001]로 이동 \n {e}");
                curID = 1001;
                return Managers.Data.Stories[curID];
            }
        }
    }

    private bool hasBranched
    {
        get { return (Line.branchID != 0); }
    }

    private bool isBranch = false;
    bool didSuccess;

    private bool didStoryEnd
    {
        get { return (Managers.Data.Stories.ContainsKey(curID) == false); }
    }

    // 스토리의 마지막까지 가면 false 반환
    public bool NextLine()
    {
        didBranchStart = false; // 분기 스토리 시작한건지 체크(지우지 마라 ㄹㅇ...)

        // 분기가 안갈리는 경우
        if (hasBranched == false)
        {
            ++curID;
            if (didStoryEnd == true)
            {
                // 분기 스토리 종료
                if (isBranch == true)
                {
                    isBranch = false; // 브랜치 탈출
                    curID = lastID + 1;
                }
                // 일반 스토리 종료
                else
                {
                    Debug.LogWarning($"스토리 종료 : {curID}");
                    return false;
                }
            }
        }
        // 분기 발생한 경우
        else
        {
            lastID = curID;
            BranchEffect();
            ++curID;
            Debug.LogWarning($"분기 발생 : {lastID}");
            isBranch = true; // 브랜치 진입
            didBranchStart = true; // 브랜치 진입했으니까 판정 UI띄우라고 조건 변경해준거임
        }

        return true;
    }

    private void BranchEffect()
    {
        Debug.Log($"[StoryManager] 분기 효과 발생 - branchID: {Line.branchID}");

        /*        int statID = Managers.Data.Branches[Line.branchID].standardStat;
                float statValue = Managers.Game.stats[statID];
                didSuccess = (statValue >= Managers.Data.Branches[Line.branchID].standard);
                EffectData effect;

                if (didSuccess == true)
                {
                    Debug.Log($"{Managers.Game.stats[statID]} 성공: {statValue} >= {Managers.Data.Branches[Line.branchID].standard}");

                    effect =  Managers.Data.Branches[Line.branchID].trueEffect;

                }
                else
                {
                    Debug.Log($"{Managers.Game.stats[statID]} 실패: {statValue} < {Managers.Data.Branches[Line.branchID].standard}");

                    effect =  Managers.Data.Branches[Line.branchID].falseEffect;

                }

                applyEffect(effect);*/

    }

    /*    private void applyEffect(EffectData effect)
        {
            curID = effect.nextDialogue;
            startID = effect.nextStory;
            Debug.Log($"{startID}: {effect.nextStory}");
            int stat1= effect.stat1;

            UI_BranchNotice.SetInfo(stat1, Managers.Game.stats[stat1], effect.effect1, didSuccess);

            if (stat1 <= (int)Define.stat.yeoksahak)
            {
                Managers.Game.stats[stat1] += effect.effect1;
            }


        }*/



}

// 데이터 클래스들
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