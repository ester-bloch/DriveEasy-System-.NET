using System;
using System.Collections.Generic;

namespace Dal_Repository.models;

public partial class CarModel
{
    public short Id { get; set; }

    public string? Company { get; set; }

    public string? Model { get; set; }

    public short? CarType { get; set; }

    public virtual CarType? CarTypeNavigation { get; set; }

    public virtual ICollection<Car> Cars { get; set; } = new List<Car>();
}
