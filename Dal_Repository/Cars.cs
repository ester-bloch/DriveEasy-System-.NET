using Dal_Repository.Convertors;
using Dal_Repository.models;
using Dto_Common_Enteties;
using Microsoft.EntityFrameworkCore;

namespace Dal_Repository
{
    public class Cars:IDal_Reposirory.IDal_Repository_Cars
    {
        
        public async Task<List<Dto_Common_Enteties.CarDto>> SelectAllAsync()
        {
            models.RentCarsContext db = new models.RentCarsContext();
            var q1 =await  db.Cars.Include(c => c.CarModelNavigation ).Include(c=>c.EngineTypeNavigation ).ToListAsync();
            return Convertors.CarConvertor.ToListCarsDto(q1);
        }
        public async Task<int> UpdateIsEmptyAsync(int id, bool isEmpty)
        {
            models.RentCarsContext db = new models.RentCarsContext();
            var c = await db.Cars.FirstOrDefaultAsync(c => c.Id == id);
            if (c == null)
                return -1;
            else
            {
                c.Empty = isEmpty;
                int x = await db.SaveChangesAsync();
                return x;
            }

        }
        
        public async Task<int> AddAsync(Dto_Common_Enteties.CarDto carDto)
        {
            try
            {
                models.RentCarsContext db = new models.RentCarsContext();
                db.Cars.Add(Convertors.CarConvertor.ToCar(carDto));
                int x = await db.SaveChangesAsync();
                return x;
            }
            catch(Exception e) {
                throw e;
            }
        }
        public async Task<int> UpdateAsync(int id, Dto_Common_Enteties.CarDto car)
        {
            models.RentCarsContext db = new models.RentCarsContext();
            var c =await db.Cars.FirstOrDefaultAsync(c => c.Id == id);
            if (c == null)
                return -1;
            else
            {
               // c.Id = car.Id;
                c.Street = car.Street;
                c.City = car.City;
                c.Pic = car.Pic;
                c.AutoGir = car.AutoGir;
                c.Year = car.Year;
                c.PassNum = car.PassNum;
                c.NumPlaces = car.NumPlaces;
                c.LeftGas = car.LeftGas;
                c.Empty = car.Empty;
                c.CarModel = car.CarModelId;
                c.EngineType = car.EngineTypeId;
                c.GasPerHour = car.GasPerHour;
                //if (car.CarModelDto != null)
                //    c.CarModelNavigation = CarModelConvertor.ToCarModel(car.CarModelDto);
                //if (car.EngineTypeDto != null)
                //    c.EngineTypeNavigation = EngineTypeConvertor.ToEngineType(car.EngineTypeDto);
                int x= await db.SaveChangesAsync();
                return x;
            }

        }
        public async Task<int> DeleteAsync(int id)
        {
            models.RentCarsContext db = new models.RentCarsContext();
            Dal_Repository.models.Car u =await db.Cars.FirstOrDefaultAsync(u => u.Id == id);
            if (u == null) return -1;
            else
            db.Cars.Remove(u);
            int x =await db.SaveChangesAsync();
            return x;
        }

       

        
    }
}
