using Dal_Repository.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal_Repository
{
    public class Returns
    {

        public async Task<List<Dto_Common_Enteties.ReturnDto>> SelectAllAsync()
        {
            models.RentCarsContext db = new models.RentCarsContext();
            var q1 = await db.Returns.Include(l => l.Retuned).ToListAsync();
            return Convertors.ReturnConvertor.ToListReturnsDto(q1);
        }
        public async Task<int> AddAsync(Dto_Common_Enteties.ReturnDto ReturnDto)
        {
            try
            {
                models.RentCarsContext db = new models.RentCarsContext();
                db.Returns.Add(Convertors.ReturnConvertor.ToReturn(ReturnDto));
                Lend lend = await db.Lends.FirstOrDefaultAsync(p => p.Id == ReturnDto.LendId);
                lend.Retuned=true;
                Car car = await db.Cars.FirstOrDefaultAsync(p => p.Id == lend.CarId);
                car.Empty = true;
                car.Street = ReturnDto.Street;
                car.City = ReturnDto.City;
                int x = await db.SaveChangesAsync();
                int maxId = db.Returns.Max(k => k.Id);
                var y = await db.Returns.FirstOrDefaultAsync(k => k.Id == maxId);
                return y.Id;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public async Task<int> UpdateAsync(int id, Boolean returned)
        {
            models.RentCarsContext db = new models.RentCarsContext();
            var c = await db.Returns.FirstOrDefaultAsync(c => c.Id == id);
            if (c == null)
                return -1;
            else
            {
                c.Retuned = returned;
                int x = await db.SaveChangesAsync();
                return x;
            }

        }
        public async Task<int> DeleteAsync(int id)
        {
            models.RentCarsContext db = new models.RentCarsContext();
            Dal_Repository.models.Return u = await db.Returns.FirstOrDefaultAsync(u => u.Id == id);
            if (u == null) return -1;
            else
                db.Returns.Remove(u);
            int x = await db.SaveChangesAsync();
            return x;
        }
    }
}
