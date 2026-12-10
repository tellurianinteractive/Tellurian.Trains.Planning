namespace Tellurian.Trains.Planning.Components.Services;

/// <summary>What asking to undo the latest graph edit came to.</summary>
public enum GraphUndoOutcome
{
    /// <summary>There was no edit left to undo.</summary>
    NothingToUndo,
    /// <summary>The edit was undone: the trains have their times from before it again.</summary>
    Undone,
    /// <summary>A train the edit changed has been changed again since, so the edit was dropped without being undone.</summary>
    ChangedSince
}
