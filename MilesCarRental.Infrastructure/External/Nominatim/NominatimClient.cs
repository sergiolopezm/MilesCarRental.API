using System.Net.Http.Json;
using MilesCarRental.Application.Abstractions;
using MilesCarRental.Shared.Constants;
using MilesCarRental.Shared.DTOs.Geo;

namespace MilesCarRental.Infrastructure.External.Nominatim;

/// <summary>
/// Cliente Nominatim con throttling básico vía Delay entre requests y User-Agent propio.
/// </summary>
public sealed class NominatimClient : INominatimClient
{
    private readonly HttpClient _httpClient;
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private DateTime _lastRequest = DateTime.MinValue;
    private readonly TimeSpan _minInterval = TimeSpan.FromMilliseconds(1500);

    public NominatimClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        if (!_httpClient.DefaultRequestHeaders.UserAgent.Any())
        {
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(AppConstants.DefaultUserAgent);
        }
    }

    public async Task<List<GeocodingResultDto>> SearchAsync(string query, CancellationToken ct = default)
    {
        var encoded = Uri.EscapeDataString(query);
    var url = $"search?q={encoded}&format=jsonv2&limit=5&countrycodes=co&accept-language=es";
        await ThrottleAsync(ct);

        using var response = await _httpClient.GetAsync(url, ct);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadFromJsonAsync<List<NominatimModel>>(cancellationToken: ct) ?? new();
        return json
            .Where(x => x.lat != null && x.lon != null)
            .Select(x => new GeocodingResultDto
            {
                DisplayName = x.display_name ?? string.Empty,
                Lat = double.TryParse(x.lat, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var lat) ? lat : 0,
                Lon = double.TryParse(x.lon, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var lon) ? lon : 0
            })
            .ToList();
    }

    public async Task<GeocodingResultDto?> ReverseAsync(double lat, double lon, CancellationToken ct = default)
    {
        var url = $"reverse?lat={lat.ToString(System.Globalization.CultureInfo.InvariantCulture)}&lon={lon.ToString(System.Globalization.CultureInfo.InvariantCulture)}&format=jsonv2";
        await ThrottleAsync(ct);
        using var response = await _httpClient.GetAsync(url, ct);
        if (!response.IsSuccessStatusCode) return null;
        var json = await response.Content.ReadFromJsonAsync<NominatimReverseModel>(cancellationToken: ct);
        if (json == null) return null;
        return new GeocodingResultDto
        {
            DisplayName = json.display_name ?? string.Empty,
            Lat = json.lat,
            Lon = json.lon
        };
    }

    private async Task ThrottleAsync(CancellationToken ct)
    {
        await _semaphore.WaitAsync(ct);
        try
        {
            var elapsed = DateTime.UtcNow - _lastRequest;
            if (elapsed < _minInterval)
            {
                var delay = _minInterval - elapsed;
                if (delay > TimeSpan.Zero)
                    await Task.Delay(delay, ct);
            }
            _lastRequest = DateTime.UtcNow;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    // Modelos internos mínimos para deserializar Nominatim
    private sealed class NominatimModel
    {
        public string? display_name { get; set; }
        public string? lat { get; set; }
        public string? lon { get; set; }
    }

    private sealed class NominatimReverseModel
    {
        public string? display_name { get; set; }
        public double lat { get; set; }
        public double lon { get; set; }
    }
}
