using Tellurian.Trains.Models.Timetables;

namespace Tellurian.Trains.Planning.Timetables;

/// <summary>Writing kept train times back to the plan, such as to undo an edit (see <c>TrainExtensionsForTimes</c>).</summary>
public static class PlanExtensionsForTimes
{
    extension(Plan plan)
    {
        /// <summary>Whether the train the times were kept from is still in the plan.</summary>
        /// <param name="times">The kept times.</param>
        public bool Contains(TrainTimes times)
        {
            ArgumentNullException.ThrowIfNull(times);
            return plan.Timetable.Trains.Any(t => ReferenceEquals(t, times.Train));
        }

        /// <summary>
        /// Writes kept times back to the train they were taken from. Calls the train no longer has are left out,
        /// and calls added since keep their times.
        /// </summary>
        /// <param name="times">The times to write back.</param>
        /// <returns>Whether the train is still in the plan; when it is not, nothing is written.</returns>
        public bool RestoreTimes(TrainTimes times)
        {
            if (!plan.Contains(times)) return false;
            var train = times.Train;
            foreach (var (call, arrival, departure) in times.Calls)
            {
                if (!train.Calls.Any(c => ReferenceEquals(c, call))) continue;
                call.Arrival = arrival;
                call.Departure = departure;
            }
            return true;
        }
    }
}
