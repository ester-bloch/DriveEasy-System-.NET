using System;
using System.Collections.Generic;

namespace Dal_Repository.models;

public partial class UsersType
{
    public short Id { get; set; }

    public string? Description { get; set; }

    public bool? IsManager { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
