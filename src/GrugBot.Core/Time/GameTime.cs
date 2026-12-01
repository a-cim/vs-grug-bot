using System;

namespace GrugBot.Core.Time;

/// <summary>
/// A moment on the game's calendar, to the minute: what the Discord timestamp shows (decision #53).
/// </summary>
/// <param name="Day">Day of the month, from 1.</param>
/// <param name="Month">Month of the year, 1 (January) to 12 (December).</param>
/// <param name="Hour">Hour of the day, from 0.</param>
/// <param name="Minute">Minute of the hour, 0 to 59.</param>
public readonly record struct GameTime(int Day, int Month, int Hour, int Minute)
{
    private const int MonthsPerYear = 12;

    /// <summary>
    /// Works out the game time from what the game's calendar offers. The calendar has no day-of-month property, so
    /// the day and the month both come from the day of the year, which keeps them consistent with each other.
    /// Out-of-range values are clamped rather than thrown on: a timestamp that's a little off beats a lost line.
    /// </summary>
    /// <param name="dayOfYear">The calendar's <c>DayOfYear</c>: 0 on the first day of the year.</param>
    /// <param name="daysPerMonth">The calendar's <c>DaysPerMonth</c> (a world setting).</param>
    /// <param name="hourOfDay">The calendar's <c>HourOfDay</c>: the hour with its fraction, like 14.55 for 14:33.</param>
    public static GameTime FromCalendar(int dayOfYear, int daysPerMonth, double hourOfDay)
    {
        int perMonth = Math.Max(1, daysPerMonth);
        int day = Math.Max(0, dayOfYear);

        int monthIndex = Math.Min(day / perMonth, MonthsPerYear - 1);
        int dayOfMonth = Math.Min(day - monthIndex * perMonth, perMonth - 1) + 1;

        double hours = double.IsFinite(hourOfDay) ? Math.Max(0, hourOfDay) : 0;
        int hour = (int)Math.Floor(hours);
        int minute = Math.Clamp((int)Math.Floor((hours - hour) * 60), 0, 59);

        return new GameTime(dayOfMonth, monthIndex + 1, hour, minute);
    }
}
