using Tellurian.Trains.Planning.Timetables;

namespace Tellurian.Trains.Planning.Components.Services;

/// <summary>
/// One edit made in the graphical timetable, kept so that it can be undone: the times of the trains it changed, as
/// they were before it and as it left them, and a description of it for the undo button.
/// </summary>
/// <param name="DescriptionKey">The resource key of the description, a format with <paramref name="Arguments"/>,
/// such as "Undo: {0} departure {1}".</param>
/// <param name="Arguments">The train and station the description names.</param>
/// <param name="Before">The times of each changed train before the edit.</param>
/// <param name="After">The times of each changed train right after the edit. The edit is undone only while the trains
/// still have these times, so an undo never throws away a change made since.</param>
public sealed record GraphEdit(string DescriptionKey, IReadOnlyList<string> Arguments, IReadOnlyList<TrainTimes> Before, IReadOnlyList<TrainTimes> After);
