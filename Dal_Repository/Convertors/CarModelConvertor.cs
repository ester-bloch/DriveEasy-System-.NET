using Dal_Repository.models;
using Dto_Common_Enteties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository.Convertors
{
    public class CarModelConvertor
    {
        public static Dto_Common_Enteties.CarModelDto ToCarModelDto(models.CarModel carModel)
        {
            if (carModel == null) return null;
            Dto_Common_Enteties.CarModelDto carModelDtoNew = new Dto_Common_Enteties.CarModelDto();
            carModelDtoNew.Id = carModel.Id;
            carModelDtoNew.Company = carModel.Company;
            carModelDtoNew.Model = carModel.Model;
            //if (car.CarModel != null)
            //    carDtoNew.CarModelDto = CarModelConvertor.ToCarModelDto(car.CarModelNavigation);
            //if (car.EngineType != null)
            //    carDtoNew.EngineTypeDto = EngineTypeConvertor.ToEngineTypeDto(car.EngineTypeNavigation);

            if (carModel.CarType != null)
                carModelDtoNew.CarTypeDto =CarTypeConvertor.ToCarTypeDto( carModel.CarTypeNavigation);
            return carModelDtoNew;
        }
        public static List<Dto_Common_Enteties.CarModelDto> ToListCarModelDto(List<models.CarModel> carModels)
        {
            if (carModels == null) return null;

            List<Dto_Common_Enteties.CarModelDto> lNew = new List<Dto_Common_Enteties.CarModelDto>(); ;
            foreach (var item in carModels)
            {
                lNew.Add(ToCarModelDto(item));
            }
            return lNew;
        }
        public static models.CarModel ToCarModel(Dto_Common_Enteties.CarModelDto? CarModelDto)
        {
            if (CarModelDto == null) return null;

            models.CarModel carModel = new models.CarModel();
          //  carModel.Id = CarModelDto.Id;
            carModel.Company = CarModelDto.Company;
            carModel.Model = CarModelDto.Model;
            carModel.CarType = CarModelDto.CarType;
            return carModel;
        }
    }
}

