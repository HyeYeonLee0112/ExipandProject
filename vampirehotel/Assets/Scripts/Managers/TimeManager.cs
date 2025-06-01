using UnityEngine;

public enum TimeState
{
    morning,
    day,
    evening,
    night
}

public class TimeManager
{
    public TimeState state; //시간대

    public static int morningHour = 8;
    public static int dayHour = 9;
    public static int eveningHour = 16;
    public static int nightHour = 20;

    public static int hour = 8;
    public static int month = 1;
    public static int year = 1572;//시작하는연도..


    public float delta;
    public int gameSpeed = 60;

    public void InitTime()//인게임 시간 및 상태 초기화
    {
        delta = 0;
        state = TimeState.morning;
        Managers.Game.day= 1;
        Managers.Game.month = 1;
        Managers.Game.year = 1572;
        
        hour = morningHour;
    }

    public void SimulateTime()
    {
        //인게임 시간 흐름 제어
        delta += Time.deltaTime * gameSpeed;

        if (Managers.Game.hour >= nightHour)
        {
            ChangeDate();
            ChangeTimeState();
        }
    }
    int[] Month = { 0, 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
    void ChangeDate()//날짜계산
    {
        //if (IsLeapYear(year))
        //    daysInMonth[2] = 29;

        int end = Month[Managers.Game.month];
        if (++Managers.Game.day >= end)
            Managers.Game.day = end;
        ++Managers.Game.month;
    }


    //bool IsLeapYear(int year)//윤년필요한가근데??????????????
    //{
    //    return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
    //}
    public void ChangeTimeState()//시간대 변화
    {
        if (Managers.Game.hour >= 8 && Managers.Game.hour < dayHour)
            state = TimeState.morning;
        else if (Managers.Game.hour >= 9 && Managers.Game.hour < eveningHour)
            state = TimeState.day;
        else if (Managers.Game.hour >= 15 && Managers.Game.hour < nightHour)
            state = TimeState.evening;
        else
            state = TimeState.night;
    }

}