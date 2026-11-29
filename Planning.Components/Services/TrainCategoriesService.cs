using Tellurian.Trains.Models.Timetables;

namespace Tellurian.Trains.Planning.Components.Services;

public sealed class TrainCategoriesService(HttpClient http) : ITrainCategoriesService
{
    private static readonly Uri SeedFile = new("_content/Tellurian.Trains.Planning.Components/data/TrainCategories.csv", UriKind.Relative);

    public async Task<IReadOnlyList<TrainCategory>> GetAllTrainCategoriesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var csv = await http.GetStringAsync(SeedFile, cancellationToken);
            var categories = new List<TrainCategory>();
            bool isHeader = true;
            foreach (var line in csv.Split('\n', StringSplitOptions.RemoveEmptyEntries))
            {
                if (isHeader) { isHeader = false; continue; }
                var fields = line.Trim().Split(',');
                if (fields.Length < 7) continue;
                categories.Add(new TrainCategory
                {
                    Id = NextId,
                    Name = fields[0],
                    Prefix = fields[1],
                    Suffix = fields[2],
                    Content = TrainContent.From(bool.Parse(fields[3]), bool.Parse(fields[4])),
                    IsShunting = bool.Parse(fields[5]),
                    Color = fields[6]
                });
            }
            return categories;
        }
        catch (Exception exception) when ((exception is HttpRequestException or FormatException or TaskCanceledException) && !cancellationToken.IsCancellationRequested)
        {
            return [];
        }
    }

    private static int _nextId = -2000;
    private static int NextId => Interlocked.Decrement(ref _nextId);
}
