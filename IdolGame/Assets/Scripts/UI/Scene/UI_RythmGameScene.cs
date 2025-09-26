using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;
using TMPro;

public class UI_RythmGameScene : UI_Scene
{
    #region
    enum Texts
    {
        JudgeText,
        ComboText,

    }

    enum Btns
    {
        Button,
        
    }
#endregion

    //1변수: 콤보타입(퍼펙, 미스)
    //2변수: 누적 콤보 개수(퍼펙 * 24)
    public static Action<int, int> UpdateScoreAction; 

    public override bool Init()
    {
        //매핑
        Bind<Button>(typeof(Btns));
        Bind<TextMeshProUGUI>(typeof(Texts));

        AddUIEvent(GetButton((int)Btns.Button).gameObject, SkipButtonFunc);

        Reset();

        //점수 UI 갱신 이벤트 구독
        UpdateScoreAction -= UpdateScore;
        UpdateScoreAction += UpdateScore;

        return true;
    }

    void SkipButtonFunc(PointerEventData e)
    {
        //Debug.Log("SkipButtonFunc-------------------");

        GameScene.QuitAction();

/*        if (GameScene.QuitAction != null)
        {
            GameScene.QuitAction();
            Debug.Log("QuitAction 우우우ㅜ우우우ㅜ");

        }
        else
            Debug.Log("QuitAction 없대");*/
    }

    private void Reset()
    {
        GetText((int)Texts.JudgeText).gameObject.SetActive(false);
        GetText((int)Texts.ComboText).gameObject.SetActive(false);
    }

    void UpdateScore(int comboType, int stack)
    {

        GetText((int)Texts.JudgeText).gameObject.SetActive(true);
        GetText((int)Texts.ComboText).gameObject.SetActive(true);

        GetText((int)Texts.ComboText).text = $"{stack}";
        GetText((int)Texts.JudgeText).text = $"{(Define.ComboType) comboType}";
    }

    private void OnDestroy()
    {
        // UI가 파괴될 때 이벤트 구독 해제
        UpdateScoreAction -= UpdateScore;
    }
}
