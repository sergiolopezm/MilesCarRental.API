using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MilesCarRental.Shared.DTOs.Geo;

namespace MilesCarRental.Application.Abstractions;

/// <summary>
/// Cliente para consultar información de IDECA (localidades y barrios) ya adaptada a DTOs compartidos.
/// </summary>
public interface IIdecaClient
{
    Task<List<LocalidadDto>> GetLocalidadesAsync(CancellationToken ct = default);
    Task<List<BarrioDto>> GetBarriosAsync(string? localidadCodigo = null, CancellationToken ct = default);
    Task<LocalidadDto?> GetLocalidadByCodeAsync(string codigo, CancellationToken ct = default);
}
