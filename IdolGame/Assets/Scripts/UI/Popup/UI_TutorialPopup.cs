using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_TutorialPopup : UI_Popup
{
    enum Objects{
        Text,

        BlockPanel,
        PlayerImage,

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
        

    public override bool Init()
    {
        if (base.Init() == false)
            return false;
        
		Bind<GameObject>(typeof(Objects), true);
        GetObject((int)Objects.PlayerImage).GetComponent<Image>().sprite
            = GetCharacter($"School/{Managers.Game.Character.Name}");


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

        if (_index < 0) _index = 0;
        if (_index >= _steps.Count) _index = _steps.Count - 1;

        TutorialData step = _steps[_index];

        // 텍스트 표시
        GetObject((int)Objects.Text).GetComponent<TextMeshProUGUI>().text = step.Text;

        // UI 속성에 맞춰 내부 3개 패널 중 해당 패널만 활성화
        ShowRelatedUI(step.UI);
        
        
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
		// 비어 있으면 아무것도 하지 않음
		if (string.IsNullOrWhiteSpace(uiSpec)) return;
		// 현재와 동일하면 전환하지 않음
		if (_activePanelIndex >= 0 && _activePanelIndex < _panels.Count)
		{
			var cur = _panels[_activePanelIndex];
			if (cur != null && string.Equals(cur.name, uiSpec, System.StringComparison.OrdinalIgnoreCase))
				return;
		}

		// 이름과 일치하는 패널을 순회로 탐색하여 전환
		for (int i = 0; i < _panels.Count; i++)
		{
			var go = _panels[i];
			if (go == null) continue;
			if (string.Equals(go.name, uiSpec, System.StringComparison.OrdinalIgnoreCase))
			{
				SetActivePanel(i);
				return;
			}
		}
    }

	// 불필요한 파싱/검색 메서드는 제거하여 단순화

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

            Managers.Game.HasCompletedOnboarding = true;
        }
    }

    // 외부에서 "튜토리얼 보기"를 눌렀을 때 처음부터 다시 수행
    public void Restart()
    {
        LoadSteps();
        ShowCurrent();
    }
}
