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
        BlockPanel,


        //패널
        UI_Home,
        SubUI_Stat,
        SubUI_Schedule,

    }

    private List<TutorialData> _steps = new List<TutorialData>();
    private int _index = 0;
    private readonly List<GameObject> _panels = new List<GameObject>(3);
    private int _activePanelIndex = -1;
	private GameObject _home;
	private GameObject _stat;
	private GameObject _sched;

    public System.Action<TutorialData> OnStepShown; // 외부에서 관련 UI 올리고 싶을 때 연결

    public override bool Init()
    {
        if (base.Init() == false)
            return false;
        
		Bind<GameObject>(typeof(Objects));

		// 바인딩된 객체로 필드 초기화
		_home = GetObject((int)Objects.UI_Home);
		_stat = GetObject((int)Objects.SubUI_Stat);
		_sched = GetObject((int)Objects.SubUI_Schedule);

        AddUIEvent(GetObject((int)Objects.BlockPanel), (PointerEventData e) => { Next(); });

        CachePanels();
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

        // UI 속성에 맞춰 내부 3개 패널 중 해당 패널만 활성화
        ShowRelatedUI(step.UI);
        
        // 외부 훅이 필요하면 유지
        OnStepShown?.Invoke(step);
    }

    private void CachePanels()
    {
		_panels.Clear();
		// 바깥 필드로 유지한 패널을 순서대로 캐싱
		if (_home != null) _panels.Add(_home);
		if (_stat != null) _panels.Add(_stat);
		if (_sched != null) _panels.Add(_sched);

        SetActivePanel(0);
    }

    private void ShowRelatedUI(string uiSpec)
    {
        // 1) 정확히 일치하는 패널 이름을 우선 검색
        string token = ExtractUiToken(uiSpec);
        int byName = FindPanelIndexByName(token);
        if (byName >= 0)
        {
            SetActivePanel(byName);
            return;
        }

        // 2) 이름 일치가 없으면 기존 키워드 매핑 사용
        int fallback = MapUiToPanelIndex(uiSpec);
        SetActivePanel(fallback);
    }

    private string ExtractUiToken(string uiSpec)
    {
        if (string.IsNullOrEmpty(uiSpec)) return string.Empty;
        string s = uiSpec.Trim();
        int colon = s.IndexOf(':');
        if (colon >= 0 && colon < s.Length - 1)
            s = s.Substring(colon + 1);
        return s.Trim();
    }

    private int FindPanelIndexByName(string nameToken)
    {
        if (string.IsNullOrEmpty(nameToken) || _panels == null) return -1;
        for (int i = 0; i < _panels.Count; i++)
        {
            var go = _panels[i];
            if (go == null) continue;
            if (string.Equals(go.name, nameToken, System.StringComparison.OrdinalIgnoreCase))
                return i;
        }
        return -1;
    }

    private int MapUiToPanelIndex(string uiSpec)
    {
        if (string.IsNullOrEmpty(uiSpec)) return 0;
        string s = uiSpec;
        int colon = s.IndexOf(':');
        if (colon >= 0 && colon < s.Length - 1)
            s = s.Substring(colon + 1);

        s = s.ToLowerInvariant();
        if (s.Contains("home")) return 0;
        if (s.Contains("stat")) return 1;
        if (s.Contains("schedule")) return 2;
        return 0;
    }

    private void SetActivePanel(int index)
    {
        if (_panels == null || _panels.Count == 0) return;
        if (index < 0 || index >= _panels.Count) return;
        if (_activePanelIndex == index) return; // 이미 활성화된 패널이면 패스

        // 모두 비활성화 후 대상만 활성화
        for (int i = 0; i < _panels.Count; i++)
        {
            if (_panels[i] == null) continue;
            _panels[i].SetActive(false);
        }
        _panels[index]?.SetActive(true);
        _activePanelIndex = index;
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
