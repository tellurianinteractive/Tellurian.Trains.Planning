using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Tellurian.Trains.Models.Timetables;

namespace Tellurian.Trains.Planning.Components.Services;

public sealed partial class CompaniesService(HttpClient http) : ICompaniesService
{
    private static readonly Uri SeedFile = new("_content/Tellurian.Trains.Planning.Components/data/OperatingCompanies.json", UriKind.Relative);

    public async Task<IReadOnlyList<Company>> GetAllCompaniesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var records = await http.GetFromJsonAsync(SeedFile, CompaniesJsonContext.Default.IEnumerableCompanyRecord, cancellationToken) ?? [];
            // The seed file stores an ISO country code; the model references a country by its stable
            // Country.Id, so map the code through the catalogue (unknown codes become null).
            return [.. records.Select(r => new Company(r.Id, r.Name, r.Signature, Country.ByCountryCode(r.CountryCode ?? "")?.Id))];
        }
        catch (Exception exception) when ((exception is HttpRequestException or JsonException or NotSupportedException or TaskCanceledException) && !cancellationToken.IsCancellationRequested)
        {
            return [];
        }
    }

    // Mirrors the seed JSON shape, which predates the move from country code to country id.
    private sealed record CompanyRecord(int Id, string Name, string Signature, string? CountryCode);

    [JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
    [JsonSerializable(typeof(IEnumerable<CompanyRecord>))]
    private sealed partial class CompaniesJsonContext : JsonSerializerContext;
}
