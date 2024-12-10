namespace Dto_Common_Enteties
{
    public class CarDto
    {
        public short Id { get; set; }

        public short? PassNum { get; set; }

        public short? NumPlaces { get; set; }

        public string? Pic { get; set; }

        public short? Year { get; set; }

        public bool? AutoGir { get; set; }

        public short? PricePerHour { get; set; }

        public short? GasPerHour { get; set; }

        public short? LeftGas { get; set; }

        public string? City { get; set; }

        public string? Street { get; set; }

        public bool? Empty { get; set; }
        public short? CarModelId { get; set; }
        public short? EngineTypeId { get; set; }


        public CarModelDto? CarModelDto { get; set; }

        public EngineTypeDto? EngineTypeDto { get; set; }

        // public string? CarModelDescription { get; set; }
        public string? EngineTypeDescription { get; set; }

    }
}
