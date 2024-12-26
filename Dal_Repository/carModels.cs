using Dal_Repository.Convertors;
using Dal_Repository.models;
using Dto_Common_Enteties;
using Microsoft.EntityFrameworkCore;

namespace Dal_Repository
{
    public class CarModels
    {

        public async Task<List<Dto_Common_Enteties.CarModelDto>> SelectAllAsync()
        {
            models.RentCarsContext db = new models.RentCarsContext();
            var q1 = await db.CarModels.Include(p=>p.CarTypeNavigation).ToListAsync();
            return Convertors.CarModelConvertor.ToListCarModelDto(q1);
        }


        public async Task<int> AddAsync(Dto_Common_Enteties.CarModelDto  carModelDto)
        {
            try
            {
                models.RentCarsContext db = new models.RentCarsContext();
                db.CarModels.Add(Convertors.CarModelConvertor.ToCarModel(carModelDto));
                int x = await db.SaveChangesAsync();
                return x;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public async Task<int> UpdateAsync(int id, Dto_Common_Enteties. CarModelDto carModelDto  )
        {
            models.RentCarsContext db = new models.RentCarsContext();
            var carModel = await db.CarModels.FirstOrDefaultAsync(c => c.Id == id);
            if (carModel == null)
                return -1;
            else
            {
                carModel.Company = carModelDto.Company;
                carModel.Model = carModelDto.Model;
                carModel.CarType = carModelDto.CarType;
                int x = await db.SaveChangesAsync();
                return x;
            }

        }
        public async Task<int> DeleteAsync(int id)
        {
            models.RentCarsContext db = new models.RentCarsContext();
            Dal_Repository.models.CarModel  carModel= await db.CarModels.FirstOrDefaultAsync(u => u.Id == id);
            if (carModel == null) return -1;
            else
                db.CarModels.Remove(carModel);
            int x = await db.SaveChangesAsync();
            return x;
        }





    }
}
