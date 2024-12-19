using Dal_Repository.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository.Convertors
{
    public class EngineTypeConvertor
    {
        public static Dto_Common_Enteties.EngineTypeDto ToEngineTypeDto(models.EngineType engineType)
        {
            if (engineType == null) return null;

            Dto_Common_Enteties.EngineTypeDto engineTypeDtoNew = new Dto_Common_Enteties.EngineTypeDto();
            engineTypeDtoNew.Description = engineType.Description;
            engineTypeDtoNew.Id = engineType.Id;
            engineTypeDtoNew.Price = engineType.Price;
            
            return engineTypeDtoNew;
        }
        public static List<Dto_Common_Enteties.EngineTypeDto> ToListEngineTypeDto(List<models.EngineType> engineTypes)
        {
            if (engineTypes == null) return null;

            List<Dto_Common_Enteties.EngineTypeDto> lNew = new List<Dto_Common_Enteties.EngineTypeDto>(); ;
            foreach (var item in engineTypes)
            {
                lNew.Add(ToEngineTypeDto(item));
            }
            return lNew;
        }
        public static models.EngineType ToEngineType(Dto_Common_Enteties.EngineTypeDto EngineTypeDto)
        {
            if (EngineTypeDto == null) return null;

            models.EngineType eNew = new models.EngineType();
           // eNew.Id = EngineTypeDto.Id;
            eNew.Description = EngineTypeDto.Description;
            eNew.Price=EngineTypeDto.Price;
            return eNew;
        }
    }
}

