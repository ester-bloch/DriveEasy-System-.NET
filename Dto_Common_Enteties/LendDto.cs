using System;
using System.Collections.Generic;

namespace Dto_Common_Enteties;
public  class LendDto
{
    public short Id { get; set; }

    public short? UserId { get; set; }

    public DateOnly? Date { get; set; }

    public short? Hour { get; set; }

    public bool? Retuned { get; set; }

   

    
}
