using Tellurian.Trains.Models.Timetables;

namespace Tellurian.Trains.Planning.Timetables;

/// <summary>Keeping the times of a train, such as to undo an edit (see <c>PlanExtensionsForTimes</c>).</summary>
public static class TrainExtensionsForTimes
{
    extension(Train train)
    {
        /// <summary>The times of every call of the train as they are now.</summary>
        public TrainTimes CaptureTimes() =>
            new(train, [.. train.Calls.Select(call => new CallTimes(call, call.Arrival, call.Departure))]);

        /// <summary>
        /// Whether the train still has exactly the kept times: the same calls, no more and no fewer, each with the
        /// same arrival and departure. An undo is only safe then, since writing back older times would otherwise
        /// throw away a change made since.
        /// </summary>
        /// <param name="times">Times kept from this train.</param>
        public bool HasTimes(TrainTimes times)
        {
            ArgumentNullException.ThrowIfNull(times);
            return ReferenceEquals(times.Train, train)
                && times.Calls.Count == train.Calls.Count
                && times.Calls.All(kept => train.Calls.Any(call =>
                    ReferenceEquals(call, kept.Call) && call.Arrival.Value == kept.Arrival.Value && call.Departure.Value == kept.Departure.Value));
        }
    }
}
