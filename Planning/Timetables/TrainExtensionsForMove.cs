using Tellurian.Trains.Models.Timetables;

namespace Tellurian.Trains.Planning.Timetables;

/// <summary>
/// Moving a whole train by whole minutes, the way its line is dragged in the graphical timetable: every time of the
/// train moves by the same amount (see <c>PlanExtensions.Move</c>, which applies it).
/// </summary>
public static class TrainExtensionsForMove
{
    /// <summary>
    /// A move kept under twelve hours either way, the same limit as a dragged time
    /// (<see cref="StationCallExtensionsForTimeShift.MaxShiftMinutes"/>).
    /// </summary>
    /// <param name="minutes">The wanted move; negative is earlier.</param>
    /// <returns>The move to apply.</returns>
    public static int ClampMove(int minutes) =>
        Math.Clamp(minutes, -StationCallExtensionsForTimeShift.MaxShiftMinutes, StationCallExtensionsForTimeShift.MaxShiftMinutes);

    extension(Train train)
    {
        /// <summary>
        /// The times of every call of the train, in run order, as they would be after the move (limited by
        /// <c>ClampMove</c>), without changing anything: for showing the move while it is being made. The plan's
        /// operating window is not consulted, and times past midnight are left on the day they move to.
        /// </summary>
        /// <param name="minutes">The wanted move; negative is earlier.</param>
        /// <returns>The times of the train's calls in the order it runs them.</returns>
        public IReadOnlyList<CallTimes> TimesAfterMove(int minutes)
        {
            minutes = ClampMove(minutes);
            return [.. train.CallsInRunOrder.Select(call => new CallTimes(call, call.Arrival.AddMinutes(minutes), call.Departure.AddMinutes(minutes)))];
        }
    }
}
