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
    public class ReturnConvertor
    {
        public static Dto_Common_Enteties.ReturnDto ToReturnDto(models.Return Return)
        {
            if (Return == null) return null;

            Dto_Common_Enteties.ReturnDto carDReturnDtoNew = new Dto_Common_Enteties.ReturnDto();

            carDReturnDtoNew.Date=Return.Date;
            carDReturnDtoNew.Hour=Return.Hour;
            carDReturnDtoNew.Retuned=Return.Retuned;
            carDReturnDtoNew.Id=Return.Id;
            carDReturnDtoNew.LeftToPay = Return.LeftToPay;
            carDReturnDtoNew.SumToPay = Return.SumToPay;
            carDReturnDtoNew.Lend=Convertors.lendConvertor.ToLendDto(Return.Lend);
            if(Return.LendId!=null)carDReturnDtoNew.LendId = Return .LendId;
            return carDReturnDtoNew;
        }
        public static List<Dto_Common_Enteties.ReturnDto> ToListReturnsDto(List<models.Return> Returns)
        {
            if (Returns == null) return null;

            List<Dto_Common_Enteties.ReturnDto> lNew = new List<Dto_Common_Enteties.ReturnDto>(); ;
            foreach (var item in Returns)
            {
                lNew.Add(ToReturnDto(item));
            }
            return lNew;
        }
        public static models.Return ToReturn(Dto_Common_Enteties.ReturnDto ReturnDto)
        {
            if (ReturnDto == null) return null;
            models.Return Return= new models.Return();
            Return.Date = ReturnDto.Date;
            Return.Hour = ReturnDto.Hour;
            Return.Retuned = ReturnDto.Retuned;
            Return.LeftToPay = ReturnDto.LeftToPay;
            Return.LendId = ReturnDto.LendId;
            Return.SumToPay = ReturnDto.SumToPay;
            Return.Lend =Convertors.lendConvertor.ToLend( ReturnDto.Lend);
             return Return;
        }
    }
}

