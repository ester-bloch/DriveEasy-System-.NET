namespace Bll_Services
{
    public class CarsBll
    {
        
        public async Task<List<Dto_Common_Enteties.CarDto>> SelectAllAsync()
        {
            var carsDal = new Dal_Repository.Cars();
            var q1 =await carsDal.SelctAllAsync();
            //מקום של לוגיקה
            return q1;
        }
        public async Task<int> AddAsync(Dto_Common_Enteties.CarDto u)
        {            //מקום של בדיקת תקינות
            Dal_Repository.Cars carsDal = new Dal_Repository.Cars();
            return await carsDal.AddAsync(u);
        }
        public async Task<int> UpdateAsync(int id,Dto_Common_Enteties.CarDto u)
        {            //מקום של בדיקת תקינות
            var carsDal = new Dal_Repository.Cars();
            return await carsDal.UpdateAsync(id,u);
        }
        public async Task<int> DeleteAsync(int id)
        {            //מקום של בדיקת תקינות
            var carsDal = new Dal_Repository.Cars();
            return await carsDal.DeleteAsync(id);
        }
    }
}
