using Tellurian.Trains.Models.Timetables;

namespace Tellurian.Trains.Planning.Components.Reporting.Dispatch;

/// <summary>
/// A neighbouring station, or a train controller at a desk of its own, that a dispatcher can ring, with the number they reach it on.
/// </summary>
/// <remarks>
/// The number is not optional: the heading exists so a call can actually be made, and a name with no
/// number beside it is something to read past rather than something to use. A neighbour whose number
/// nobody recorded is therefore left out of the list entirely rather than carried with a blank.
/// </remarks>
/// <param name="Name">The neighbour's name.</param>
/// <param name="PhoneNumber">The number it is reached on.</param>
public sealed record DispatchNeighbour(string Name, int PhoneNumber);

/// <summary>
/// One dispatcher's complete dispatch list: every clearance a station's dispatcher, or a train controller at a
/// desk of their own, gives over the whole operating day, in time order, with the neighbours they clear trains
/// to and from.
/// </summary>
/// <remarks>
/// A dispatcher who also works locations from afar — a junction or an unmanned station controlled from
/// here, or a branch line worked by a train controller sitting here — clears the trains there too, so their
/// rows are in the same list, in time order among the station's own: a second sheet would have to be merged by
/// eye while trains are moving. A remote call directly beside the train's own call at the station is left out,
/// since the rows there already cover it.
/// </remarks>
/// <param name="Station">The station the list is for, or <c>null</c> for a train controller's desk
/// (<see cref="TrainController"/>).</param>
/// <param name="Rows">Every clearance, ascending by time.</param>
/// <param name="Neighbours">The dispatch stretches' far ends that can actually be rung: the stations, then the train controllers at a desk of their own.</param>
public sealed record DispatchList(
    OperationLocation? Station,
    IReadOnlyList<DispatchRow> Rows,
    IReadOnlyList<DispatchNeighbour> Neighbours)
{
    /// <summary>
    /// The train controller the list is for, where it is a desk's list rather than a station's
    /// (<see cref="CreateFor"/>); otherwise <c>null</c>.
    /// </summary>
    public TrainController? TrainController { get; init; }

    /// <summary>
    /// The number the list's own dispatcher is rung on, shown beside the name: a train controller's, so whoever
    /// reads the desk's sheet also knows the number the loco drivers ring. <c>null</c> on a station's list.
    /// </summary>
    public int? PhoneNumber { get; init; }

    /// <summary>
    /// The locations worked from afar that have rows in the list: on a station's list those the station
    /// controls itself, on a desk's list the locations the train controller works.
    /// </summary>
    public IReadOnlyList<OperationLocation> RemoteLocations { get; init; } = [];

    /// <summary>
    /// On a station's list, the train controllers sitting at the station, each with the locations it works
    /// that have rows in the list. Named in the heading, so those rows read as the train controller's.
    /// </summary>
    public IReadOnlyList<SeatedTrainController> SeatedTrainControllers { get; init; } = [];

    /// <summary>
    /// Where the list's direction leads — the neighbours beyond it, "Avesta, Fors" — or <c>null</c> for a
    /// list that covers the whole station. See <see cref="CreateAll"/>.
    /// </summary>
    public string? Direction { get; init; }

    /// <summary>Whose list it is: the train controller's name on a desk's list, else the station's.</summary>
    public string Name => TrainController?.Name ?? Station?.Name ?? string.Empty;

    /// <summary>
    /// The list's heading, set large: on a station's list the station, followed by each location it dispatches
    /// remotely that has rows in the list — "Alpha + Bravo"; on a desk's list the train controller.
    /// </summary>
    public string Title =>
        TrainController is not null
            ? Name
            : string.Join(" + ", RemoteLocations.Select(location => location.Name).Prepend(Name));

    /// <summary>
    /// The locations worked by a train controller that have rows in the list, set small beside the heading so
    /// those rows read as the controller's: on a desk's list just the locations — "Charlie, Delta"; on a
    /// station's list each train controller sitting there with its locations — "Zugleiter: Charlie, Delta".
    /// <c>null</c> where there are none.
    /// </summary>
    public string? TrainControllerLocations =>
        TrainController is not null
            ? RemoteLocations.Count == 0 ? null : NamesOf(RemoteLocations)
            : SeatedTrainControllers.Count == 0 ? null
            : string.Join("; ", SeatedTrainControllers.Select(seated => $"{seated.Controller.Name}: {NamesOf(seated.Locations)}"));

    /// <summary>Builds the dispatch list for one station from the trains of a timetable.</summary>
    /// <remarks>
    /// Rows come from the trains rather than from the station's own track index: a train owns its calls,
    /// and the per-track index is a derived one that a plan can be loaded without. Reading the trains
    /// therefore cannot produce a list missing the calls of a train whose index was never rebuilt.
    /// </remarks>
    /// <param name="station">The station to build the list for.</param>
    /// <param name="trains">The timetable's trains.</param>
    /// <param name="settings">How sessions are rendered inside notes.</param>
    /// <param name="plan">The plan whose vehicle schedules say what is done with the vehicles at this
    /// station. Omit it and the rows carry no vehicle instructions.</param>
    public static DispatchList Create(
        OperationLocation station, IEnumerable<Train> trains, SessionsSettings settings, Plan? plan = null)
    {
        station = station.ValueOrException(nameof(station));
        trains = trains.ValueOrException(nameof(trains));

        var timetable = TimetableOf(plan, trains);
        var layout = station.Layout;
        IReadOnlyList<OperationLocation> dispatched =
            station is not Station dispatcher ? [station] :
            timetable is not null ? timetable.LocationsDispatchedBy(dispatcher) :
            layout is not null ? layout.LocationsDispatchedBy(dispatcher) :
            [station];
        // The clearances, their order and which remote calls are left out are the model's rules (Clearances).
        var rows = station.Clearances(trains, settings, plan)
            .Select(clearance => DispatchRow.FromClearance(clearance, settings, plan))
            .ToList();
        // Only the ones that can be rung: see DispatchNeighbour for why a number is not optional here. A train
        // controller at a desk of its own working the far end is rung directly, after the stations.
        List<DispatchNeighbour> neighbours = timetable is not null && station is Station endpoint
            ? [.. Ringable(timetable, timetable.DispatchNeighboursOf(endpoint)), .. Ringable(timetable, timetable.TrainControllerNeighboursOf(endpoint))]
            : [];

        // A remote location without rows has nothing on the sheet, so it is left out of the heading too.
        var remoteLocations = dispatched
            .Skip(1)
            .Where(location => HasRows(rows, location))
            .ToList();
        List<SeatedTrainController> seated = timetable is null ? [] :
        [
            .. remoteLocations
                .Select(timetable.TrainControllerOf)
                .OfType<TrainController>()
                .Distinct()
                .Select(controller => new SeatedTrainController(
                    controller, [.. remoteLocations.Where(location => controller.Equals(timetable.TrainControllerOf(location)))])),
        ];

        return new DispatchList(station, rows, neighbours)
        {
            RemoteLocations = [.. remoteLocations.Where(location => seated.All(s => !s.Locations.Contains(location)))],
            SeatedTrainControllers = seated,
        };
    }

    /// <summary>
    /// Builds the dispatch list of a train controller with a desk of its own
    /// (<c>timetable.HasDispatchListOfItsOwn(controller)</c>): every report and permission at the locations it
    /// works, and the stations at the ends of its line to ring.
    /// </summary>
    /// <remarks>
    /// A controller sitting at a station has no list of its own: its rows are on the station's list
    /// (<see cref="Create"/>), and printing them twice would tell two people to clear the same trains.
    /// </remarks>
    /// <param name="controller">The train controller to build the list for.</param>
    /// <param name="timetable">The timetable the controller and its trains belong to.</param>
    /// <param name="settings">How sessions are rendered inside notes.</param>
    /// <param name="plan">See <see cref="Create"/>.</param>
    public static DispatchList CreateFor(
        TrainController controller, Timetable timetable, SessionsSettings settings, Plan? plan = null)
    {
        controller = controller.ValueOrException(nameof(controller));
        timetable = timetable.ValueOrException(nameof(timetable));

        var rows = timetable.Clearances(controller, settings, plan)
            .Select(clearance => DispatchRow.FromClearance(clearance, settings, plan))
            .ToList();
        return new DispatchList(null, rows, Ringable(timetable, timetable.DispatchNeighboursOf(controller)))
        {
            TrainController = controller,
            PhoneNumber = timetable.PhoneNumberOf(controller),
            RemoteLocations = [.. timetable.LocationsWorkedBy(controller).Where(location => HasRows(rows, location))],
        };
    }

    /// <summary>
    /// The lists a station hands out: one for the whole station, or — where the station is set to divide
    /// its dispatch by direction and has more than one — one per direction.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A row goes to the list of the direction it is cleared to or from. An arrival belongs to the
    /// direction the train came from and a departure to the direction it goes to, so a train running
    /// through is cleared in on one list and out on the other. It is one row only where it comes and goes
    /// the same way. A call at a location the station dispatches from afar belongs to the direction that
    /// location lies in.
    /// </para>
    /// <para>
    /// A shunting task has no direction and is on the first list, and so is a clearance to or from
    /// somewhere the network does not connect to the station.
    /// </para>
    /// <para>
    /// Each list names the neighbours on its own side, a train controller at a desk of its own on the side its
    /// line lies in.
    /// </para>
    /// </remarks>
    /// <param name="station">The station to build the lists for.</param>
    /// <param name="trains">The timetable's trains.</param>
    /// <param name="settings">How sessions are rendered inside notes.</param>
    /// <param name="plan">See <see cref="Create"/>.</param>
    public static IReadOnlyList<DispatchList> CreateAll(
        OperationLocation station, IEnumerable<Train> trains, SessionsSettings settings, Plan? plan = null)
    {
        var whole = Create(station, trains, settings, plan);
        if (station is not Station dispatcher || TimetableOf(plan, trains) is not { } timetable || !timetable.PlanningOf(dispatcher).SplitDispatchByDirection || station.Layout is not { } layout)
            return [whole];
        var directions = layout.DispatchDirectionsAt(station);
        if (directions.Count < 2) return [whole];

        int SideOf(OperationLocation? location)
        {
            if (location is null) return 0;
            var side = directions.ToList().FindIndex(direction => direction.Reach.Contains(location));
            return Math.Max(side, 0);
        }

        var rows = directions.Select(_ => new List<DispatchRow>()).ToList();
        foreach (var row in whole.Rows)
        {
            if (row.IsRemote)
            {
                rows[SideOf(row.Call.OperationLocation)].Add(row);
                continue;
            }

            var calls = row.Call.Train.CallsInRunOrder;
            var index = -1;
            for (var i = 0; i < calls.Count; i++) if (calls[i] == row.Call) index = i;
            var before = index > 0 ? calls[index - 1].OperationLocation : null;
            var after = index >= 0 && index < calls.Count - 1 ? calls[index + 1].OperationLocation : null;

            switch (row.Kind)
            {
                case DispatchRowKind.Arrival:
                    rows[SideOf(before ?? after)].Add(row);
                    break;
                case DispatchRowKind.Departure:
                    rows[SideOf(after ?? before)].Add(row);
                    break;
                case DispatchRowKind.ArrivalAndDeparture when SideOf(before) != SideOf(after):
                    var (arrival, departure) = row.SplitArrivalAndDeparture();
                    rows[SideOf(before)].Add(arrival);
                    rows[SideOf(after)].Add(departure);
                    break;
                case DispatchRowKind.ArrivalAndDeparture:
                    rows[SideOf(before)].Add(row);
                    break;
                default:
                    rows[0].Add(row);
                    break;
            }
        }

        var neighbours = timetable.DispatchNeighboursOf(dispatcher);
        // A desk train controller goes with the direction its line lies in, or with the first where none holds it.
        var controllers = timetable.TrainControllerNeighboursOf(dispatcher);
        int ControllerSideOf(TrainController controller)
        {
            var worked = timetable.LocationsWorkedBy(controller);
            return Math.Max(directions.ToList().FindIndex(direction => worked.Any(direction.Reach.Contains)), 0);
        }

        return
        [
            .. directions.Select((direction, side) =>
            {
                var beyond = neighbours.Where(neighbour => SideOf(neighbour) == side).ToList();
                var names = beyond.Count > 0 ? beyond.Select(neighbour => neighbour.Name) : direction.Adjacent.Select(location => location.Name);
                return whole with
                {
                    Rows = [.. InListOrder(rows[side])],
                    // A spur folded into the direction is rung like a neighbour when it has a number.
                    Neighbours =
                    [
                        .. Ringable(timetable, beyond),
                        .. Ringable(timetable, controllers.Where(controller => ControllerSideOf(controller) == side)),
                        .. Ringable(timetable, direction.Spurs.OrderBy(spur => spur.Name, StringComparer.CurrentCulture)),
                    ],
                    RemoteLocations = [.. whole.RemoteLocations.Where(location => HasRows(rows[side], location))],
                    SeatedTrainControllers =
                    [
                        .. whole.SeatedTrainControllers
                            .Select(seated => seated with { Locations = [.. seated.Locations.Where(location => HasRows(rows[side], location))] })
                            .Where(seated => seated.Locations.Count > 0),
                    ],
                    Direction = string.Join(", ", names),
                };
            }),
        ];
    }

    // As the model orders a list's clearances: by time, an arrival or shunting task before a departure at the same
    // minute, then by train. Needed again where a compact row is split, since its arrival half moves to the arrival
    // time and can fall before rows that came ahead of the departure.
    private static IEnumerable<DispatchRow> InListOrder(IEnumerable<DispatchRow> rows) =>
        rows
            .OrderBy(row => row.TimeOfDay)
            .ThenBy(row => row.Kind is DispatchRowKind.Arrival or DispatchRowKind.ShuntingTask ? 0 : 1)
            .ThenBy(row => row.TrainIdentity, StringComparer.CurrentCulture);

    private static string NamesOf(IEnumerable<OperationLocation> locations) =>
        string.Join(", ", locations.Select(location => location.Name));

    private static bool HasRows(IEnumerable<DispatchRow> rows, OperationLocation location) =>
        rows.Any(row => row.IsRemote && row.Call.OperationLocation.Equals(location));

    // The neighbours with a number to ring them on, in the order given.
    private static List<DispatchNeighbour> Ringable(Timetable timetable, IEnumerable<OperationLocation> neighbours) =>
        [
            .. neighbours
                .SelectMany(neighbour => timetable.PlanningOf(neighbour).PhoneNumber is int phoneNumber
                    ? [new DispatchNeighbour(neighbour.Name, phoneNumber)]
                    : Array.Empty<DispatchNeighbour>()),
        ];

    // The train controllers with a number to ring them on (PhoneNumberOf), in the order given.
    private static List<DispatchNeighbour> Ringable(Timetable timetable, IEnumerable<TrainController> controllers) =>
        [
            .. controllers
                .SelectMany(controller => timetable.PhoneNumberOf(controller) is int phoneNumber
                    ? [new DispatchNeighbour(controller.Name, phoneNumber)]
                    : Array.Empty<DispatchNeighbour>()),
        ];

    // The timetable the station's planning is kept in: the plan's, else that of the trains listed.
    private static Timetable? TimetableOf(Plan? plan, IEnumerable<Train> trains) =>
        plan?.Timetable ?? trains.Select(train => (Timetable?)train.Timetable).FirstOrDefault(timetable => timetable is not null);
}
