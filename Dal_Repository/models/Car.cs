using System;
using System.Collections.Generic;

namespace Dal_Repository.models;

public partial class Car
{
    public short Id { get; set; }

    public short? PassNum { get; set; }

    public short? CarModel { get; set; }

    public short? NumPlaces { get; set; }

    public string? Pic { get; set; }

    public short? Year { get; set; }

    public bool? AutoGir { get; set; }

    public short? EngineType { get; set; }

    public short? PricePerHour { get; set; }

    public short? GasPerHour { get; set; }

    public short? LeftGas { get; set; }

    public string? City { get; set; }

    public string? Street { get; set; }

    public bool? Empty { get; set; }

    public virtual CarModel? CarModelNavigation { get; set; }

    public virtual EngineType? EngineTypeNavigation { get; set; }

    public virtual ICollection<Lend> Lends { get; set; } = new List<Lend>();
}
