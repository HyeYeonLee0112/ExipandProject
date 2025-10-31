using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_TutorialPopup : UI_Popup
{
    enum Objects{
        Text,
        BlockPanel
    }

    private List<TutorialData> _steps = new List<TutorialData>();
    private int _index = 0;

    public System.Action<TutorialData> OnStepShown; // 외부에서 관련 UI 올리고 싶을 때 연결

    public override bool Init()
    {
        if (base.Init() == false)
            return false;

        Bind<TextMeshProUGUI>(typeof(Objects));
        Bind<GameObject>(typeof(Objects));

        // 블록 패널 클릭 시 다음 단계로 이동
        var blockPanel = GetObject((int)Objects.BlockPanel);
        if (blockPanel != null)
            AddUIEvent(blockPanel, (PointerEventData e) => { Next(); });

        LoadSteps();
        ShowCurrent();

        return true;
    }

    private void LoadSteps()
    {
        _steps.Clear();

        // DataManager에서 튜토리얼 데이터 로드 (ID 오름차순)
        if (Managers.Data != null && Managers.Data.Tutorials != null && Managers.Data.Tutorials.Count > 0)
        {
            _steps = Managers.Data.Tutorials
                .OrderBy(kv => kv.Key)
                .Select(kv => kv.Value)
                .ToList();
        }

        _index = 0;
    }

    private void ShowCurrent()
    {
        if (_steps == null || _steps.Count == 0)
        {
            var txt = GetText((int)Objects.Text);
            if (txt != null)
                txt.text = "튜토리얼 데이터가 없습니다.";
            return;
        }

        if (_index < 0) _index = 0;
        if (_index >= _steps.Count) _index = _steps.Count - 1;

        TutorialData step = _steps[_index];

        // 텍스트 표시
        var text = GetText((int)Objects.Text);
        if (text != null)
            text.text = step.Text;

        // 관련 UI가 있으면 외부 콜백으로 전달(씬 전환/팝업 표시는 외부에서 결정)
        OnStepShown?.Invoke(step);
    }

    public void Next()
    {
        if (_steps == null || _steps.Count == 0)
            return;

        if (_index < _steps.Count - 1)
        {
            _index++;
            ShowCurrent();
        }
        else
        {
            // 마지막 단계면 튜토리얼 종료
            Managers.UI.ClosePopupUI();
            Managers.UI.CloseSceneUI();
            Managers.UI.ShowSceneUI<UI_Home>();
        }
    }

    public void Prev()
    {
        if (_steps == null || _steps.Count == 0)
            return;

        if (_index > 0)
        {
            _index--;
            ShowCurrent();
        }
    }

    public void SetStepById(int id)
    {
        if (_steps == null || _steps.Count == 0)
            return;

        int idx = _steps.FindIndex(s => s.ID == id);
        if (idx >= 0)
        {
            _index = idx;
            ShowCurrent();
        }
    }

    // 외부에서 "튜토리얼 보기"를 눌렀을 때 처음부터 다시 수행
    public void Restart()
    {
        LoadSteps();
        ShowCurrent();
    }
}
