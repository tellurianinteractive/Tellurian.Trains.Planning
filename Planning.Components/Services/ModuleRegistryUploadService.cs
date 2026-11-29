using System.Net.Http.Headers;
using System.Text;

namespace Tellurian.Trains.Planning.Components.Services;

/// <summary>
/// Sends an exported plan (JSON) to the ModuleRegistry web API, which converts and distributes it
/// as a SQLite database for on-premise dispatch applications (see Requirements Specification §5.5).
/// The endpoint contract is provisional until the service exists: the JSON is POSTed to the
/// configured URL with the API key as a bearer token.
/// </summary>
public sealed class ModuleRegistryUploadService(HttpClient http)
{
    /// <summary>The endpoint configured in the Integration settings, or <c>null</c> when it is missing or not an absolute address.</summary>
    /// <param name="configured">The configured address, as text.</param>
    public static Uri? EndpointOf(string? configured) =>
        !string.IsNullOrWhiteSpace(configured) && Uri.TryCreate(configured, UriKind.Absolute, out var endpoint) ? endpoint : null;

    /// <summary>
    /// POSTs the plan JSON to the configured ModuleRegistry URL. Never throws — network and
    /// non-success responses are returned as a failed <see cref="ModuleRegistryUploadResult"/>.
    /// </summary>
    /// <param name="endpoint">The ModuleRegistry endpoint (see <see cref="EndpointOf"/>), or <c>null</c> when none is configured.</param>
    /// <param name="apiKey">The API key, sent as a bearer token when present.</param>
    /// <param name="json">The serialised plan.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task<ModuleRegistryUploadResult> UploadJsonAsync(Uri? endpoint, string? apiKey, string json, CancellationToken cancellationToken = default)
    {
        if (endpoint is null)
            return new(false, "MissingUrl");

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            if (!string.IsNullOrWhiteSpace(apiKey))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

            using var response = await http.SendAsync(request, cancellationToken);
            return response.IsSuccessStatusCode
                ? new(true, "UploadSucceeded")
                : new(false, $"{(int)response.StatusCode} {response.ReasonPhrase}");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidOperationException)
        {
            return new(false, ex.Message);
        }
    }
}
