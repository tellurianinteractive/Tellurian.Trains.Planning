namespace Tellurian.Trains.Planning.Layouts;

/// <summary>
/// What is missing at a location before Train Dispatch can show its trains on the tracks as they are drawn.
/// </summary>
/// <param name="Location">The location.</param>
public sealed record DrawnTracksStatus(OperationLocation Location)
{
    /// <summary>Whether the layout drawing has any tracks there.</summary>
    public bool IsDrawn { get; init; }

    /// <summary>The timetabled tracks that no drawn track is linked to.</summary>
    public IReadOnlyList<StationTrack> NotLinked { get; init; } = [];

    /// <summary>The timetabled tracks that are linked, but that trains can't reach from any line.</summary>
    public IReadOnlyList<StationTrack> WithoutWayToALine { get; init; } = [];

    /// <summary>Whether something is to be put right in the layout drawing.</summary>
    public bool IsIncomplete => !IsDrawn || Location.Tracks.Count == 0 || NotLinked.Count > 0 || WithoutWayToALine.Count > 0;
}
