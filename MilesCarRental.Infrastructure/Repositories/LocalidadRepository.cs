using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MilesCarRental.Application.Abstractions;
using MilesCarRental.Domain.Geo.Repositories;
using MilesCarRental.Infrastructure.Persistence;
using DLocalidad = MilesCarRental.Domain.Geo.Entities.Localidad;
using DCiudad = MilesCarRental.Domain.Geo.Entities.Ciudad;

namespace MilesCarRental.Infrastructure.Repositories;

public sealed class LocalidadRepository : ILocalidadRepository
{
    private readonly DBContext _db;
    private readonly IIdecaClient _idecaClient;
    private readonly ILogger<LocalidadRepository> _logger;

    public LocalidadRepository(DBContext db, IIdecaClient idecaClient, ILogger<LocalidadRepository> logger)
    {
        _db = db;
        _idecaClient = idecaClient;
        _logger = logger;
    }

    public async Task<List<DLocalidad>> SearchAsync(string? query, CancellationToken ct = default)
    {
        _logger.LogInformation("🔍 Buscando localidades con query: '{Query}'", query ?? "null");
        
        // Primero intentar buscar en la base de datos
        var q = _db.Localidads.AsNoTracking().Include(l => l.Ciudad).AsQueryable();
        if (!string.IsNullOrWhiteSpace(query))
        {
            var like = query.Trim().ToLower();
            q = q.Where(l => l.Nombre.ToLower().Contains(like) || (l.Codigo != null && l.Codigo.ToLower().Contains(like)));
        }
        var dbItems = await q.OrderBy(l => l.Nombre).Take(100).ToListAsync(ct);
        
        _logger.LogInformation("📊 Encontradas {Count} localidades en base de datos", dbItems.Count);
        
        // Si no hay datos en DB, usar API externa y guardar
        if (dbItems.Count == 0)
        {
            _logger.LogInformation("🌐 No hay datos en DB, consultando API de IDECA");
            try
            {
                var idecaItems = await _idecaClient.GetLocalidadesAsync(ct);
                _logger.LogInformation("📥 Obtenidas {Count} localidades de IDECA", idecaItems.Count);
                
                // Guardar datos en la base de datos para futuras consultas
                await SaveLocalidadesToDatabase(idecaItems, ct);
                
                var filteredItems = idecaItems.AsQueryable();
                if (!string.IsNullOrWhiteSpace(query))
                {
                    var like = query.Trim().ToLower();
                    filteredItems = filteredItems.Where(l => l.Nombre.ToLower().Contains(like) || l.Codigo.ToLower().Contains(like));
                }
                
                return filteredItems.Take(100).Select(l => new DLocalidad
                {
                    Id = 0, // ID temporal para respuesta inmediata
                    CiudadId = 1, // Bogotá
                    Codigo = l.Codigo,
                    Nombre = l.Nombre,
                    CacheEntityId = null,
                    Activo = true,
                    Ciudad = new DCiudad { Id = 1, Nombre = "Bogotá", Codigo = "11001", PaisId = 1 }
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error consultando API de IDECA");
                return new List<DLocalidad>();
            }
        }
        
        return dbItems.Select(l => new DLocalidad
        {
            Id = l.Id,
            CiudadId = l.CiudadId,
            Codigo = l.Codigo ?? string.Empty,
            Nombre = l.Nombre,
            CacheEntityId = l.CacheEntityId,
            Activo = l.Activo,
            Ciudad = new DCiudad { Id = l.Ciudad?.Id ?? l.CiudadId, Nombre = l.Ciudad?.Nombre ?? string.Empty, Codigo = l.Ciudad?.Codigo ?? string.Empty, PaisId = l.Ciudad?.PaisId ?? 0 }
        }).ToList();
    }

    private async Task SaveLocalidadesToDatabase(List<MilesCarRental.Shared.DTOs.Geo.LocalidadDto> localidades, CancellationToken ct)
    {
        try
        {
            _logger.LogInformation("💾 Guardando {Count} localidades en base de datos", localidades.Count);
            
            // Verificar si existe la ciudad Bogotá
            var bogota = await _db.Ciudads.FirstOrDefaultAsync(c => c.Codigo == "11001", ct);
            if (bogota == null)
            {
                // Crear país Colombia si no existe
                var colombia = await _db.Pais.FirstOrDefaultAsync(p => p.CodigoIso2 == "CO", ct);
                if (colombia == null)
                {
                    colombia = new MilesCarRental.Infrastructure.Persistence.Pai
                    {
                        CodigoIso2 = "CO",
                        Nombre = "Colombia"
                    };
                    _db.Pais.Add(colombia);
                    await _db.SaveChangesAsync(ct);
                }

                // Crear ciudad Bogotá
                bogota = new MilesCarRental.Infrastructure.Persistence.Ciudad
                {
                    Codigo = "11001",
                    Nombre = "Bogotá",
                    PaisId = colombia.Id
                };
                _db.Ciudads.Add(bogota);
                await _db.SaveChangesAsync(ct);
            }

            // Insertar localidades que no existan
            var existingCodes = await _db.Localidads.Where(l => l.CiudadId == bogota.Id).Select(l => l.Codigo).ToListAsync(ct);
            var newLocalidades = localidades.Where(l => !existingCodes.Contains(l.Codigo)).ToList();
            
            if (newLocalidades.Any())
            {
                var entitiesToAdd = newLocalidades.Select(l => new MilesCarRental.Infrastructure.Persistence.Localidad
                {
                    Codigo = l.Codigo,
                    Nombre = l.Nombre,
                    CiudadId = bogota.Id,
                    Activo = true,
                    CreatedAt = DateTime.UtcNow
                }).ToList();

                _db.Localidads.AddRange(entitiesToAdd);
                await _db.SaveChangesAsync(ct);
                _logger.LogInformation("✅ Guardadas {Count} nuevas localidades en base de datos", newLocalidades.Count);
            }
            else
            {
                _logger.LogInformation("ℹ️ Todas las localidades ya existen en base de datos");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Error guardando localidades en base de datos");
        }
    }

    public async Task<DLocalidad?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var l = await _db.Localidads.AsNoTracking().Include(x => x.Ciudad).FirstOrDefaultAsync(x => x.Id == id, ct);
        if (l is null) return null;
        return new DLocalidad
        {
            Id = l.Id,
            CiudadId = l.CiudadId,
            Codigo = l.Codigo ?? string.Empty,
            Nombre = l.Nombre,
            CacheEntityId = l.CacheEntityId,
            Activo = l.Activo,
            Ciudad = new DCiudad { Id = l.Ciudad?.Id ?? l.CiudadId, Nombre = l.Ciudad?.Nombre ?? string.Empty, Codigo = l.Ciudad?.Codigo ?? string.Empty, PaisId = l.Ciudad?.PaisId ?? 0 }
        };
    }

    public async Task<DLocalidad?> FindByPointAsync(double lat, double lon, CancellationToken ct = default)
    {
        var gf = NetTopologySuite.NtsGeometryServices.Instance.CreateGeometryFactory(srid: 4326);
        var p = gf.CreatePoint(new NetTopologySuite.Geometries.Coordinate(lon, lat));
        var l = await _db.Localidads.AsNoTracking().Include(x => x.Ciudad).FirstOrDefaultAsync(x => x.Geom != null && x.Geom.Contains(p), ct);
        if (l is null) return null;
        return new DLocalidad
        {
            Id = l.Id,
            CiudadId = l.CiudadId,
            Codigo = l.Codigo ?? string.Empty,
            Nombre = l.Nombre,
            CacheEntityId = l.CacheEntityId,
            Activo = l.Activo,
            Ciudad = new DCiudad { Id = l.Ciudad?.Id ?? l.CiudadId, Nombre = l.Ciudad?.Nombre ?? string.Empty, Codigo = l.Ciudad?.Codigo ?? string.Empty, PaisId = l.Ciudad?.PaisId ?? 0 }
        };
    }
}
