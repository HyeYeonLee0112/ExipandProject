using UnityEngine;
using System;
using System.Collections.Generic;

public class StoryManager
{
    const int first = 1001;
    public int startID = first;
    public int curID = first;
    //Init없이 초기값으로 세팅함.
    //public int curID;
    private int _lastID;

    private int lastID
    {
        get { return _lastID; }
        set { _lastID = value; }
    }

    /* Init함수의 기능을 초기값 할당으로 대체함
     * public void Init()
        {
            curID = startID;
            Debug.Log($"[StoryManager] 초기화 완료 - 시작 ID: {startID}");
        }*/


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

    bool didSuccess;

    private bool didStoryEnd
    {
        get { return (Managers.Data.Stories.ContainsKey(curID) == false); }
    }

    // 스토리가 끝나면 false 반환
    public bool NextLine()
    {
        ++curID;
        if (didStoryEnd == true)
        {
            Debug.LogWarning($"스토리 끝 : {curID}");
            return false;
        }

        return true;

    }

	// 이전 대사로 이동, 이동 성공 시 true
	public bool PrevLine()
	{
		if (curID <= startID)
		{
			Debug.Log("첫 대사입니다. 더 뒤로 갈 수 없습니다.");
			return false;
		}

		--curID;
		if (Managers.Data.Stories.ContainsKey(curID) == false)
		{
			// 비정상 ID라면 다시 앞으로 복원
			++curID;
			return false;
		}
		return true;
	}
}
