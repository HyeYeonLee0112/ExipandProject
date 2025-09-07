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

        AddUIEvent(GetButton((int)Btns.Button).gameObject, ExecuteButtonFunc);

        Reset();

        //점수 UI 갱신 이벤트 구독
        UpdateScoreAction -= UpdateScore;
        UpdateScoreAction += UpdateScore;

        return true;
    }

    void ExecuteButtonFunc(PointerEventData e)
    {
        RythmGameScene.QuitAction.Invoke();

    }

    private void Reset()
    {
        GetText((int)Texts.JudgeText).gameObject.SetActive(false);
        GetText((int)Texts.ComboText).gameObject.SetActive(false);
    }

    void UpdateScore(int comboType, int stack)
    {
/*        // UI가 파괴되었거나 텍스트 컴포넌트가 null인 경우 무시
        if (this == null || GetText((int)Texts.JudgeText) == null || GetText((int)Texts.ComboText) == null)
        {
            return;
        }*/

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
