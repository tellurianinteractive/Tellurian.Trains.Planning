using Tellurian.Trains.Models.Timetables;

namespace Tellurian.Trains.Planning.Timetables;

/// <summary>
/// Moving one time of a call by whole minutes, the way a time handle in the graphical timetable is dragged: a
/// departure carries every later time of the train with it, an arrival every earlier time (see
/// <c>PlanExtensions.ShiftCallTime</c>, which applies it).
/// </summary>
public static class StationCallExtensionsForTimeShift
{
    /// <summary>The longest shift in either direction: just under half a day.</summary>
    public const int MaxShiftMinutes = (12 * 60) - 1;

    extension(StationCall call)
    {
        /// <summary>
        /// The shift limited so the call does not end up departing before it arrives: a departure is moved no
        /// earlier than the call's own arrival, and an arrival no later than its own departure. It is also kept
        /// under twelve hours either way, so the moved clock time lies on the day nearest the time it replaces and
        /// the times shown while dragging are the times saved.
        /// </summary>
        /// <param name="kind">Which of the call's times is moved.</param>
        /// <param name="minutes">The wanted shift; negative is earlier.</param>
        /// <returns>The shift to apply.</returns>
        public int ClampTimeShift(CallTimeKind kind, int minutes)
        {
            var dwell = Math.Max(0, (int)Math.Round((call.Departure.Value - call.Arrival.Value).TotalMinutes));
            minutes = Math.Clamp(minutes, -MaxShiftMinutes, MaxShiftMinutes);
            return kind switch
            {
                CallTimeKind.Departure => Math.Max(minutes, -dwell),
                CallTimeKind.Arrival => Math.Min(minutes, dwell),
                _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
            };
        }

        /// <summary>
        /// The times of every call of the train, in run order, as they would be after the shift (limited by
        /// <c>ClampTimeShift</c>), without changing anything: for showing the change while it is being made. The
        /// plan's operating window is not consulted, and times past midnight are left on the day they move to.
        /// </summary>
        /// <param name="kind">Which of the call's times is moved.</param>
        /// <param name="minutes">The wanted shift; negative is earlier.</param>
        /// <returns>The times of the train's calls in the order it runs them.</returns>
        public IReadOnlyList<CallTimes> TimesAfterShift(CallTimeKind kind, int minutes)
        {
            minutes = call.ClampTimeShift(kind, minutes);
            var calls = call.Train.CallsInRunOrder;
            var index = -1;
            for (var i = 0; i < calls.Count; i++)
                if (ReferenceEquals(calls[i], call)) index = i;
            // A call outside its train's run moves nothing.
            if (index < 0) minutes = 0;

            List<CallTimes> times = [with(capacity: calls.Count)];
            for (var i = 0; i < calls.Count; i++)
            {
                var c = calls[i];
                var follows = kind == CallTimeKind.Departure ? i > index : i < index;
                times.Add(
                    i == index && kind == CallTimeKind.Departure ? new(c, c.Arrival, c.Departure.AddMinutes(minutes)) :
                    i == index ? new(c, c.Arrival.AddMinutes(minutes), c.Departure) :
                    follows ? new(c, c.Arrival.AddMinutes(minutes), c.Departure.AddMinutes(minutes)) :
                    new(c, c.Arrival, c.Departure));
            }
            return times;
        }
    }
}
