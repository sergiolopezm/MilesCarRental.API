using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MilesCarRental.Application.Abstractions;
using MilesCarRental.Domain.Geo.Repositories;
using MilesCarRental.Infrastructure.Persistence;
using DBarrio = MilesCarRental.Infrastructure.Persistence.Barrio;
using DLocalidad = MilesCarRental.Domain.Geo.Entities.Localidad;
using DBarrioDomain = MilesCarRental.Domain.Geo.Entities.Barrio;
using DCiudad = MilesCarRental.Domain.Geo.Entities.Ciudad;

namespace MilesCarRental.Infrastructure.Repositories;

public sealed class BarrioRepository : IBarrioRepository
{
    private readonly DBContext _db;
    private readonly IIdecaClient _idecaClient;
    private readonly ILogger<BarrioRepository> _logger;

    public BarrioRepository(DBContext db, IIdecaClient idecaClient, ILogger<BarrioRepository> logger)
    {
        _db = db;
        _idecaClient = idecaClient;
        _logger = logger;
    }

    public async Task<List<DBarrioDomain>> SearchAsync(string? query, int? localidadId = null, CancellationToken ct = default)
    {
        _logger.LogInformation("🔍 Buscando barrios con query: '{Query}', localidadId: {LocalidadId}", query ?? "null", localidadId);

        // Primero intentar buscar en la base de datos
        var q = _db.Barrios.AsNoTracking().Include(b => b.Localidad).ThenInclude(l => l.Ciudad).AsQueryable();
        if (localidadId.HasValue) q = q.Where(b => b.LocalidadId == localidadId.Value);
        if (!string.IsNullOrWhiteSpace(query))
        {
            var like = query.Trim().ToLower();
            q = q.Where(b => b.Nombre.ToLower().Contains(like) || (b.Codigo != null && b.Codigo.ToLower().Contains(like)));
        }
        var dbItems = await q.OrderBy(b => b.Nombre).Take(200).ToListAsync(ct);

        _logger.LogInformation("📊 Encontrados {Count} barrios en base de datos", dbItems.Count);

        // Si no hay datos en DB, usar API externa y guardar
        if (dbItems.Count == 0)
        {
            _logger.LogInformation("🌐 No hay barrios en DB, consultando API de IDECA");
            try
            {
                // CORRECCIÓN: Obtener datos completos de localidad
                string? localidadCodigo = null;
                string? localidadNombre = null;
                int localidadDbId = 0;

                if (localidadId.HasValue)
                {
                    var localidad = await _db.Localidads.FirstOrDefaultAsync(l => l.Id == localidadId.Value, ct);
                    if (localidad != null)
                    {
                        localidadCodigo = localidad.Codigo;
                        localidadNombre = localidad.Nombre;
                        localidadDbId = localidad.Id;
                    }
                }

                var idecaItems = await _idecaClient.GetBarriosAsync(localidadCodigo, ct);
                _logger.LogInformation("📥 Obtenidos {Count} barrios de IDECA", idecaItems.Count);

                // CLAVE: Si tenemos localidadId específico, TODOS los barrios van a esa localidad
                if (localidadId.HasValue && localidadDbId > 0)
                {
                    await SaveBarriosToSpecificLocalidad(idecaItems, localidadDbId, ct);
                }
                else
                {
                    // Solo si no hay localidad específica, hacer mapeo automático
                    await SaveBarriosWithAutomaticMapping(idecaItems, ct);
                }

                var filteredItems = idecaItems.AsQueryable();
                if (!string.IsNullOrWhiteSpace(query))
                {
                    var like = query.Trim().ToLower();
                    filteredItems = filteredItems.Where(b => b.Nombre.ToLower().Contains(like) || b.Codigo.ToLower().Contains(like));
                }

                return filteredItems.Take(200).Select(b => new DBarrioDomain
                {
                    Id = 0, // ID temporal para respuesta inmediata
                    LocalidadId = localidadDbId,
                    Codigo = b.Codigo,
                    Nombre = b.Nombre,
                    CacheEntityId = null,
                    Activo = true,
                    Localidad = new DLocalidad
                    {
                        Id = localidadDbId,
                        Codigo = localidadCodigo ?? "TEMP",
                        Nombre = localidadNombre ?? b.LocalidadNombre,
                        CacheEntityId = null,
                        Activo = true,
                        Ciudad = new DCiudad { Id = 0, PaisId = 1, Codigo = "BOG", Nombre = "Bogotá" }
                    }
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error consultando API de IDECA para localidad {LocalidadId}", localidadId);
                return new List<DBarrioDomain>();
            }
        }

        // Mapear resultados de BD
        return dbItems.Select(b => new DBarrioDomain
        {
            Id = b.Id,
            LocalidadId = b.LocalidadId,
            Codigo = b.Codigo ?? string.Empty,
            Nombre = b.Nombre,
            CacheEntityId = b.CacheEntityId,
            Activo = b.Activo,
            Localidad = b.Localidad != null ? new DLocalidad
            {
                Id = b.Localidad.Id,
                Codigo = b.Localidad.Codigo ?? string.Empty,
                Nombre = b.Localidad.Nombre,
                CacheEntityId = b.Localidad.CacheEntityId,
                Activo = b.Localidad.Activo,
                Ciudad = b.Localidad.Ciudad != null ? new DCiudad
                {
                    Id = b.Localidad.Ciudad.Id,
                    PaisId = b.Localidad.Ciudad.PaisId,
                    Codigo = b.Localidad.Ciudad.Codigo ?? string.Empty,
                    Nombre = b.Localidad.Ciudad.Nombre
                } : null
            } : null
        }).ToList();
    }

    // MÉTODO CLAVE: Cuando sabemos exactamente a qué localidad van los barrios
    private async Task SaveBarriosToSpecificLocalidad(List<MilesCarRental.Shared.DTOs.Geo.BarrioDto> barrios, int localidadId, CancellationToken ct)
    {
        try
        {
            var localidad = await _db.Localidads.FirstOrDefaultAsync(l => l.Id == localidadId, ct);
            if (localidad == null)
            {
                _logger.LogError("❌ Localidad ID {LocalidadId} no encontrada", localidadId);
                return;
            }

            _logger.LogInformation("🎯 Guardando {Count} barrios específicamente en localidad: {Localidad} (ID: {Id}, Código: {Codigo})",
                barrios.Count, localidad.Nombre, localidad.Id, localidad.Codigo);

            // Verificar barrios existentes para evitar duplicados
            var existingCodes = await _db.Barrios
                .Where(b => b.LocalidadId == localidadId)
                .Select(b => b.Codigo)
                .ToListAsync(ct);

            var newBarrios = barrios
                .Where(b => !string.IsNullOrWhiteSpace(b.Codigo) &&
                           !string.IsNullOrWhiteSpace(b.Nombre) &&
                           !existingCodes.Contains(b.Codigo))
                .ToList();

            _logger.LogInformation("📊 Localidad {LocalidadNombre}: {ExistingCount} barrios existentes, {NewCount} nuevos para insertar",
                localidad.Nombre, existingCodes.Count, newBarrios.Count);

            if (newBarrios.Any())
            {
                var entitiesToAdd = newBarrios.Select(b => new MilesCarRental.Infrastructure.Persistence.Barrio
                {
                    Codigo = b.Codigo,
                    Nombre = b.Nombre,
                    LocalidadId = localidadId, // SIEMPRE la localidad específica
                    Activo = true,
                    CreatedAt = DateTime.UtcNow
                }).ToList();

                _db.Barrios.AddRange(entitiesToAdd);
                await _db.SaveChangesAsync(ct);

                _logger.LogInformation("✅ Guardados {Count} barrios en localidad {LocalidadNombre}",
                    newBarrios.Count, localidad.Nombre);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error guardando barrios en localidad específica {LocalidadId}", localidadId);
            throw;
        }
    }

    // MÉTODO PARA MAPEO AUTOMÁTICO: Solo usa nombres exactos de la BD
    private async Task SaveBarriosWithAutomaticMapping(List<MilesCarRental.Shared.DTOs.Geo.BarrioDto> barrios, CancellationToken ct)
    {
        try
        {
            _logger.LogInformation("🔄 Guardando {Count} barrios con mapeo automático por nombres", barrios.Count);

            // Cargar todas las localidades para mapeo
            var localidadesBD = await _db.Localidads.ToListAsync(ct);

            _logger.LogInformation("🗺️ Localidades disponibles en BD: {Localidades}",
                string.Join(", ", localidadesBD.Select(l => $"'{l.Nombre}' (Código: {l.Codigo}, ID: {l.Id})")));

            // Mapeo automático por nombre de localidad de la API
            var barriosPorLocalidad = barrios.GroupBy(b => b.LocalidadNombre);

            foreach (var grupo in barriosPorLocalidad)
            {
                var nombreLocalidadApi = grupo.Key;
                var barriosGrupo = grupo.ToList();

                _logger.LogInformation("🏢 Procesando localidad de API: '{LocalidadAPI}' con {Count} barrios",
                    nombreLocalidadApi, barriosGrupo.Count);

                // SOLO búsqueda exacta por nombre - SIN mapeos manuales
                var localidad = localidadesBD.FirstOrDefault(l =>
                    string.Equals(l.Nombre.Trim(), nombreLocalidadApi.Trim(), StringComparison.OrdinalIgnoreCase));

                if (localidad == null)
                {
                    _logger.LogWarning("⚠️ No se encontró localidad exacta para '{LocalidadNombre}' en BD. Opciones disponibles: {Opciones}",
                        nombreLocalidadApi, string.Join(", ", localidadesBD.Select(l => l.Nombre)));
                    continue;
                }

                _logger.LogInformation("✅ Localidad mapeada: '{LocalidadAPI}' → {LocalidadBD} (código: {Codigo}, ID: {Id})",
                    nombreLocalidadApi, localidad.Nombre, localidad.Codigo, localidad.Id);

                await SaveBarriosToSpecificLocalidad(barriosGrupo, localidad.Id, ct);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error en mapeo automático de barrios");
            // No relanzar la excepción para que las otras localidades puedan procesarse
        }
    }

    public async Task<DBarrioDomain?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var item = await _db.Barrios.AsNoTracking()
            .Include(b => b.Localidad)
            .ThenInclude(l => l.Ciudad)
            .FirstOrDefaultAsync(b => b.Id == id, ct);

        if (item == null) return null;

        return new DBarrioDomain
        {
            Id = item.Id,
            LocalidadId = item.LocalidadId,
            Codigo = item.Codigo ?? string.Empty,
            Nombre = item.Nombre,
            CacheEntityId = item.CacheEntityId,
            Activo = item.Activo,
            Localidad = item.Localidad != null ? new DLocalidad
            {
                Id = item.Localidad.Id,
                Codigo = item.Localidad.Codigo ?? string.Empty,
                Nombre = item.Localidad.Nombre,
                CacheEntityId = item.Localidad.CacheEntityId,
                Activo = item.Localidad.Activo,
                Ciudad = item.Localidad.Ciudad != null ? new DCiudad
                {
                    Id = item.Localidad.Ciudad.Id,
                    PaisId = item.Localidad.Ciudad.PaisId,
                    Codigo = item.Localidad.Ciudad.Codigo ?? string.Empty,
                    Nombre = item.Localidad.Ciudad.Nombre
                } : null
            } : null
        };
    }

    public async Task<DBarrioDomain?> FindByPointAsync(double lat, double lon, CancellationToken ct = default)
    {
        _logger.LogInformation("🌍 Buscando barrio por coordenadas: lat={Lat}, lon={Lon}", lat, lon);

        // TODO: Implementar búsqueda por coordenadas usando API geoespacial
        _logger.LogWarning("⚠️ Búsqueda por coordenadas no implementada aún");
        await Task.CompletedTask;
        return null;
    }

    public async Task<List<DBarrioDomain>> GetBarriosByLocalidadIdAsync(int localidadId, CancellationToken ct = default)
    {
        _logger.LogInformation("🏢 Obteniendo todos los barrios de localidad ID: {LocalidadId}", localidadId);
        return await SearchAsync(null, localidadId, ct);
    }

    public async Task<List<DBarrioDomain>> GetByLocalidadCodigoAsync(string localidadCodigo, CancellationToken ct = default)
    {
        var localidad = await _db.Localidads.FirstOrDefaultAsync(l => l.Codigo == localidadCodigo, ct);
        if (localidad == null) return new List<DBarrioDomain>();

        return await SearchAsync(null, localidad.Id, ct);
    }
}