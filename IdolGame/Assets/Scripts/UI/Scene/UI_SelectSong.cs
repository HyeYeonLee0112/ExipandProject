using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UI_SelectSong : UI_Scene
{
    #region
    enum Texts
    {
        Song1_Text,
        Song2_Text,
        Song3_Text,
    }
    
    enum Btns
    {
        Song1,
        Song2,
        Song3,
    }

    #endregion

    List<int> selectedSongs = new List<int>();

    public override bool Init()
    {
        Bind<TextMeshProUGUI>(typeof(Texts));
        Bind<Button>(typeof(Btns));

        //경연곡 3개 뽑기
        RandomSong();
        
        Reset();

        return true;


    }

    void RandomSong()
    {
        //경연곡 랜덤 추첨 (3~1개, 중복 없음)
        List<int> availableSongs = new List<int>(Managers.Game.PlayableSong);

        int maxSelection = Mathf.Min(3, availableSongs.Count);

        for (int i = 0; i < maxSelection; i++)
        {
            int randomIndex = Random.Range(0, availableSongs.Count);
            int selectedSongId = availableSongs[randomIndex];

            selectedSongs.Add(selectedSongId);
            availableSongs.RemoveAt(randomIndex); // 선택된 곡 제거하여 중복 방지
        }

        Debug.Log($"선택된 경연곡 수: {selectedSongs.Count}, 곡 ID: [{string.Join(", ", selectedSongs)}]");

    }

    private void SelectSong(int num)
    {
        Managers.Game.SongID = num;
        Managers.Game.PlayableSong.Remove(num);

        Managers.Game.RoutineExcute();
        Debug.Log($"{(Define.Songs)num} 골랐다.");

    }

    private void Reset()
    {
        for (int i = 0; i < 3; i++)
        {
            int id = i; //변수 캡쳐

            //곡선택지가 2개 이하인 경우 선택지 줄이기
            if (i >= selectedSongs.Count)
            {
                GetButton(i).gameObject.SetActive(false);
                continue;
            }

            //경연곡 이름 넣기
            GetText(i).text = $"{(Define.Songs)selectedSongs[i]}";

            //버튼 기능 달기
            AddUIEvent(GetButton(id).gameObject, 
                (PointerEventData e) => { SelectSong(selectedSongs[id]); });


        }
    }
}
