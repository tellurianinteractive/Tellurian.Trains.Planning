namespace Tellurian.Trains.Planning.Components.Services;

/// <summary>
/// The train the user has selected, shared by every view that shows trains: a train selected in one
/// graph is selected in every graph and in the Trains tab, and the reverse. It is state of the user
/// interface only and never part of the plan.
/// </summary>
public interface ITrainSelectionService
{
    /// <summary>The id of the selected train, or null when no train is selected.</summary>
    int? SelectedTrainId { get; }

    /// <summary>Raised when <see cref="SelectedTrainId"/> changes.</summary>
    event Action? OnSelectionChanged;

    /// <summary>Raised when a view asks for the selected train to be shown in the Trains tab.</summary>
    event Action? OnRevealRequested;

    /// <summary>Raised when a view asks every view showing the selected train to scroll it into view.</summary>
    event Action? OnLocateRequested;

    /// <summary>Selects the train with the given id, or clears the selection with null.</summary>
    void Select(int? trainId);

    /// <summary>
    /// Selects the train and asks a Trains tab to show it. Returns false when no Trains tab is open to
    /// show it; the request is then kept for the next Trains tab to open (see <see cref="TakePendingReveal"/>).
    /// </summary>
    bool Reveal(int trainId);

    /// <summary>
    /// Selects the train and asks every view showing it to scroll it into view, also when it was selected
    /// already, such as when a conflict about it is chosen in the list of conflicts.
    /// </summary>
    void Locate(int trainId);

    /// <summary>Whether a request to show the selected train is waiting for a Trains tab, clearing it.</summary>
    bool TakePendingReveal();
}
