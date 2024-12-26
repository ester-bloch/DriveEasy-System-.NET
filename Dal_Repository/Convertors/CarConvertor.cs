using Dal_Repository.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository.Convertors
{
    public class CarConvertor
    {
        public static Dto_Common_Enteties.CarDto ToCarDto(models.Car car)
        {
            if (car == null) return null;

            Dto_Common_Enteties.CarDto carDtoNew = new Dto_Common_Enteties.CarDto();
            carDtoNew.Id = car.Id;
            carDtoNew.Street = car.Street;
            carDtoNew.City = car.City;
            carDtoNew.Pic = car.Pic;
            carDtoNew.Year = car.Year;
            carDtoNew.PricePerHour = car.PricePerHour;
            carDtoNew.AutoGir=car.AutoGir;
            carDtoNew.PassNum = car.PassNum;
            carDtoNew.NumPlaces = car.NumPlaces;
            carDtoNew.LeftGas=car.LeftGas;
            carDtoNew.Empty=car.Empty;
            carDtoNew.CarModelId=car.CarModel;
            carDtoNew.EngineTypeId=car.EngineType;
            carDtoNew.GasPerHour=car.GasPerHour;
            if (car.CarModel != null)
                carDtoNew.CarModelDto = CarModelConvertor.ToCarModelDto(car.CarModelNavigation);
            if (car.EngineType != null)
                carDtoNew.EngineTypeDto =EngineTypeConvertor.ToEngineTypeDto( car.EngineTypeNavigation);
            return carDtoNew;
        }
        public static List<Dto_Common_Enteties.CarDto> ToListCarsDto(List<models.Car> cars)
        {
            if (cars == null) return null;

            List<Dto_Common_Enteties.CarDto> lNew = new List<Dto_Common_Enteties.CarDto>(); ;
            foreach (var item in cars)
            {
                lNew.Add(ToCarDto(item));
            }
            return lNew;
        }
        public static models.Car ToCar(Dto_Common_Enteties.CarDto carDto)
        {
            if (carDto == null) return null;
            models.Car car= new models.Car();
            //car.Id = carDto.Id;
            car.Street = carDto.Street;
            car.City = carDto.City;
            car.Pic = carDto.Pic;
            car.AutoGir = carDto.AutoGir;
            car.NumPlaces = carDto.NumPlaces;
            car.PricePerHour = carDto.PricePerHour;
            car.Year = carDto.Year;
            car.PassNum = carDto.PassNum;
            car.LeftGas = carDto.LeftGas;
            car.Empty = carDto.Empty;
            car.CarModel= carDto.CarModelId;
            car.EngineType = carDto.EngineTypeId;
            car.GasPerHour = carDto.GasPerHour;
           
            //if (carDto.CarModelId != 0)
            //{
            //    models.RentCarsContext db = new models.RentCarsContext();
            //    var c =  db.CarModels.FirstOrDefault(c => c.Id == carDto.CarModelId);

            //    car.CarModelNavigation = c;
            //    //car.CarModelNavigation = CarModelConvertor.ToCarModel(carDto.CarModelDto);
            //}
            //if (carDto.EngineTypeId != 0)
            //{
            //    models.RentCarsContext db = new models.RentCarsContext();
            //    var c = db.EngineTypes.FirstOrDefault(c => c.Id == carDto.EngineTypeId);

            //    car.EngineTypeNavigation = c;
            //}
                //car.EngineTypeNavigation = EngineTypeConvertor.ToEngineType(carDto.EngineTypeDto);
            return car;
        }
    }
}

