using System.Globalization;
using Tellurian.Trains.Models.Timetables;

namespace Tellurian.Trains.Planning.Components.Scheduling;

public static class TimeExtensionsForClock
{
    private static readonly TimeSpan OneDay = TimeSpan.FromDays(1);

    extension(Time time)
    {
        /// <summary>
        /// The time as a clock shows it, HH:MM, also when it lies past midnight either way, such as while a time is
        /// dragged over midnight in the graph.
        /// </summary>
        public string ClockText
        {
            get
            {
                var clock = TimeSpan.FromTicks(((time.Value.Ticks % OneDay.Ticks) + OneDay.Ticks) % OneDay.Ticks);
                return clock.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
            }
        }
    }
}
