using System;
using System.Collections.Generic;

namespace Dto_Common_Enteties;

public partial class ReturnDto
{
    public short Id { get; set; }
    public string? Street { get; set; }
    public string? City { get; set; }
    public short? LendId { get; set; }

    public DateOnly? Date { get; set; }

    public short? Hour { get; set; }

    public short? SumToPay { get; set; }

    public short? LeftToPay { get; set; }

    public bool? Retuned { get; set; }

    public  LendDto? Lend { get; set; }
}
