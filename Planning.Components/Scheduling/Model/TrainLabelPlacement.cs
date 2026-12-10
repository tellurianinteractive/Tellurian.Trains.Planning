namespace Tellurian.Trains.Planning.Components.Scheduling;

/// <summary>Where a train identity label is laid out: along the segment from start to end, centred at the offset (0–1).</summary>
public readonly record struct TrainLabelPlacement(Offset Start, Offset End, double Offset);
