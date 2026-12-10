using System.Globalization;
using System.Text;
using Tellurian.Trains.Models.Timetables;
using Tellurian.Trains.Planning.Timetables;

namespace Tellurian.Trains.Planning.Components.Scheduling;

public static class GraphScheduleExtensionsForTrainDrawing
{
    extension(GraphSchedule me)
    {
        /// <summary>
        /// Works out what the graph draws for each of its trains, grouped per train: the train standing at
        /// every track of the graph it calls at, its runs between adjacent stations of the graph in the order
        /// it runs them, its minute labels and its thinned identity labels. A train with nothing to draw is
        /// left out. Read through <see cref="GraphSchedule.TrainDrawings"/>, which keeps the result.
        /// </summary>
        internal IReadOnlyList<TrainDrawing> DrawTrains()
        {
            var stationIndexes = me.StationIndexes();

            // Keyed by id: train equality follows company and number, so two trains sharing a number would share labels.
            var minuteLabels = me.MinuteLabels().ToLookup(label => label.Train.Id);
            var trainLabels = me.VisibleTrainLabels().ToLookup(label => label.Train.Id, label => new TrainLabelPlacement(label.Start, label.End, label.Offset));

            List<TrainDrawing> drawings = [with(capacity: me.Trains.Count)];
            foreach (var train in me.Trains)
            {
                var legs = me.LegsOf([.. train.CallsInRunOrder.Select(call => new CallTimes(call, call.Arrival, call.Departure))], stationIndexes);
                var minutes = minuteLabels[train.Id].ToList();
                var labels = trainLabels[train.Id].ToList();
                if (legs.Count == 0 && minutes.Count == 0 && labels.Count == 0) continue;
                drawings.Add(new TrainDrawing(train, legs, minutes, labels, HitPathOf(legs)));
            }
            return drawings;
        }

        /// <summary>
        /// The lines of a train whose calls have the given times instead of their own: how a train would be drawn
        /// after a change that is still being made, such as while a time handle is dragged.
        /// </summary>
        /// <param name="times">The times of the train's calls, in the order it runs them.</param>
        public IReadOnlyList<(Offset Start, Offset End)> LinesOf(IReadOnlyList<CallTimes> times) =>
            [.. me.LegsOf(times, me.StationIndexes()).SelectMany(leg => leg.Pieces)];

        // The train standing at every track of the graph it calls at, then its runs between adjacent stations of the
        // graph in the order it runs them.
        private List<TrainLeg> LegsOf(IReadOnlyList<CallTimes> times, IReadOnlyDictionary<int, List<int>> stationIndexes)
        {
            List<TrainLeg> legs = [];
            foreach (var (call, arrival, departure) in times)
            {
                foreach (var stationIndex in IndexesOf(stationIndexes, call.Track.Station))
                {
                    var trackIndex = Array.IndexOf(me.StationTracks[stationIndex], call.Track);
                    if (trackIndex < 0) continue;
                    AddLeg(legs, arrival, departure, call.Track, call.Track, me.OnStationTrackLine(stationIndex, trackIndex, arrival, departure));
                }
            }
            for (var i = 0; i < times.Count - 1; i++)
            {
                var (from, to) = (times[i], times[i + 1]);
                foreach (var fromIndex in IndexesOf(stationIndexes, from.Call.Track.Station))
                {
                    foreach (var toIndex in IndexesOf(stationIndexes, to.Call.Track.Station))
                    {
                        if (Math.Abs(fromIndex - toIndex) != 1) continue;
                        var fromTrackIndex = Array.IndexOf(me.StationTracks[fromIndex], from.Call.Track);
                        var toTrackIndex = Array.IndexOf(me.StationTracks[toIndex], to.Call.Track);
                        if (fromTrackIndex < 0 || toTrackIndex < 0) continue;
                        AddLeg(legs, from.Departure, to.Arrival, from.Call.Track, to.Call.Track,
                            me.TrainBetweenStationsLine(fromIndex, fromTrackIndex, toIndex, toTrackIndex, from.Departure, to.Arrival));
                    }
                }
            }
            return legs;
        }

        // A station can appear more than once on a stretch, so each id maps to every index it has.
        private Dictionary<int, List<int>> StationIndexes()
        {
            var stationIndexes = new Dictionary<int, List<int>>();
            for (var i = 0; i < me.Stations.Count; i++)
            {
                if (!stationIndexes.TryGetValue(me.Stations[i].Id, out var indexes))
                    stationIndexes[me.Stations[i].Id] = indexes = [];
                indexes.Add(i);
            }
            return stationIndexes;
        }
    }

    extension(IReadOnlyList<TrainDrawing> drawings)
    {
        /// <summary>
        /// The drawings in the order they are drawn: as built, except that the selected train comes last, so it
        /// is drawn on top of the trains it crosses.
        /// </summary>
        public IEnumerable<TrainDrawing> InDrawingOrder(int? selectedTrainId) =>
            selectedTrainId is { } id
                ? drawings.Where(d => d.Train.Id != id).Concat(drawings.Where(d => d.Train.Id == id))
                : drawings;
    }

    private static List<int> IndexesOf(IReadOnlyDictionary<int, List<int>> stationIndexes, OperationLocation station) =>
        stationIndexes.TryGetValue(station.Id, out var indexes) ? indexes : [];

    private static void AddLeg(List<TrainLeg> legs, Time from, Time to, StationTrack fromTrack, StationTrack toTrack, IEnumerable<(Offset Start, Offset End)> pieces)
    {
        var drawn = pieces.ToList();
        if (drawn.Count > 0) legs.Add(new TrainLeg(from, to, fromTrack, toTrack, drawn));
    }

    // Integer drawing units, written invariantly so a decimal comma never reaches the attribute.
    private static string HitPathOf(IEnumerable<TrainLeg> legs)
    {
        var path = new StringBuilder();
        foreach (var (start, end) in legs.SelectMany(leg => leg.Pieces))
        {
            if (path.Length > 0) path.Append(' ');
            path.Append(CultureInfo.InvariantCulture, $"M{start.X},{start.Y} L{end.X},{end.Y}");
        }
        return path.ToString();
    }
}
