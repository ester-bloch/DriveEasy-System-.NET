using System;
using System.Collections.Generic;

namespace Dal_Repository.models;

public partial class User
{
    public short Id { get; set; }

    public string? Name { get; set; }

    public string? Tz { get; set; }

    public string? Phonenumber { get; set; }

    public string? Password { get; set; }

    public string? CreditNumber { get; set; }

    public DateOnly? ExpireDate { get; set; }

    public short? UserTypesId { get; set; }

    public string? Cvv { get; set; }

    public virtual ICollection<Lend> Lends { get; set; } = new List<Lend>();

    public virtual UsersType? UserTypes { get; set; }
}
