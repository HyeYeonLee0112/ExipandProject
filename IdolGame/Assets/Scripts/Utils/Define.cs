using UnityEngine;

public class Define 
{
    public enum Scene
    {
        Unknown,
        GameScene,
    }

   public enum UIEvent
    {
        Click,
        Enter,
        Exit,

    }

    public enum Sound
    {
        Bgm,
        Effect,
        Max,  
    }

    public enum ComboType
    {
        Perfect ,
        Good,
        Bad,
        Miss,
    }
    public static int numsOfComboType = 4;

    //리듬게임 노래
    public enum Songs
    {
        내꺼야 = 1,
        슈퍼소닉,
        맘마미아,
        날바라바라봐,
        위아래,
        핑크베놈,
        필마이리듬,
        Max,


    }

    public enum Routine
    {
        Week1,
        Ranking,
        SelectSong,
        Week2,
        Story,
        Week3,
        RythmGame,
        CharacterSelect,
    }

    public enum Characters { 
        Choha = 1,
        Jian,
        Yeonwoo,
        Seungyeon,
        Chahyun,
        Heena,

        MC,
        RapM,
        VocalM,
        DanceM,

        YeSeul,
        GyeongHyeon,
        EunSeo,

    }

    public enum Concept {
        Fresh,    // 청량 틴크러쉬
        Mature,   // 성숙 우아
        Cute,     // 큐티 발랄
        Sexy,     // 섹시 카리스마
        Hiphop,   // 힙합 걸크러쉬
        Pure      // 청순 몽환
    }

    public enum StatType
    {
        Vocal,
        Dance,
        Rap,
        Expression,
        Visual,
        Personality,
        Max,
        None,
    }

    #region 텍스트
    public static string[] HomeButtonText = 
    {
        "스케쥴",
        "능력치",
        "SNS",
        $"Stage {Managers.Game.Stage}",
        $"{Managers.Game.Week}주 차",
    };

    public static readonly string[] StatText = {
        "보컬",
        "댄스",
        "랩",
        "표현력",
        "비주얼",
        "인성"
    };

    public static readonly string[] WeekText = {
        "월요일",
        "화요일",
        "수요일",
        "목요일",
        "금요일",
    };

    public static readonly string[] StartSceneText = {
        "시작",
        "로드",
        "설정",
        "종료",
    };

    #endregion

}
