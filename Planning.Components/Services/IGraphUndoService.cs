using Tellurian.Trains.Models.Timetables;

namespace Tellurian.Trains.Planning.Components.Services;

/// <summary>
/// The edits made in the graphical timetable that can be undone, latest last: dragging a time now, moving a whole
/// train later. Edits made elsewhere are not kept. The history is state of the user interface only: it is never
/// saved, and it is cleared when the plan is replaced.
/// </summary>
public interface IGraphUndoService
{
    /// <summary>Whether there is an edit to undo.</summary>
    bool CanUndo { get; }

    /// <summary>The edit that <see cref="Undo"/> would undo, or null when there is none.</summary>
    GraphEdit? Next { get; }

    /// <summary>Raised when the history changes.</summary>
    event Action? OnChanged;

    /// <summary>Keeps an edit that has just been made. Only the latest edits are kept; the oldest is forgotten.</summary>
    void Record(GraphEdit edit);

    /// <summary>
    /// Writes back the times the latest edit changed. An edit whose trains are no longer in the plan is skipped. When
    /// a train the edit changed has been changed again since, nothing is written and the edit is dropped.
    /// </summary>
    /// <param name="plan">The plan to write the times to.</param>
    /// <returns>Whether the edit was undone, dropped, or there was none.</returns>
    GraphUndoOutcome Undo(Plan plan);

    /// <summary>Forgets the edits whose trains are all gone from the timetable.</summary>
    void ForgetMissingTrains(Timetable? timetable);

    /// <summary>Forgets every edit, such as when the plan is replaced.</summary>
    void Clear();
}
