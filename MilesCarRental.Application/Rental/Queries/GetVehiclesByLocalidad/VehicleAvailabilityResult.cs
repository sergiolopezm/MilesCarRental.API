namespace MilesCarRental.Application.Rental.Queries.GetVehiclesByLocalidad;

public sealed class VehicleAvailabilityResult
{
    public int LocalidadId { get; set; }
    public string LocalidadNombre { get; set; } = string.Empty;
    public int TotalVehiculos { get; set; }
    public List<BranchAvailability> Sucursales { get; set; } = new();
}

public sealed class BranchAvailability
{
    public int BranchId { get; set; }
    public string BranchNombre { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public double? Latitud { get; set; }
    public double? Longitud { get; set; }
    public List<CategoryStock> Inventario { get; set; } = new();
    public int TotalVehiculos => Inventario.Sum(i => i.Cantidad);
}

public sealed class CategoryStock
{
    public int CategoryId { get; set; }
    public string CategoryCode { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioPorDia { get; set; }
}