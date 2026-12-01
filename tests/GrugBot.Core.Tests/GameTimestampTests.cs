using System;
using GrugBot.Core.Formatting;
using GrugBot.Core.Players;
using GrugBot.Core.Time;
using Xunit;

namespace GrugBot.Core.Tests;

public class GameTimestampTests
{
    [Fact]
    public void Shows_day_month_hour_and_minute_in_a_code_box()
    {
        Assert.Equal("`3 May 14:32`", GameTimestamp.Format(new GameTime(3, 5, 14, 32)));
    }

    [Fact]
    public void Pads_hours_and_minutes_but_not_the_day()
    {
        Assert.Equal("`1 Jan 09:05`", GameTimestamp.Format(new GameTime(1, 1, 9, 5)));
        Assert.Equal("`12 Dec 00:00`", GameTimestamp.Format(new GameTime(12, 12, 0, 0)));
    }

    [Theory]
    [InlineData(1, "Jan")]
    [InlineData(6, "Jun")]
    [InlineData(9, "Sep")]
    [InlineData(12, "Dec")]
    public void Abbreviates_the_month_to_three_letters(int month, string abbreviation)
    {
        Assert.Equal("`1 " + abbreviation + " 12:00`", GameTimestamp.Format(new GameTime(1, month, 12, 0)));
    }

    [Fact]
    public void Goes_in_front_of_a_chat_line()
    {
        Assert.Equal(
            "`3 May 14:32` **Grug:** booo",
            GameTimestamp.Prepend(new GameTime(3, 5, 14, 32), GeneralChatFormatter.Format("Grug", "<strong>Grug:</strong> booo", false)!));
    }

    [Fact]
    public void Stays_outside_a_system_message_markers()
    {
        Assert.Equal(
            "`3 May 14:32` ***📥 Player Ugg connected (2/10)***",
            GameTimestamp.Prepend(new GameTime(3, 5, 14, 32), SystemMessages.PlayerConnected("Ugg", new PlayerCount(2, 10))));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void Rejects_a_month_that_does_not_exist(int month)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => GameTimestamp.Format(new GameTime(1, month, 0, 0)));
    }

    [Theory]
    // 9 days a month: day 0 is 1 January, day 8 the last of January, day 9 is 1 February.
    [InlineData(0, 9, 1, 1)]
    [InlineData(8, 9, 9, 1)]
    [InlineData(9, 9, 1, 2)]
    [InlineData(38, 9, 3, 5)]
    [InlineData(107, 9, 9, 12)]
    // DayOfYear may reach DaysPerYear: it stays on the last day of December.
    [InlineData(108, 9, 9, 12)]
    // 30 days a month.
    [InlineData(31, 30, 2, 2)]
    public void Works_out_day_and_month_from_the_day_of_the_year(int dayOfYear, int daysPerMonth, int day, int month)
    {
        GameTime time = GameTime.FromCalendar(dayOfYear, daysPerMonth, 12.0);

        Assert.Equal(day, time.Day);
        Assert.Equal(month, time.Month);
    }

    [Theory]
    [InlineData(14.55, 14, 33)]
    [InlineData(0.0, 0, 0)]
    [InlineData(9.0833, 9, 4)]
    [InlineData(23.9999, 23, 59)]
    public void Works_out_hour_and_minute_from_the_hour_of_day(double hourOfDay, int hour, int minute)
    {
        GameTime time = GameTime.FromCalendar(0, 9, hourOfDay);

        Assert.Equal(hour, time.Hour);
        Assert.Equal(minute, time.Minute);
    }

    [Fact]
    public void Odd_calendar_values_are_clamped_not_thrown_on()
    {
        GameTime time = GameTime.FromCalendar(-5, 0, double.NaN);

        Assert.Equal(new GameTime(1, 1, 0, 0), time);
    }
}
