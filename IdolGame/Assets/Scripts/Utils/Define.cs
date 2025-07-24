using UnityEngine;

public class Define 
{
    public enum Scene
    {
        Unknown,
<<<<<<< HEAD
        GameScene,
        RythmGameScene,
=======
        Splah,
        Game,
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
    }

   public enum UIEvent
    {
        Click,
        Enter,
        Exit,

    }

<<<<<<< HEAD
    public enum Sound
    {
        Bgm,
        Effect,
        Max,  
    }

    public static string[] RythmGameSongs =
    {
            null,
            "1내꺼야",
            
    };
=======
    public const int TitlePopupID = 1001;
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c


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

<<<<<<< HEAD
    public enum Routine
    {
        Training1,
        Weekend,
        Trainging2,
        RythmGame,
    }
    

    #region 텍스트
    public const int TitlePopupID = 1001;

=======
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
    public static string[] HomeButtonText = 
    {
            "스케쥴",
            "능력치",
            "헤메코",
            "SNS",
    };
<<<<<<< HEAD

=======
    public static string[] TimePanelText = {
            $"Day: {Managers.Game.Day}Stage: {Managers.Game.Stage}" };
>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c
    public static readonly string[] StatText = {
        "보컬",
        "댄스",
        "랩",
        "표현력",
        "비주얼",
        "인성"
    };

<<<<<<< HEAD
    //public const int MAX_ENDING_COUNT = 10;
    #endregion
=======


    //public const int MAX_ENDING_COUNT = 10;

>>>>>>> 9396563d14d96ba4cabbde1639f74fc462d1422c

}
