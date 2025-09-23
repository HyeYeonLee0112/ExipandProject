using UnityEngine;
using System;
using System.Collections.Generic;

public class StoryManager
{
    // 대화 시스템 변수
    public int startID = 1001;
    public int curID;
    private int _lastID;
    //public bool didBranchStart;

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
            if (Managers.Data.Stories != null &&
                Managers.Data.Stories.TryGetValue(curID, out var dlg))
                return dlg;

            Debug.LogWarning($"대화 데이터[{curID}] 없음 → 기본 1001 시도");
            curID = 1001;

            if (Managers.Data.Stories != null &&
                Managers.Data.Stories.TryGetValue(curID, out var fallback))
                return fallback;

            Debug.LogWarning("[StoryManager] 기본 1001도 없음. 스토리 데이터/키 확인 필요");
            return null;
        }
    }

    //private bool hasBranched
    //{
    //    get { return (!string.IsNullOrEmpty(Line.Effect)); }
    //}

    //private bool isBranch = false;
    bool didSuccess;

    private bool didStoryEnd
    {
        get { return (Managers.Data.Stories.ContainsKey(curID) == false); }
    }

    // 스토리가 끝나면 false 반환
    public bool NextLine()
    {
        //didBranchStart = false; // 분기 스토리 시작했는지 체크(나중에 UI에서 사용할 예정...)

        // 분기가 발생하지 않은 경우
        //if (hasBranched == false)
        
            ++curID;
            if (didStoryEnd == true)
            {
                //// 분기 스토리 끝
                //if (isBranch == true)
                //{
                //    isBranch = false; // 분기 종료
                //    curID = lastID + 1;
                //}

                {
                    Debug.LogWarning($"스토리 끝 : {curID}");
                    return false;
                }
            }
        
        // 분기 발생한 경우
        //else
        //{
        //    lastID = curID;
        //    //BranchEffect();
        //    ++curID;
        //    Debug.LogWarning($"분기 발생 : {lastID}");
        //    //isBranch = true; // 분기 시작
        //    //didBranchStart = true; // 분기 시작했으므로 UI에서 분기 선택지 표시하도록 신호 보내기
        //}

        return true;
    }
}