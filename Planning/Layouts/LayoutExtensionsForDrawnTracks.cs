namespace Tellurian.Trains.Planning.Layouts;

/// <summary>How far the station tracks of a layout are linked to the tracks drawn in its layout drawing.</summary>
public static class LayoutExtensionsForDrawnTracks
{
    extension(Layout layout)
    {
        /// <summary>
        /// Each location by name with what is missing in the layout drawing; empty for a layout that has no drawn tracks at all,
        /// such as one entered by hand.
        /// </summary>
        public IReadOnlyList<DrawnTracksStatus> DrawnTracks()
        {
            if (layout.TrackPlans.Count == 0) return [];
            var plans = layout.TrackPlans.ToDictionary(plan => plan.LocationId);
            return [.. layout.OperationLocations
                .OrderBy(location => location.Name, StringComparer.CurrentCulture)
                .Select(location => StatusOf(location, plans.GetValueOrDefault(location.Id)))];
        }
    }

    private static DrawnTracksStatus StatusOf(OperationLocation location, TrackPlan? plan)
    {
        if (plan is null) return new(location);
        var tracks = location.Tracks.Where(track => track.IsScheduled).OrderBy(track => track.DisplayOrder).ToList();
        var neighbourIds = plan.Exits.Select(exit => exit.NeighbourId).OfType<int>().Distinct().ToList();
        return new(location)
        {
            IsDrawn = true,
            NotLinked = [.. tracks.Where(track => !plan.HasTrack(track.Id))],
            WithoutWayToALine = [.. tracks.Where(track => plan.HasTrack(track.Id) && neighbourIds.TrueForAll(id => plan.IsReachable(track.Id, id) == false))],
        };
    }
}
