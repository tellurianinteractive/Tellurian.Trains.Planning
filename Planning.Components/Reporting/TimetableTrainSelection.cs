namespace Tellurian.Trains.Planning.Components.Reporting;

/// <summary>
/// Which trains the tabular timetable report includes.
/// </summary>
public enum TimetableTrainSelection
{
    /// <summary>Every train in the plan.</summary>
    All,

    /// <summary>Only trains whose category carries passengers (<c>Train.IsPassenger</c>).</summary>
    PassengerOnly,
}

/// <summary>
/// Picks the trains the tabular timetable is built from.
/// </summary>
public static class TimetableTrainSelectionExtensions
{
    /// <summary>The query parameter the report's address carries the selection in.</summary>
    public const string QueryParameter = "trains";

    extension(TimetableTrainSelection selection)
    {
        /// <summary>
        /// The value that asks for this selection in the report's address: <c>all</c> or <c>passenger</c>.
        /// </summary>
        public string QueryValue => selection is TimetableTrainSelection.PassengerOnly ? "passenger" : "all";

        /// <summary>
        /// The selection a value in the report's address asks for, matched regardless of case. An absent or
        /// unknown value includes every train, so an old or mistyped link still prints the whole timetable.
        /// </summary>
        public static TimetableTrainSelection FromQueryValue(string? value) =>
            "passenger".Equals(value?.Trim(), StringComparison.OrdinalIgnoreCase)
                ? TimetableTrainSelection.PassengerOnly
                : TimetableTrainSelection.All;
    }

    extension(Timetable timetable)
    {
        /// <summary>
        /// The plan's trains that <paramref name="selection"/> includes.
        /// </summary>
        /// <remarks>
        /// Applied to the trains as read from the plan, before anything is derived from them, so that
        /// everything the tables show follows from the chosen trains alone: which locations earn a row
        /// (only where one of them stops), the columns, and the connection rows to neighbouring stretches
        /// (only where one of them starts or ends). Filtering the finished tables instead would leave rows
        /// and connections that only an excluded train put there.
        /// </remarks>
        public IReadOnlyList<Train> TimetableTrains(TimetableTrainSelection selection) =>
            selection is TimetableTrainSelection.PassengerOnly
                ? [.. timetable.Trains.Where(train => train.IsPassenger)]
                : [.. timetable.Trains];
    }
}
