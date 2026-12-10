namespace Tellurian.Trains.Planning.Components.Scheduling;

/// <summary>Where a time handle is drawn: the top left corner and the side of its square, in drawing units.</summary>
public readonly record struct HandleBox(int X, int Y, int Size);
