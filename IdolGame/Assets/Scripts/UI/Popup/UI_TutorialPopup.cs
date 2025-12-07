using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_TutorialPopup : UI_Popup
{
    enum Objects{
        BlockPanel,

        //패널
        Home,
        Schedule,
        Stat,
        Game

    }

    private List<TutorialData> _steps = new List<TutorialData>();
    private int _index = 0;
    private readonly List<GameObject> _panels = new List<GameObject>(3);
    private int _activePanelIndex = -1;


	private GameObject _home;
	private GameObject _stat;
	private GameObject _sched;
	private GameObject _game;
        

    public override bool Init()
    {
        if (base.Init() == false)
            return false;
        
		Bind<GameObject>(typeof(Objects), true);
/*        GetObject((int)Objects.PlayerImage).GetComponent<Image>().sprite
        = GetCharacter(Managers.Game.MainCharacter.NameEnum);*/


        // 바인딩된 객체로 필드 초기화
        _home = GetObject((int)Objects.Home);
		_stat = GetObject((int)Objects.Stat);
		_sched = GetObject((int)Objects.Schedule);
        _game = GetObject((int)Objects.Game);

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

        // UI 속성에 맞춰 해당 패널만 활성화 (먼저 패널 전환)
        ShowRelatedUI(step.UI);
        
        // 현재 활성화된 패널의 Text 컴포넌트를 찾아서 텍스트 설정
        SetTextToActivePanel(step.Text);
    }
    
    private void SetTextToActivePanel(string textContent)
    {
        // 현재 활성화된 패널 찾기
        GameObject activePanel = null;
        
        // _activePanelIndex가 -1이면 Game 패널
        if (_activePanelIndex == -1)
        {
            activePanel = _game;
        }
        // _activePanelIndex가 유효하면 _panels에서 가져오기
        else if (_activePanelIndex >= 0 && _activePanelIndex < _panels.Count)
        {
            activePanel = _panels[_activePanelIndex];
        }
        // _activePanelIndex가 유효하지 않으면 활성화된 패널 찾기
        else
        {
            // _panels에서 활성화된 패널 찾기
            foreach (var panel in _panels)
            {
                if (panel != null && panel.activeSelf)
                {
                    activePanel = panel;
                    break;
                }
            }
            
            // _panels에서 찾지 못했으면 Game 패널 확인
            if (activePanel == null && _game != null && _game.activeSelf)
            {
                activePanel = _game;
            }
        }
        
        // 활성화된 패널에서 Text 컴포넌트 찾기 (재귀적으로 2단계 깊이까지 검색)
        if (activePanel != null)
        {
            TextMeshProUGUI textComponent = Util.FindChild<TextMeshProUGUI>(activePanel, "Text", true);
            if (textComponent != null)
            {
                textComponent.text = textContent;
            }
            else
            {
                Debug.LogWarning($"[UI_TutorialPopup] 패널 '{activePanel.name}'에서 'Text' 컴포넌트를 찾을 수 없습니다.");
            }
        }
        else
        {
            Debug.LogWarning("[UI_TutorialPopup] 활성화된 패널을 찾을 수 없습니다.");
        }
    }

    private void CachePanels()
    {
		_panels.Clear();
		// 바깥 필드로 유지한 패널을 순서대로 캐싱
		if (_home != null) _panels.Add(_home);
		if (_stat != null) _panels.Add(_stat);
		if (_sched != null) _panels.Add(_sched);
		// Game 패널은 _panels에 포함하지 않음 (별도 처리)

        // 초기 패널 활성화 (패널이 있을 때만)
        if (_panels.Count > 0)
        {
            SetActivePanel(0);
        }
    }

	private void ShowRelatedUI(string uiSpec)
    {
		// 비어 있으면 아무것도 하지 않음
		if (string.IsNullOrWhiteSpace(uiSpec)) return;
		
		// Game 패널 처리
		if (string.Equals(uiSpec, "Game", System.StringComparison.OrdinalIgnoreCase))
		{
			// 모든 패널 비활성화
			foreach (var panel in _panels)
			{
				if (panel != null) panel.SetActive(false);
			}
			// Game 패널 활성화
			if (_game != null)
			{
				_game.SetActive(true);
				_activePanelIndex = -1; // Game은 _panels에 없으므로 -1로 표시
			}
			return;
		}

		// 현재와 동일하면 전환하지 않음
		if (_activePanelIndex >= 0 && _activePanelIndex < _panels.Count)
		{
			var cur = _panels[_activePanelIndex];
			if (cur != null && string.Equals(cur.name, uiSpec, System.StringComparison.OrdinalIgnoreCase))
				return;
		}

		// Game 패널 비활성화
		if (_game != null) _game.SetActive(false);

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

        // Game 패널 비활성화
        if (_game != null) _game.SetActive(false);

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

            Managers.Game.HasCompletedOnboarding = true;
        }
    }

}
