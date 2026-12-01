using GrugBot.Core.Time;
using Vintagestory.API.Common;

namespace GrugBot;

/// <summary>
/// Reads the in-game date and time for the Discord timestamp (decision #53). Read on the game thread, when a line
/// is queued, so a line keeps the time its event happened even if Discord is down and it's posted later.
/// </summary>
public static class GameClock
{
    /// <summary>The calendar's current day, month, hour and minute.</summary>
    public static GameTime Now(IGameCalendar calendar) =>
        GameTime.FromCalendar(calendar.DayOfYear, calendar.DaysPerMonth, calendar.HourOfDay);
}
