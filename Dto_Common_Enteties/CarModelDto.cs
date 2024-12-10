using System;
using System.Collections.Generic;

namespace Dto_Common_Enteties
{
    public  class CarModelDto
    {
        public short Id { get; set; }

        public string? Company { get; set; }

        public string? Model { get; set; }

        public short? CarType { get; set; }

       // public CarTypeDto? CarTypeNavigation { get; set; }
        public string? EngineTypeDescription { get; set; }

    }
}