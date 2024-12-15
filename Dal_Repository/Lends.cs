using Dal_Repository.Convertors;
using Dal_Repository.models;
using Dto_Common_Enteties;
using Microsoft.EntityFrameworkCore;

namespace Dal_Repository
{
    public class Lends
    {
        public async Task<List<Dto_Common_Enteties.LendDto>> SelectAllAsync()
        {
            models.RentCarsContext db = new models.RentCarsContext();
            var q1 = await db.Lends.ToListAsync();
            return Convertors.lendConvertor.ToListLendsDto(q1);
        }
        public async Task<short> SelectLastOne()
        {
            models.RentCarsContext db = new models.RentCarsContext();
            short c =  db.Lends.Max(o=>o.Id);

            return c;
        }
        
        public async Task<int> AddAsync(Dto_Common_Enteties.LendDto LendDto)
        {
            try
            {
                models.RentCarsContext db = new models.RentCarsContext();
                db.Lends.Add(Convertors.lendConvertor.ToLend(LendDto));
                int x = await db.SaveChangesAsync();
                return await SelectLastOne();
            }
            catch(Exception e) {
                throw e;
            }
        }
        public async Task<int> UpdateAsync(int id, Boolean returned)
        {
            models.RentCarsContext db = new models.RentCarsContext();
            var c =await db.Lends.FirstOrDefaultAsync(c => c.Id == id);
            if (c == null)
                return -1;
            else
            {
                c.Retuned = returned;
                int x= await db.SaveChangesAsync();
                return x;
            }

        }
        public async Task<int> DeleteAsync(int id)
        {
            models.RentCarsContext db = new models.RentCarsContext();
            Dal_Repository.models.Lend u =await db.Lends.FirstOrDefaultAsync(u => u.Id == id);
            if (u == null) return -1;
            else
            db.Lends.Remove(u);
            int x =await db.SaveChangesAsync();
            return x;
        }
    }
}
