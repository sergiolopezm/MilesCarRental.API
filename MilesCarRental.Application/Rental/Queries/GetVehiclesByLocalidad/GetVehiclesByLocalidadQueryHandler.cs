using MediatR;
using MilesCarRental.Domain.Geo.Repositories;

namespace MilesCarRental.Application.Rental.Queries.GetVehiclesByLocalidad;

public sealed class GetVehiclesByLocalidadQueryHandler : IRequestHandler<GetVehiclesByLocalidadQuery, VehicleAvailabilityResult>
{
    private readonly ILocalidadRepository _localidadRepository;

    public GetVehiclesByLocalidadQueryHandler(ILocalidadRepository localidadRepository)
    {
        _localidadRepository = localidadRepository;
    }

    public async Task<VehicleAvailabilityResult> Handle(GetVehiclesByLocalidadQuery request, CancellationToken cancellationToken)
    {
        try
        {
            // Obtener información de la localidad
            var localidad = await _localidadRepository.GetByIdAsync(request.LocalidadId, cancellationToken);

            if (localidad == null)
            {
                return new VehicleAvailabilityResult
                {
                    LocalidadId = request.LocalidadId,
                    LocalidadNombre = "Localidad no encontrada",
                    TotalVehiculos = 0,
                    Sucursales = new List<BranchAvailability>()
                };
            }

            // TODO: Implementar lógica real de búsqueda de vehículos usando repositorios apropiados
            // Por ahora devolvemos datos simulados para que compile
            var result = new VehicleAvailabilityResult
            {
                LocalidadId = request.LocalidadId,
                LocalidadNombre = localidad.Nombre,
                TotalVehiculos = 25, // Simulado
                Sucursales = new List<BranchAvailability>
                {
                    new BranchAvailability
                    {
                        BranchId = 1,
                        BranchNombre = $"Sucursal {localidad.Nombre}",
                        Direccion = "Dirección por definir",
                        Latitud = 4.6097, // Bogotá aproximado
                        Longitud = -74.0817,
                        Inventario = new List<CategoryStock>
                        {
                            new CategoryStock
                            {
                                CategoryId = 1,
                                CategoryCode = "ECO",
                                CategoryName = "Económico",
                                Cantidad = 15,
                                PrecioPorDia = 80000m
                            },
                            new CategoryStock
                            {
                                CategoryId = 2,
                                CategoryCode = "INT",
                                CategoryName = "Intermedio",
                                Cantidad = 10,
                                PrecioPorDia = 120000m
                            }
                        }
                    }
                }
            };

            return result;
        }
        catch (Exception)
        {
            return new VehicleAvailabilityResult
            {
                LocalidadId = request.LocalidadId,
                LocalidadNombre = "Error",
                TotalVehiculos = 0,
                Sucursales = new List<BranchAvailability>()
            };
        }
    }
}