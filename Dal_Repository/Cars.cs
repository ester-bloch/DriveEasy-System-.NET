using Dal_Repository.Convertors;
using Dal_Repository.models;
using Dto_Common_Enteties;
using Microsoft.EntityFrameworkCore;

namespace Dal_Repository
{
    public class Cars : IDal_Reposirory.IDal_Repository_Cars
    {

        public async Task<List<Dto_Common_Enteties.CarDto>> SelectAllAsync()
        {
            using (models.RentCarsContext db = new models.RentCarsContext())
            {
                var q1 = await db.Cars.Include(c => c.CarModelNavigation).Include(c => c.EngineTypeNavigation).ToListAsync();
                return Convertors.CarConvertor.ToListCarsDto(q1);
            }
        }
        public async Task<int> UpdateIsEmptyAsync(int id, bool isEmpty)
        {
            using (models.RentCarsContext db = new models.RentCarsContext())
            {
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
        }

        public async Task<int> AddAsync(Dto_Common_Enteties.CarDto carDto)
        {
            using (models.RentCarsContext db = new models.RentCarsContext())
            {
                try
                {
                    db.Cars.Add(Convertors.CarConvertor.ToCar(carDto));
                    int x = await db.SaveChangesAsync();
                    return x;
                }
                catch (Exception e)
                {
                    throw e;
                }
            }
        }
        public async Task<int> UpdateAsync(int id, Dto_Common_Enteties.CarDto car)
        {
            using (models.RentCarsContext db = new models.RentCarsContext())
            {
                var c = await db.Cars.FirstOrDefaultAsync(c => c.Id == id);
                if (c == null)
                    return -1;
                else
                {
                    // c.Id = car.Id;
                    if (car.Street != null)
                        c.Street = car.Street;
                    if (car.City != null)
                        c.City = car.City;
                    if (car.Pic != null)
                        c.Pic = car.Pic;
                    if (car.AutoGir != null)
                        c.AutoGir = car.AutoGir;
                    if (car.Year != null)
                        c.Year = car.Year;
                    if (car.PassNum != null)
                        c.PassNum = car.PassNum;
                    if (car.NumPlaces != null)
                        c.NumPlaces = car.NumPlaces;
                    if (car.LeftGas != null)
                        c.LeftGas = car.LeftGas;
                    if (car.Empty != null)
                        c.Empty = car.Empty;
                    if (car.CarModelDto != null)
                        c.CarModel = car.CarModelId;
                    if (car.EngineTypeId != null)
                        c.EngineType = car.EngineTypeId;
                    if (car.GasPerHour != null)
                        c.GasPerHour = car.GasPerHour;
                    //if (car.CarModelDto != null)
                    //    c.CarModelNavigation = CarModelConvertor.ToCarModel(car.CarModelDto);
                    //if (car.EngineTypeDto != null)
                    //    c.EngineTypeNavigation = EngineTypeConvertor.ToEngineType(car.EngineTypeDto);
                    int x = await db.SaveChangesAsync();
                    return x;
                }

            }
        }
        public async Task<int> DeleteAsync(int id)
        {
            using (models.RentCarsContext db = new models.RentCarsContext())
            {
                Dal_Repository.models.Car u = await db.Cars.FirstOrDefaultAsync(u => u.Id == id);
                if (u == null) return -1;
                else
                    db.Cars.Remove(u);
                int x = await db.SaveChangesAsync();
                return x;
            }
        }




    }
}
