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
            //            var q1 =await  db.Cars.Include(c => c.CarModelNavigation ).Include(c=>c.EngineTypeNavigation ).ToListAsync();
            models.RentCarsContext db = new models.RentCarsContext();
            var q1 = await db.Lends.Include(l=>l.Car).Include(k=>k.User).ToListAsync();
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
                var newLend = Convertors.lendConvertor.ToLend(LendDto);
                newLend.Retuned=false;
                db.Lends.Add(newLend);
                Car e = await db.Cars.FirstOrDefaultAsync(p => p.Id == LendDto.CarId);
                e.Empty = false;
                int x = await db.SaveChangesAsync();
                int maxId = db.Lends. Max(k => k.Id);
                var y = await db.Lends.FirstOrDefaultAsync(k => k.Id == maxId);
                return y.Id;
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
