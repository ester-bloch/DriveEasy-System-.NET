using Dal_Repository.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository.Convertors
{
    public class UserConvertor
    {
        public static Dto_Common_Enteties.UserDto ToUserDto(models.User user)
        {
            if (user == null) return null;
            Dto_Common_Enteties.UserDto uNew= new Dto_Common_Enteties.UserDto();
            uNew.Id = user.Id;
            uNew.Name = user.Name;
            uNew.Phonenumber = user.Phonenumber;
            uNew.CreditNumber = user.CreditNumber;
            uNew.ExpireDate = user.ExpireDate; 
            uNew.UserTypesId = user.UserTypesId;
            uNew.Password = user.Password;
            uNew.Tz=user.Tz;
            if(user.UserTypes != null) 
                uNew.UserTypesDescription = user.UserTypes.Description;
            return uNew;
        }
        public static List<Dto_Common_Enteties.UserDto> ToListUserDto(List<models.User > users)

        {
            if (users == null) return null;

            List<Dto_Common_Enteties.UserDto> lNew= new List<Dto_Common_Enteties.UserDto> (); ;
            foreach (var item in users)
            {
                lNew.Add(ToUserDto(item));
            }
            return lNew ;
        }
        public static models.User ToUser( Dto_Common_Enteties.UserDto user)
        {
            if (user == null) return null;

            models.User uNew = new models.User();
            uNew.Name = user.Name;
            uNew.Phonenumber = user.Phonenumber;
            uNew.CreditNumber = user.CreditNumber;
            uNew.ExpireDate = user.ExpireDate;
            uNew.UserTypesId = user.UserTypesId;
            uNew.Password = user.Password;
            uNew.Tz = user.Tz;
            return uNew;
        }
    }
}
