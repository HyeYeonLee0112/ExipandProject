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

    //public static int morningHour = 8;
    //public static int dayHour = 9;
    //public static int eveningHour = 15;
    //public static int nightHour = 18;

    public int month;
    public int day;
    public int hour;
    public int minute;

    public float delta;
    public int timeWeight = 200;

    int testIndex = 0; //평가 발생 횟수
    readonly int[] testDays = { 7, 14, 21, 28 }; // 평가 발생일

    public void InitTime()
    {
        delta = 0;
        //state = TimeState.morning;
        //Managers.Game.day= 1;
        //년월도 초기화
        month = 3;
        day = 1;
        hour = 8;
        minute = 0;
    }



    public void SimulateTime()
    {
        delta += Time.deltaTime * timeWeight;

        int t = Mathf.FloorToInt(delta); // 누적된 "게임 내 분" 단위 계산
        if (t <= 0) return;

        delta -= t;        // 사용한 시간만큼 깎음
        minute += t;       // 분 증가

        hour += minute / 60;
        minute = minute % 60;

        day += hour / 24;
        hour = hour % 24;

        month += (day - 1) / 30;
        day = ((day - 1) % 30) + 1;

        month = (month - 1) % 12 + 1;

        //Debug.Log($"{month}.{day} {hour:D2}:{minute:D2} / delta {delta}");
    }

    public void EventCheck()
    {
        //평가 체크
        int curDay = Managers.Time.day;//현재 날짜 받기
        if (testIndex < testDays.Length && curDay >= testDays[testIndex])
        {
            TriggerEvent(testIndex + 1);
            testIndex++;
        }
    }

    void TriggerEvent(int stage)//임시로 여기에 둠;;
    {
        Debug.Log($"{stage}차 평가 발생!");
    }

    public int GetTotalMinutes() => hour * 60 + minute;
}