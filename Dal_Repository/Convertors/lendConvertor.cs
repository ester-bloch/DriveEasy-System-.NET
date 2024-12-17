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
    public class lendConvertor
    {
        public static Dto_Common_Enteties.LendDto ToLendDto(models.Lend lend)
        {
            if (lend == null) return null;

            Dto_Common_Enteties.LendDto carDLEndDtoNew = new Dto_Common_Enteties.LendDto();

            carDLEndDtoNew.Date=lend.Date;
            carDLEndDtoNew.Hour=lend.Hour;
            carDLEndDtoNew.Retuned=lend.Retuned;
            carDLEndDtoNew.Id=lend.Id;
            carDLEndDtoNew.UserId=lend.UserId;
            carDLEndDtoNew.Car=Convertors.CarConvertor.ToCarDto(lend.Car);
            carDLEndDtoNew.CarId=lend.CarId;
            carDLEndDtoNew.User=Convertors.UserConvertor.ToUserDto(lend.User);
            return carDLEndDtoNew;
        }
        public static List<Dto_Common_Enteties.LendDto> ToListLendsDto(List<models.Lend> lends)
        {
            if (lends == null) return null;

            List<Dto_Common_Enteties.LendDto> lNew = new List<Dto_Common_Enteties.LendDto>(); ;
            foreach (var item in lends)
            {
                lNew.Add(ToLendDto(item));
            }
            return lNew;
        }
        public static models.Lend ToLend(Dto_Common_Enteties.LendDto LendDto)
        {
            if (LendDto == null) return null;
            models.Lend lend= new models.Lend();
            lend.Date = LendDto.Date;
            lend.Hour = LendDto.Hour;
            lend.Retuned = LendDto.Retuned;
            lend.Id = LendDto.Id;
            lend.UserId = LendDto.UserId;
            lend.CarId = LendDto.CarId;
            lend.User =Convertors.UserConvertor.ToUser( LendDto.User);
            lend.Car =Convertors.CarConvertor.ToCar( LendDto.Car);
            return lend;
        }
    }
}

