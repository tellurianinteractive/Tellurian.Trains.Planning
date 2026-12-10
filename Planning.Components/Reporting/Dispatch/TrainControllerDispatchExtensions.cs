using System.Globalization;
using Tellurian.Trains.Models.Timetables;

namespace Tellurian.Trains.Planning.Components.Reporting.Dispatch;

/// <summary>
/// Which train controllers get a dispatch list of their own in the reports, and the language it is printed in.
/// </summary>
public static class TrainControllerDispatchExtensions
{
    extension(Timetable timetable)
    {
        /// <summary>
        /// The train controllers whose dispatch list is printed, in catalogue order: those with a list of their own
        /// (<c>TrainControllersWithDispatchListOfTheirOwn</c>) that work at least one location. A controller who
        /// works nothing would only hand somebody an empty sheet.
        /// </summary>
        public IReadOnlyList<TrainController> TrainControllersWithPrintedDispatchList =>
            [.. timetable.TrainControllersWithDispatchListOfTheirOwn.Where(controller => timetable.LocationsWorkedBy(controller).Count > 0)];

        /// <summary>
        /// The culture to print <paramref name="controller"/>'s dispatch list in: that of the first location it
        /// works (<c>location.ReportCulture</c>), since the controller works the line those locations lie on;
        /// else the layout's default. Always the default where reports are not printed in local languages.
        /// </summary>
        /// <param name="controller">The train controller.</param>
        /// <param name="isAvailable">Whether reports can be printed in a two-letter language.</param>
        public CultureInfo ReportCultureOf(TrainController controller, Func<string, bool> isAvailable) =>
            timetable.LocationsWorkedBy(controller) is [var first, ..]
                ? first.ReportCulture(timetable, isAvailable)
                : timetable.DefaultReportCulture;
    }
}
