using UnityEngine;
using System;
using System.Collections.Generic;

public class StoryManager
{
    // 대화 시스템 변수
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
        curID = startID;
        Debug.Log($"[StoryManager] 초기화 완료 - 시작 ID: {startID}");
    }

    // 현재 대화 라인 프로퍼티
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
                Debug.LogWarning($"대화 데이터[{curID}]를 찾을 수 없어 기본 대화[1001]로 이동 \n {e}");
                curID = 1001;
                return Managers.Data.Stories[curID];
            }
        }
    }

    private bool hasBranched
    {
        get { return (!string.IsNullOrEmpty(Line.Effect)); }
    }

    private bool isBranch = false;
    bool didSuccess;

    private bool didStoryEnd
    {
        get { return (Managers.Data.Stories.ContainsKey(curID) == false); }
    }

    // 스토리가 끝나면 false 반환
    public bool NextLine()
    {
        didBranchStart = false; // 분기 스토리 시작했는지 체크(나중에 UI에서 사용할 예정...)

        // 분기가 발생하지 않은 경우
        if (hasBranched == false)
        {
            ++curID;
            if (didStoryEnd == true)
            {
                // 분기 스토리 끝
                if (isBranch == true)
                {
                    isBranch = false; // 분기 종료
                    curID = lastID + 1;
                }
                // 일반 스토리 끝
                else
                {
                    Debug.LogWarning($"스토리 끝 : {curID}");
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
            isBranch = true; // 분기 시작
            didBranchStart = true; // 분기 시작했으므로 UI에서 분기 선택지 표시하도록 신호 보내기
        }

        return true;
    }

    private void BranchEffect()
    {
        Debug.Log($"[StoryManager] 분기 효과 발생 - Effect: {Line.Effect}");

        // TODO: 분기 효과 구현
    }
}