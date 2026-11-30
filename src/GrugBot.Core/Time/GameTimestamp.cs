using System;
using System.Globalization;

namespace GrugBot.Core.Time;

/// <summary>
/// The in-game time at the start of every Discord line, in Discord's grey inline-code box:
/// <c>`3 May 14:32` **Grug:** booo</c> (decision #53, 05-message-format § Game time). Discord only; nothing
/// changes in game.
/// </summary>
public static class GameTimestamp
{
    // The game's own month names (EnumMonth). English, like the rest of grug-bot's Discord text.
    private static readonly string[] MonthNames =
    {
        "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December",
    };

    /// <summary>The timestamp on its own, backticks included: <c>`3 May 14:32`</c>, <c>`12 September 09:05`</c>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The month isn't 1 to 12.</exception>
    public static string Format(GameTime time)
    {
        if (time.Month is < 1 or > 12)
        {
            throw new ArgumentOutOfRangeException(nameof(time), time.Month, "The month must be 1 to 12.");
        }

        return "`"
            + time.Day.ToString(CultureInfo.InvariantCulture) + " "
            + MonthNames[time.Month - 1] + " "
            + time.Hour.ToString("00", CultureInfo.InvariantCulture) + ":"
            + time.Minute.ToString("00", CultureInfo.InvariantCulture)
            + "`";
    }

    /// <summary>
    /// Puts the timestamp and a space in front of a finished Discord line. The line's own formatting, such as a
    /// system message's <c>***…***</c>, stays as it is, after the box.
    /// </summary>
    public static string Prepend(GameTime time, string line) => Format(time) + " " + line;
}
