using Tellurian.Trains.Models.Timetables;
using Tellurian.Trains.Planning.Timetables;

namespace Tellurian.Trains.Planning.Components.Scheduling;

/// <summary>
/// The selected train's line being dragged to move the whole train: how many whole minutes the pointer has moved it
/// so far, the train's line as it would be after the move, and where the new start time is written. Nothing in the
/// plan changes until the line is released.
/// </summary>
/// <param name="schedule">The graph the line is dragged in.</param>
/// <param name="train">The train.</param>
/// <param name="origin">Where the pointer went down, in drawing units.</param>
public sealed class TrainMoveDrag(GraphSchedule schedule, Train train, Offset origin)
{
    /// <summary>The train being moved.</summary>
    public Train Train { get; } = train;

    /// <summary>How far the train has moved, in whole minutes, kept under twelve hours either way.</summary>
    public int Minutes { get; private set; }

    /// <summary>Where the pointer went down, in drawing units.</summary>
    public Offset Origin { get; } = origin;

    /// <summary>Where the pointer is now, in drawing units.</summary>
    public Offset PointerAt { get; private set; } = origin;

    /// <summary>The train's line as it would be drawn after the move.</summary>
    public IReadOnlyList<(Offset Start, Offset End)> Lines { get; private set; } = [];

    /// <summary>Where the new start time is written: just beside and above the pointer, clear of it.</summary>
    public Offset LabelPoint => PointerAt + new Offset(GraphScheduleExtensionsForTimeHandles.HandleSize, -GraphScheduleExtensionsForTimeHandles.HandleSize);

    /// <summary>The train's first departure after the move, as a clock time.</summary>
    public string TimeText => Train.CallsInRunOrder is [var first, ..] ? first.Departure.AddMinutes(Minutes).ClockText : string.Empty;

    /// <summary>
    /// The distance along the time axis, in drawing units, the pointer must move before the line is dragged rather
    /// than clicked: half a minute.
    /// </summary>
    public static double Threshold(GraphSchedule schedule)
    {
        ArgumentNullException.ThrowIfNull(schedule);
        return Math.Max(1, schedule.GraphSettings.MinuteSpacing) / 2.0;
    }

    /// <summary>
    /// Follows the pointer, moved by (<paramref name="dx"/>, <paramref name="dy"/>) drawing units since the drag
    /// began.
    /// </summary>
    /// <returns>Whether the drawing must be updated: the train moved to another minute or the pointer moved.</returns>
    public bool MoveTo(double dx, double dy)
    {
        var pointer = Origin + new Offset((int)Math.Round(dx), (int)Math.Round(dy));
        var minutes = TrainExtensionsForMove.ClampMove(schedule.MinutesAlongTimeAxis(dx, dy));
        if (minutes == Minutes && pointer == PointerAt) return false;
        PointerAt = pointer;
        if (minutes != Minutes)
        {
            Minutes = minutes;
            Lines = minutes == 0 ? [] : schedule.LinesOf(Train.TimesAfterMove(minutes));
        }
        return true;
    }
}
