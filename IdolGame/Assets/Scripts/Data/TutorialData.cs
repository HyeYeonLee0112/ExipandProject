using System;
using System.Collections.Generic;

[Serializable]
public class TutorialData
{
	public int ID;       // 고유 ID
	public string Text;  // 안내 문구
	public string UI;    // 보여줄 UI 식별자 (예: UI_Home, UI_TutorialPopup)
}

[Serializable]
public class TutorialDataLoader : ILoader<int, TutorialData>
{
	public List<TutorialData> data;

	public Dictionary<int, TutorialData> MakeDict()
	{
		Dictionary<int, TutorialData> dict = new Dictionary<int, TutorialData>();
		if (data == null || data.Count == 0)
			return dict;

		foreach (var entry in data)
		{
			if (entry == null) continue;
			int id = entry.ID;
			if (dict.ContainsKey(id))
				UnityEngine.Debug.LogWarning($"[TutorialDataLoader] 중복 ID: {id} - 마지막으로 덮어씁니다.");
			dict[id] = entry;
		}
		return dict;
	}
}


