using System;
using System.Collections.Generic;

namespace MilesCarRental.Infrastructure.Persistence;

public partial class PointType
{
    public byte Id { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Point> Points { get; set; } = new List<Point>();
}
