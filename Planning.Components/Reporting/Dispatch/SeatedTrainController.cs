using Tellurian.Trains.Models.Timetables;

namespace Tellurian.Trains.Planning.Components.Reporting.Dispatch;

/// <summary>
/// A train controller sitting at the station whose dispatch list it is, with the locations it works that have
/// rows in that list. See <see cref="DispatchList.SeatedTrainControllers"/>.
/// </summary>
/// <param name="Controller">The train controller.</param>
/// <param name="Locations">The locations it works with rows in the list, in layout order.</param>
public sealed record SeatedTrainController(TrainController Controller, IReadOnlyList<OperationLocation> Locations);
