using Tellurian.Trains.Models.Timetables;

namespace Tellurian.Trains.Planning.Components.Scheduling;

/// <summary>The selected train's line was dragged and released: which train, and by how many whole minutes.</summary>
/// <param name="Train">The train.</param>
/// <param name="Minutes">How far it was moved; negative is earlier.</param>
public sealed record TrainMove(Train Train, int Minutes);
