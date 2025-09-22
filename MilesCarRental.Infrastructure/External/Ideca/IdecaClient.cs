using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using MilesCarRental.Application.Abstractions;
using MilesCarRental.Shared.DTOs.Geo;
using MilesCarRental.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MilesCarRental.Infrastructure.External.Ideca;

public sealed class IdecaClient : IIdecaClient
{
    private readonly HttpClient _httpClient;
    private readonly DBContext _dbContext;
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private DateTime _lastRequest = DateTime.MinValue;
    private readonly TimeSpan _minInterval = TimeSpan.FromMilliseconds(2000);

    public IdecaClient(HttpClient httpClient, DBContext dbContext)
    {
        _httpClient = httpClient;
        _dbContext = dbContext;
    }

    public async Task<List<LocalidadDto>> GetLocalidadesAsync(CancellationToken ct = default)
    {
        var where = "1=1";
        var url = $"arcgis/rest/services/ordenamientoterritorial/localidad/MapServer/0/query?where={Uri.EscapeDataString(where)}&outFields=LOCNOMBRE,LOCCODIGO,LOCAREA&outSR=4326&f=json";
        await ThrottleAsync(ct);
        using var response = await _httpClient.GetAsync(url, ct);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadFromJsonAsync<FeatureResponse<LocalidadAttributes>>(cancellationToken: ct);
        var items = json?.features?.Select(f => f.attributes).Where(a => a != null).Select(a => new LocalidadDto
        {
            Id = 0,
            Codigo = a!.LOCCODIGO ?? string.Empty,
            Nombre = a.LOCNOMBRE ?? string.Empty,
            CiudadId = 0,
            CiudadNombre = "Bogota"
        }).ToList() ?? new();
        return items;
    }

    public async Task<List<BarrioDto>> GetBarriosAsync(string? localidadCodigo = null, CancellationToken ct = default)
    {
        var result = new List<BarrioDto>();

        if (!string.IsNullOrWhiteSpace(localidadCodigo))
        {
            var localidad = await _dbContext.Localidads
                .FirstOrDefaultAsync(l => l.Codigo == localidadCodigo, ct);

            if (localidad != null)
            {
                var barrios = await GetBarriosByLocalidadUsingTwoStepsAsync(localidad.Codigo!, localidad.Nombre!, ct);
                result.AddRange(barrios);
            }

            return result;
        }

        var localidades = await _dbContext.Localidads
            .Where(l => !string.IsNullOrEmpty(l.Codigo))
            .OrderBy(l => l.Codigo)
            .ToListAsync(ct);

        foreach (var localidad in localidades)
        {
            try
            {
                var barrios = await GetBarriosByLocalidadUsingTwoStepsAsync(localidad.Codigo!, localidad.Nombre!, ct);
                result.AddRange(barrios);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error obteniendo barrios para localidad {localidad.Codigo}: {ex.Message}");
                // Log pero continúa con las siguientes localidades
                continue;
            }
        }

        return result;
    }

    public async Task<LocalidadDto?> GetLocalidadByCodeAsync(string codigo, CancellationToken ct = default)
    {
        var where = $"LOCCODIGO='{codigo}'";
        var url = $"arcgis/rest/services/ordenamientoterritorial/localidad/MapServer/0/query?where={Uri.EscapeDataString(where)}&outFields=LOCNOMBRE,LOCCODIGO,LOCAREA&outSR=4326&f=json";
        await ThrottleAsync(ct);
        using var response = await _httpClient.GetAsync(url, ct);
        if (!response.IsSuccessStatusCode) return null;
        var json = await response.Content.ReadFromJsonAsync<FeatureResponse<LocalidadAttributes>>(cancellationToken: ct);
        var attr = json?.features?.FirstOrDefault()?.attributes;
        if (attr == null) return null;
        return new LocalidadDto
        {
            Id = 0,
            Codigo = attr.LOCCODIGO ?? string.Empty,
            Nombre = attr.LOCNOMBRE ?? string.Empty,
            CiudadId = 0,
            CiudadNombre = "Bogota"
        };
    }

    private async Task<List<BarrioDto>> GetBarriosByLocalidadUsingTwoStepsAsync(string localidadCodigo, string localidadNombre, CancellationToken ct)
    {
        Console.WriteLine($"?? INICIANDO PROCESO 2-PASOS para {localidadNombre} (c�digo: {localidadCodigo})");

        var geometryData = await GetLocalidadGeometryDataAsync(localidadCodigo, ct);
        if (geometryData?.rings == null || !geometryData.rings.Any())
        {
            Console.WriteLine($"? No se obtuvo geometr�a v�lida para {localidadNombre}");
            return new List<BarrioDto>();
        }

        var barrios = await GetBarriosByGeometryIntersectionAsync(geometryData.rings, localidadCodigo, localidadNombre, ct);
        Console.WriteLine($"?? PROCESO COMPLETADO para {localidadNombre}: {barrios.Count} barrios encontrados");

        return barrios;
    }

