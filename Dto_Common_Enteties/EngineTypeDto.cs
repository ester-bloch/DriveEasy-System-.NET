using System;
using System.Collections.Generic;
    namespace Dto_Common_Enteties;

public  class EngineTypeDto
{
    public short Id { get; set; }

    public string? Description { get; set; }

    public double? Price { get; set; }

   // public virtual ICollection<CarDto> Cars { get; set; } = new List<CarDto>();
}
