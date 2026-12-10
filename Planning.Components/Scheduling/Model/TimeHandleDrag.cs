using System.Globalization;
using Tellurian.Trains.Models.Timetables;
using Tellurian.Trains.Planning.Timetables;

namespace Tellurian.Trains.Planning.Components.Scheduling;

/// <summary>
/// A time handle being dragged: how many whole minutes the pointer has moved it so far, the train's line as it
/// would be after the change, and where the handle and its time label are drawn. Nothing in the plan changes until
/// the handle is released.
/// </summary>
public sealed class TimeHandleDrag(GraphSchedule schedule, TimeHandle handle)
{
    private static readonly TimeSpan OneDay = TimeSpan.FromDays(1);

    /// <summary>The handle being dragged.</summary>
    public TimeHandle Handle { get; } = handle;

    /// <summary>How far the time has moved, in whole minutes, limited so the call never departs before it arrives.</summary>
    public int Minutes { get; private set; }

    /// <summary>The train's line as it would be drawn after the change.</summary>
    public IReadOnlyList<(Offset Start, Offset End)> Lines { get; private set; } = schedule.LinesOf(handle.Call.TimesAfterShift(handle.Kind, 0));

    /// <summary>
    /// Where the moved time lies, following the pointer along the time axis but kept inside the visible window (the
    /// selected half, when a break splits the day), so the handle and its time stay in the graph.
    /// </summary>
    public Offset Point
    {
        get
        {
            var shown = TimeSpan.FromTicks(((Handle.Time.Value.Ticks % OneDay.Ticks) + OneDay.Ticks) % OneDay.Ticks);
            var earliest = (int)Math.Ceiling((schedule.StartTime - shown).TotalMinutes);
            var latest = (int)Math.Floor((schedule.EndTime - shown).TotalMinutes);
            return schedule.AlongTimeAxis(Handle.Point, Math.Clamp(Minutes, Math.Min(earliest, 0), Math.Max(latest, 0)));
        }
    }

    /// <summary>The handle's square at the moved time.</summary>
    public HandleBox Box => schedule.HandleBoxAt(Handle.Kind, Point);

    /// <summary>Where the moved time is written: just beside and above the handle, clear of the pointer.</summary>
    public Offset LabelPoint => Point + new Offset(GraphScheduleExtensionsForTimeHandles.HandleSize, -GraphScheduleExtensionsForTimeHandles.HandleSize);

    /// <summary>The moved time as a clock time, HH:MM, also when it moves past midnight either way.</summary>
    public string TimeText
    {
        get
        {
            var value = Handle.Time.AddMinutes(Minutes).Value;
            var clock = TimeSpan.FromTicks(((value.Ticks % OneDay.Ticks) + OneDay.Ticks) % OneDay.Ticks);
            return clock.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
        }
    }

    /// <summary>
    /// Follows the pointer, moved by (<paramref name="dx"/>, <paramref name="dy"/>) drawing units since the drag
    /// began.
    /// </summary>
    /// <returns>Whether the time moved to another minute, so the drawing must be updated.</returns>
    public bool MoveTo(double dx, double dy)
    {
        var minutes = Handle.Call.ClampTimeShift(Handle.Kind, schedule.MinutesAlongTimeAxis(dx, dy));
        if (minutes == Minutes) return false;
        Minutes = minutes;
        Lines = schedule.LinesOf(Handle.Call.TimesAfterShift(Handle.Kind, minutes));
        return true;
    }
}
