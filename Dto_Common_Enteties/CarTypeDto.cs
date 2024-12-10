using System;
using System.Collections.Generic;

namespace Dto_Common_Enteties
{ 
    public  class CarTypeDto
    {
        public short Id { get; set; }

        public string? Description { get; set; }

        //public virtual ICollection<CarModelDto> CarModels { get; set; } = new List<CarModelDto>();
    }
}
