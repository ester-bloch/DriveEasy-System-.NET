using Dal_Repository.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository.Convertors
{
    public class CarTypeConvertor
    {
        public static Dto_Common_Enteties.CarTypeDto ToCarTypeDto(models.CarType carType)
        {
            if (carType == null) return null;

            Dto_Common_Enteties.CarTypeDto carDtoNew = new Dto_Common_Enteties.CarTypeDto();
            carDtoNew.Id = carType.Id;
            carDtoNew.Description = carType.Description;
            return carDtoNew;
        }
        public static List<Dto_Common_Enteties.CarTypeDto> ToListCarTypeDto(List<models.CarType> carTypes)
        {
            if (carTypes == null) return null;

            List<Dto_Common_Enteties.CarTypeDto> lNew = new List<Dto_Common_Enteties.CarTypeDto>(); ;
            foreach (var item in carTypes)
            {
                lNew.Add(ToCarTypeDto(item));
            }
            return lNew;
        }
        public static models.CarType ToCarType(Dto_Common_Enteties.CarTypeDto CarTypeDto)
        {
            if (CarTypeDto == null) return null;

            models.CarType uNew = new models.CarType();
           // uNew.Id = CarTypeDto.Id;
            uNew.Description = CarTypeDto.Description;
           
            return uNew;
        }
    }
}

