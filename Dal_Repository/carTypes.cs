using Dal_Repository.Convertors;
using Dal_Repository.models;
using Dto_Common_Enteties;
using Microsoft.EntityFrameworkCore;

namespace Dal_Repository
{
    public class CarTypes
    {

        public async Task<List<Dto_Common_Enteties.CarTypeDto>> SelectAllAsync()
        {
            models.RentCarsContext db = new models.RentCarsContext();
            var q1 = await db.CarTypes.ToListAsync();
            return Convertors.CarTypeConvertor.ToListCarTypeDto(q1);
        }


        public async Task<int> AddAsync(Dto_Common_Enteties.CarTypeDto  CarTypeDto)
        {
            try
            {
                models.RentCarsContext db = new models.RentCarsContext();
                db.CarTypes.Add(Convertors.CarTypeConvertor.ToCarType(CarTypeDto));
                int x = await db.SaveChangesAsync();
                return x;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public async Task<int> UpdateAsync(int id, Dto_Common_Enteties. CarTypeDto CarTypeDto  )
        {
            models.RentCarsContext db = new models.RentCarsContext();
            var CarType = await db.CarTypes.FirstOrDefaultAsync(c => c.Id == id);
            if (CarType == null)
                return -1;
            else
            { 
                CarType.Description = CarTypeDto.Description;
                int x = await db.SaveChangesAsync();
                return x;
            }

        }
        public async Task<int> DeleteAsync(int id)
        {
            models.RentCarsContext db = new models.RentCarsContext();
            Dal_Repository.models.CarType  CarType= await db.CarTypes.FirstOrDefaultAsync(u => u.Id == id);
            if (CarType == null) return -1;
            else
                db.CarTypes.Remove(CarType);
            int x = await db.SaveChangesAsync();
            return x;
        }





    }
}
