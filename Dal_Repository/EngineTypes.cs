using Dal_Repository.Convertors;
using Dal_Repository.models;
using Dto_Common_Enteties;
using Microsoft.EntityFrameworkCore;

namespace Dal_Repository
{
    public class EngineTypes
    {
        
        public async Task<List<Dto_Common_Enteties.EngineTypeDto>> SelectAllAsync()
        {
            models.RentCarsContext db = new models.RentCarsContext();
            var q1 = await db.EngineTypes.ToListAsync();
            return Convertors.EngineTypeConvertor.ToListEngineTypeDto(q1);
        }
       
        
        public async Task<int> AddAsync(Dto_Common_Enteties.EngineTypeDto EngineTypeDto)
        {
            try
            {
                models.RentCarsContext db = new models.RentCarsContext();
                db.EngineTypes.Add(Convertors.EngineTypeConvertor.ToEngineType(EngineTypeDto));
                int x = await db.SaveChangesAsync();
                return x;
            }
            catch(Exception e) {
                throw e;
            }
        }
        public async Task<int> UpdateAsync(int id, Dto_Common_Enteties.EngineTypeDto EngineType)
        {
            models.RentCarsContext db = new models.RentCarsContext();
            var c =await db.EngineTypes.FirstOrDefaultAsync(c => c.Id == id);
            if (c == null)
                return -1;
            else
            {
                // c.Id = EngineType.Id;
                c.Description = EngineType.Description;
                c.Id = EngineType.Id;
                c.Price = EngineType.Price;
                 int x= await db.SaveChangesAsync();
                return x;
            }

        }
        public async Task<int> DeleteAsync(int id)
        {
            models.RentCarsContext db = new models.RentCarsContext();
            Dal_Repository.models.EngineType u =await db.EngineTypes.FirstOrDefaultAsync(u => u.Id == id);
            if (u == null) return -1;
            else
            db.EngineTypes.Remove(u);
            int x =await db.SaveChangesAsync();
            return x;
        }

       

        
    }
}
