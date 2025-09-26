using UnityEngine;
using System;
using System.Collections.Generic;

public class StoryManager
{
    //  ㅽ 蹂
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
        Debug.Log($"[StoryManager] 珥湲고 猷 -  ID: {startID}");
    }

    //   쇱 濡쇳
    public DialogueData Line
    {
        get
        {
            if (Managers.Data.Stories != null &&
                Managers.Data.Stories.TryGetValue(curID, out var dlg))
                return dlg;

            Debug.LogWarning($" 곗댄[{curID}]   湲곕낯 1001 ");
            curID = 1001;

            if (Managers.Data.Stories != null &&
                Managers.Data.Stories.TryGetValue(curID, out var fallback))
                return fallback;

            Debug.LogWarning("[StoryManager] 湲곕낯 1001 . ㅽ由 곗댄/  ");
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

    // ㅽ由ш 硫 false 諛
    public bool NextLine()
    {

        // 遺湲곌 諛吏  寃쎌
        //if (hasBranched == false)
        
            ++curID;
            if (didStoryEnd == true)
            {
                //// 遺湲 ㅽ由 
                //if (isBranch == true)
                //{
                //    isBranch = false; // 遺湲 醫猷
                //    curID = lastID + 1;
                //}

                {
                    Debug.LogWarning($"ㅽ由  : {curID}");
                    return false;
                }
        

        return true;
    }
}