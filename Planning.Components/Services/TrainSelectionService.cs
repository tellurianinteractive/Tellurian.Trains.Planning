namespace Tellurian.Trains.Planning.Components.Services;

internal sealed class TrainSelectionService : ITrainSelectionService
{
    private bool _revealPending;

    public int? SelectedTrainId { get; private set; }

    public event Action? OnSelectionChanged;

    public event Action? OnRevealRequested;

    public event Action? OnLocateRequested;

    public void Select(int? trainId)
    {
        if (SelectedTrainId == trainId) return;
        SelectedTrainId = trainId;
        OnSelectionChanged?.Invoke();
    }

    public bool Reveal(int trainId)
    {
        Select(trainId);
        if (OnRevealRequested is { } reveal)
        {
            _revealPending = false;
            reveal();
            return true;
        }
        _revealPending = true;
        return false;
    }

    public void Locate(int trainId)
    {
        Select(trainId);
        OnLocateRequested?.Invoke();
    }

    public bool TakePendingReveal()
    {
        var pending = _revealPending;
        _revealPending = false;
        return pending;
    }
}
