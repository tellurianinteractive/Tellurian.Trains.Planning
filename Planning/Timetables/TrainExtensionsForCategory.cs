using Tellurian.Trains.Models.Timetables;

namespace Tellurian.Trains.Planning.Timetables;

/// <summary>
/// Giving a train another category, the same way wherever it is done: in the Trains tab or from a train's menu in the
/// graphical timetable.
/// </summary>
/// <remarks>
/// It belongs with <see cref="Train"/> in the Models repository and should move there with its next release.
/// </remarks>
public static class TrainExtensionsForCategory
{
    extension(Train train)
    {
        /// <summary>
        /// Gives the train <paramref name="category"/>, or no category when it is null, keeping the category and its
        /// id in step.
        /// </summary>
        /// <param name="category">The category, or null for none.</param>
        public void SetCategory(TrainCategory? category)
        {
            train.Category = category;
            train.CategoryId = category?.Id;
        }
    }
}
