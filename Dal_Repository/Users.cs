using Dal_Repository.models;
using Dto_Common_Enteties;
using Microsoft.EntityFrameworkCore;

namespace Dal_Repository
{
    public class Users
    {
        public async Task<List<Dto_Common_Enteties.UserDto>> SelctAllAsync()
        {
            models.RentCarsContext db = new models.RentCarsContext();
            var q1 =await  db.Users.Include(c => c.UserTypes).ToListAsync();
            return Convertors.UserConvertor.ToListUserDto(q1);
        }
        public async Task<int> AddAsync(Dto_Common_Enteties.UserDto user)
        {
            try
            {
                models.RentCarsContext db = new models.RentCarsContext();
                db.Users.Add(Convertors.UserConvertor.ToUser(user));
                int x = await db.SaveChangesAsync();
                return x;
            }
            catch(Exception e) {
                throw e;
            }
        }
        public async Task<UserDto> SelctOneAsync(string name, string password)
        {
            models.RentCarsContext db = new models.RentCarsContext();
            var q1 = await db.Users.Include(c => c.UserTypes).ToListAsync();
            User found = q1.FirstOrDefault(k => k.Password.Equals(password) && k.Name == name);
            return Convertors.UserConvertor.ToUserDto(found);
        }
        public async Task<int> UpdateAsync(int id, Dto_Common_Enteties.UserDto user)
        {
            models.RentCarsContext db = new models.RentCarsContext();
            var c =await db.Users.FirstOrDefaultAsync(c => c.Id == id);
            if (c == null)
                return -1;
            else
            {
                c.ExpireDate = user.ExpireDate;
                c.CreditNumber = user.CreditNumber;
                c.Name = user.Name;
                c.CreditNumber = user.CreditNumber;
                c.Phonenumber = user.Phonenumber;
                c.Id = user.Id;
                c.Password = user.Password;
                int x= await db.SaveChangesAsync();
                return x;
            }

        }
        public async Task<int> DeleteAsync(int id)
        {
            models.RentCarsContext db = new models.RentCarsContext();
            var u =await db.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (u == null) return -1;
            db.Users.Remove(u);
            int x =await db.SaveChangesAsync();
            return x;
        }

        
    }
}
