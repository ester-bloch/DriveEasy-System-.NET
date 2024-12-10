using System;
using System.Collections.Generic;

namespace Dal_Repository.models;

public partial class CarType
{
    public short Id { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<CarModel> CarModels { get; set; } = new List<CarModel>();
}