    private async Task<LocalidadGeometryData?> GetLocalidadGeometryDataAsync(string localidadCodigo, CancellationToken ct)
    {
        // CORRECCI�N 1: Asegurar que el c�digo tenga siempre 2 d�gitos con padding de ceros
        var codigoPadded = localidadCodigo.PadLeft(2, '0');
        var where = $"LOCCODIGO='{codigoPadded}'";
        var url = $"arcgis/rest/services/Mapa_Referencia/Mapa_Referencia/MapServer/48/query?where={Uri.EscapeDataString(where)}&outFields=LOCCODIGO,LOCNOMBRE&returnGeometry=true&f=json";

        Console.WriteLine($"?? PASO 1: Buscando geometr�a para localidad c�digo {codigoPadded}");
        Console.WriteLine($"?? URL: {url}");

        await ThrottleAsync(ct);
        using var response = await _httpClient.GetAsync(url, ct);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadFromJsonAsync<LocalidadGeometryResponse>(cancellationToken: ct);
        var geometry = json?.features?.FirstOrDefault()?.geometry;

        if (geometry?.rings != null)
        {
            Console.WriteLine($"? PASO 1: Geometr�a obtenida - {geometry.rings.Count} rings con {geometry.rings.Sum(r => r.Count)} puntos totales");
        }
        else
        {
            Console.WriteLine($"? PASO 1: No se obtuvo geometr�a v�lida para c�digo {codigoPadded}");
        }

        return geometry;
    }

    private async Task<List<BarrioDto>> GetBarriosByGeometryIntersectionAsync(List<List<List<double>>> rings, string localidadCodigo, string localidadNombre, CancellationToken ct)
    {
        var url = "arcgis/rest/services/Mapa_Referencia/Mapa_Referencia/MapServer/37/query";

        // CORRECCI�N 2: Construcci�n completa de geometr�a JSON con spatialReference
        var geometryJson = System.Text.Json.JsonSerializer.Serialize(new
        {
            rings = rings,
            spatialReference = new { wkid = 4326 }
        });

        Console.WriteLine($"?? PASO 2: Buscando barrios para {localidadNombre} (c�digo: {localidadCodigo})");
        Console.WriteLine($"?? Geometry JSON length: {geometryJson.Length} chars");
        Console.WriteLine($"?? Geometry preview: {geometryJson.Substring(0, Math.Min(150, geometryJson.Length))}...");

        var formContent = new List<KeyValuePair<string, string>>
        {
            new("where", "1=1"),
            new("geometry", geometryJson),
            new("geometryType", "esriGeometryPolygon"),
            new("inSR", "4326"),
            new("spatialRel", "esriSpatialRelIntersects"),
            new("outFields", "SCACODIGO,SCANOMBRE,SCATIPO"),
            new("returnGeometry", "true"),
            new("outSR", "4326"),
            new("f", "geojson")
        };

        await ThrottleAsync(ct);
        using var content = new FormUrlEncodedContent(formContent);
        using var response = await _httpClient.PostAsync(url, content, ct);
        response.EnsureSuccessStatusCode();

        var jsonString = await response.Content.ReadAsStringAsync(ct);
        Console.WriteLine($"?? Respuesta PASO 2: {jsonString.Length} chars");

        GeoJsonResponse? geoJson = null;
        try
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                NumberHandling = JsonNumberHandling.AllowReadingFromString
            };
            geoJson = System.Text.Json.JsonSerializer.Deserialize<GeoJsonResponse>(jsonString, options);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error deserializando respuesta GeoJSON para {localidadNombre}: {ex.Message}");
            return new List<BarrioDto>();
        }

        var result = new List<BarrioDto>();
        if (geoJson?.features != null)
        {
            Console.WriteLine($"? PASO 2: Encontrados {geoJson.features.Count} barrios para {localidadNombre}");
            Console.WriteLine($"?? Primeros 5 barrios: {string.Join(", ", geoJson.features.Take(5).Select(f => f.properties?.SCANOMBRE ?? "SIN_NOMBRE"))}");

            foreach (var feature in geoJson.features)
            {
                if (feature.properties != null && !string.IsNullOrWhiteSpace(feature.properties.SCANOMBRE))
                {
                    result.Add(new BarrioDto
                    {
                        Id = 0,
                        Codigo = feature.properties.SCACODIGO ?? string.Empty,
                        Nombre = feature.properties.SCANOMBRE ?? string.Empty,
                        LocalidadId = 0,
                        LocalidadNombre = localidadNombre
                    });
                }
            }

            Console.WriteLine($"? PASO 2: {result.Count} barrios v�lidos procesados para {localidadNombre}");
        }
        else
        {
            Console.WriteLine($"? PASO 2: No se encontraron barrios para {localidadNombre} o respuesta inv�lida");
        }

        return result;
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

    private sealed class FeatureResponse<T>
    {
        public List<Feature<T>>? features { get; set; }
    }

    private sealed class Feature<T>
    {
        public T? attributes { get; set; }
    }

    private sealed class LocalidadAttributes
    {
        public string? LOCNOMBRE { get; set; }
        public string? LOCCODIGO { get; set; }
        public double? LOCAREA { get; set; }
    }

    private sealed class LocalidadGeometryResponse
    {
        public List<LocalidadGeometryFeature>? features { get; set; }
    }

    private sealed class LocalidadGeometryFeature
    {
        public LocalidadAttributes? attributes { get; set; }
        public LocalidadGeometryData? geometry { get; set; }
    }

    private sealed class LocalidadGeometryData
    {
        public List<List<List<double>>>? rings { get; set; }
    }

    private sealed class GeoJsonResponse
    {
        public List<GeoJsonFeature>? features { get; set; }
    }

    private sealed class GeoJsonFeature
    {
        public BarrioGeoProperties? properties { get; set; }
        public GeoJsonGeometry? geometry { get; set; }
    }

    private sealed class BarrioGeoProperties
    {
        public string? SCACODIGO { get; set; }
        public string? SCANOMBRE { get; set; }
        public object? SCATIPO { get; set; } // Puede ser string, int o null
    }

    private sealed class GeoJsonGeometry
    {
        public string? type { get; set; }
        public object? coordinates { get; set; } // Cambiar a object para manejar diferentes tipos
    }
}