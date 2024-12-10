using System;
using System.Collections.Generic;

namespace Dal_Repository.models;

public partial class Return
{
    public short Id { get; set; }

    public short? LendId { get; set; }

    public DateOnly? Date { get; set; }

    public short? Hour { get; set; }

    public short? SumToPay { get; set; }

    public short? LeftToPay { get; set; }

    public bool? Retuned { get; set; }

    public virtual Lend? Lend { get; set; }
}
