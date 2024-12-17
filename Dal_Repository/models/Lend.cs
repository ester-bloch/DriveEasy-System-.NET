using System;
using System.Collections.Generic;

namespace Dal_Repository.models;

public partial class Lend
{
    public short Id { get; set; }

    public short? UserId { get; set; }

    public short? CarId { get; set; }

    public DateOnly? Date { get; set; }

    public short? Hour { get; set; }

    public bool? Retuned { get; set; }

    public virtual Car? Car { get; set; }

    public virtual ICollection<Return> Returns { get; set; } = new List<Return>();

    public virtual User? User { get; set; }
}
