using Tellurian.Trains.Models.Timetables;
using Tellurian.Trains.Planning.Timetables;

namespace Tellurian.Trains.Planning.Components.Scheduling;

public static class GraphScheduleExtensionsForTimeHandles
{
    /// <summary>The side of a time handle's square, in drawing units (CSS pixels on screen).</summary>
    public const int HandleSize = 8;

    extension(GraphSchedule me)
    {
        /// <summary>
        /// A handle at every arrival and departure of the train that the graph shows: at each call on a track of
        /// the graph, including the origin's arrival (the start of the loco driver's duty) and the destination's
        /// departure (the end of duty), as far as the time lies inside the visible window.
        /// </summary>
        /// <param name="train">The train, normally the selected one.</param>
        public IReadOnlyList<TimeHandle> TimeHandles(Train train)
        {
            List<TimeHandle> handles = [];
            foreach (var call in train.CallsInRunOrder)
            {
                for (var stationIndex = 0; stationIndex < me.Stations.Count; stationIndex++)
                {
                    if (me.Stations[stationIndex].Id != call.Track.Station.Id) continue;
                    var trackIndex = Array.IndexOf(me.StationTracks[stationIndex], call.Track);
                    if (trackIndex < 0) continue;
                    foreach (var kind in (ReadOnlySpan<CallTimeKind>)[CallTimeKind.Arrival, CallTimeKind.Departure])
                    {
                        var time = kind == CallTimeKind.Arrival ? call.Arrival : call.Departure;
                        if (!me.IsTimeVisible(time.Value)) continue;
                        handles.Add(new TimeHandle(call, kind, stationIndex, trackIndex, me.MinuteAt(stationIndex, trackIndex, time.Value)));
                    }
                }
            }
            return handles;
        }

        /// <summary>
        /// The square of a handle whose time lies at <paramref name="point"/>. An arrival handle ends at its time
        /// and a departure handle starts at it, along the time axis, so the two handles of a call never cover each
        /// other, not even when the train passes without stopping and both times are the same.
        /// </summary>
        /// <param name="kind">Whether the handle is an arrival or a departure.</param>
        /// <param name="point">Where its time lies.</param>
        public HandleBox HandleBoxAt(CallTimeKind kind, Offset point)
        {
            var along = kind == CallTimeKind.Arrival ? -HandleSize : 0;
            const int across = -HandleSize / 2;
            return me.AxisDirection == TimeAxisDirection.Vertical
                ? new HandleBox(point.X + across, point.Y + along, HandleSize)
                : new HandleBox(point.X + along, point.Y + across, HandleSize);
        }

        /// <summary>A point moved along the time axis by whole minutes, in drawing units.</summary>
        /// <param name="point">The point.</param>
        /// <param name="minutes">How far; negative is earlier.</param>
        public Offset AlongTimeAxis(Offset point, int minutes)
        {
            var distance = minutes * me.GraphSettings.MinuteSpacing;
            return me.AxisDirection == TimeAxisDirection.Vertical ? point with { Y = point.Y + distance } : point with { X = point.X + distance };
        }

        /// <summary>
        /// How many whole minutes a pointer moved by (<paramref name="dx"/>, <paramref name="dy"/>) drawing units
        /// stands for: only the movement along the time axis counts.
        /// </summary>
        public int MinutesAlongTimeAxis(double dx, double dy) =>
            (int)Math.Round((me.AxisDirection == TimeAxisDirection.Vertical ? dy : dx) / Math.Max(1, me.GraphSettings.MinuteSpacing));
    }
}
