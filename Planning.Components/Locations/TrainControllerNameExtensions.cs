using System.Globalization;
using Tellurian.Trains.Models.Timetables;

namespace Tellurian.Trains.Planning.Components.Locations;

/// <summary>
/// The name a new train controller is given before the planner names it.
/// </summary>
public static class TrainControllerNameExtensions
{
    extension(Timetable timetable)
    {
        /// <summary>
        /// "<paramref name="prefix"/> n", with n one above the highest number any controller named that way has, so a
        /// name freed by deleting a controller is not handed out again while a later one is still in use.
        /// </summary>
        /// <param name="prefix">The translated word for a train controller.</param>
        public string NextTrainControllerName(string prefix)
        {
            var start = $"{prefix} ";
            var highest = timetable.TrainControllers
                .Select(controller => controller.Name)
                .Where(name => name.StartsWith(start, StringComparison.CurrentCulture))
                .Select(name => int.TryParse(name.AsSpan(start.Length), NumberStyles.None, CultureInfo.CurrentCulture, out var number) ? number : 0)
                .DefaultIfEmpty(0)
                .Max();
            return $"{start}{highest + 1}";
        }
    }
}
