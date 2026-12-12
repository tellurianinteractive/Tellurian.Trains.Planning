namespace Tellurian.Trains.Planning.Timetables;

/// <summary>A turnaround that is shorter than the vehicles need, in fast-clock minutes.</summary>
/// <param name="Available">The minutes from the arrival to the departure.</param>
/// <param name="Required">The minutes needed (see <see cref="RequiredTurnaround"/>).</param>
public readonly record struct ShortTurnaround(int Available, int Required);

/// <summary>Finding turnarounds that are too short while a train is being added, before the validation reports them.</summary>
public static class PlanExtensionsForTurnaround
{
    extension(Plan plan)
    {
        /// <summary>
        /// The turnaround between two parts the same vehicles would work, when it is too short; null when it is
        /// long enough, or when the second departs before the first arrives and so doesn't follow it.
        /// </summary>
        public ShortTurnaround? ShortTurnaroundBetween(ScheduledTrainPart arriving, ScheduledTrainPart departing)
        {
            ArgumentNullException.ThrowIfNull(arriving);
            ArgumentNullException.ThrowIfNull(departing);
            return ShortTurnaroundOf(arriving.To.Arrival, departing.From.Departure, plan.TurnaroundBetween(arriving, departing));
        }

        /// <summary>The turnaround of a return train departing at the given time, when it is too short; null otherwise.</summary>
        public ShortTurnaround? ShortTurnaroundForReturn(Train train, Time departure)
        {
            ArgumentNullException.ThrowIfNull(train);
            return train.Calls.Count == 0 ? null : ShortTurnaroundOf(train.CallsInRunOrder[^1].Arrival, departure, plan.TurnaroundForReturn(train));
        }

        /// <summary>The turnaround of a clone running back, made with <c>Clone</c> and this offset, when it is too short; null otherwise.</summary>
        public ShortTurnaround? ShortTurnaroundForClone(Train train, int minutes)
        {
            ArgumentNullException.ThrowIfNull(train);
            return plan.ShortTurnaroundForReturn(train, train.DriverEndTime.AddMinutes(minutes));
        }
    }

    private static ShortTurnaround? ShortTurnaroundOf(Time arrival, Time departure, RequiredTurnaround required)
    {
        var available = (int)Math.Round((departure.Value - arrival.Value).TotalMinutes);
        return available >= 0 && available < required.Minutes ? new(available, required.Minutes) : null;
    }
}
