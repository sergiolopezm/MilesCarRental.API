using MilesCarRental.Domain.Common;

namespace MilesCarRental.Domain.Geo.Entities;

public class PointType : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
