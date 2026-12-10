using Tellurian.Trains.Models.Timetables;

namespace Tellurian.Trains.Planning.Components.Scheduling;

/// <summary>
/// Everything a graph draws for one train, so the train can be drawn as a group of its own that the user
/// can point at: the legs of its line, its minute labels and its identity labels.
/// </summary>
/// <param name="Train">The train.</param>
/// <param name="Legs">The train standing at a station track, then the train running between two adjacent stations.</param>
/// <param name="MinuteLabels">The arrival and departure minutes shown along the train's line.</param>
/// <param name="Labels">The train identity labels left after thinning.</param>
/// <param name="HitPath">An SVG path through every piece of the train's line, for a wider area to click than the line itself.</param>
public sealed record TrainDrawing(
    Train Train,
    IReadOnlyList<TrainLeg> Legs,
    IReadOnlyList<MinuteLabel> MinuteLabels,
    IReadOnlyList<TrainLabelPlacement> Labels,
    string HitPath);
