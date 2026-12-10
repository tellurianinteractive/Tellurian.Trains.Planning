using Tellurian.Trains.Models.Timetables;
using Tellurian.Trains.Planning.Timetables;

namespace Tellurian.Trains.Planning.Components.Services;

internal sealed class GraphUndoService : IGraphUndoService
{
    /// <summary>How many edits are kept.</summary>
    internal const int Capacity = 10;

    private readonly LinkedList<GraphEdit> _edits = [];

    public bool CanUndo => _edits.Count > 0;

    public GraphEdit? Next => _edits.Last?.Value;

    public event Action? OnChanged;

    public void Record(GraphEdit edit)
    {
        ArgumentNullException.ThrowIfNull(edit);
        _edits.AddLast(edit);
        while (_edits.Count > Capacity) _edits.RemoveFirst();
        OnChanged?.Invoke();
    }

    public GraphUndoOutcome Undo(Plan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);
        var outcome = GraphUndoOutcome.NothingToUndo;
        while (outcome == GraphUndoOutcome.NothingToUndo && _edits.Last is { } last)
        {
            _edits.RemoveLast();
            var edit = last.Value;
            var present = edit.After.Where(plan.Contains).ToList();
            if (present.Count == 0) continue;
            if (!present.All(after => after.Train.HasTimes(after)))
            {
                outcome = GraphUndoOutcome.ChangedSince;
                continue;
            }
            foreach (var before in edit.Before) plan.RestoreTimes(before);
            outcome = GraphUndoOutcome.Undone;
        }
        OnChanged?.Invoke();
        return outcome;
    }

    public void ForgetMissingTrains(Timetable? timetable)
    {
        var removed = false;
        for (var node = _edits.First; node is not null;)
        {
            var next = node.Next;
            if (!node.Value.After.Any(times => timetable?.Trains.Any(t => ReferenceEquals(t, times.Train)) ?? false))
            {
                _edits.Remove(node);
                removed = true;
            }
            node = next;
        }
        if (removed) OnChanged?.Invoke();
    }

    public void Clear()
    {
        if (_edits.Count == 0) return;
        _edits.Clear();
        OnChanged?.Invoke();
    }
}
