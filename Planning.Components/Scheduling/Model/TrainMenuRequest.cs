namespace Tellurian.Trains.Planning.Components.Scheduling;

/// <summary>
/// The menu of a train was asked for in the graph: by a right-click on the train, where the pointer is, or from the
/// keyboard (Shift+F10 or the menu key) for the selected train, without a place.
/// </summary>
/// <param name="TrainId">The train.</param>
/// <param name="ClientX">Where the pointer is, in CSS pixels of the window, or null when asked from the keyboard.</param>
/// <param name="ClientY">Where the pointer is, in CSS pixels of the window, or null when asked from the keyboard.</param>
public sealed record TrainMenuRequest(int TrainId, double? ClientX = null, double? ClientY = null);
