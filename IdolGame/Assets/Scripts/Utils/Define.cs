using UnityEngine;

public class Define 
{
    public enum Scene
    {
        Unknown,
        GameScene,
        RythmGameScene,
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
        Perfect,
        Good,
        Miss,
    }

    public static string[] RythmGameSongs =
    {
        null,
        "내꺼야",
            
    };

    public enum Routine
    {
        Week1,
        Ranking,
        Week2,
        Story,
        Week3,
        RythmGame,
    }

    public enum Characters { 
        Choha,
        Jian,
        Yeonwoo,
        Seungyeon,
        Chahyun,
        Heena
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
    }

    #region 텍스트
    public const int TitlePopupID = 1001;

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
        "Idol Debut Diary",
        "100%",
        "100%",
        "100%",
        "인코딩이",
        "깨져서",
        "임시텍스트"
    };

    //public const int MAX_ENDING_COUNT = 10;
    #endregion

}
