using System;
using System.Collections.Generic;

namespace Dal_Repository.models;

public partial class EngineType
{
    public short Id { get; set; }

    public string? Description { get; set; }

    public double? Price { get; set; }

    public virtual ICollection<Car> Cars { get; set; } = new List<Car>();
}
