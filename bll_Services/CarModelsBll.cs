namespace Bll_Services
{
    public class CarModelsBll
    {
        
        public async Task<List<Dto_Common_Enteties.CarModelDto>> SelectAllAsync()
        {
            var CarModelsDal = new Dal_Repository.CarModels();
            var q1 =await CarModelsDal.SelectAllAsync();
            //מקום של לוגיקה
            return q1;
        }
        public async Task<int> AddAsync(Dto_Common_Enteties.CarModelDto u)
        {            //מקום של בדיקת תקינות
            Dal_Repository.CarModels CarModelsDal = new Dal_Repository.CarModels();
            return await CarModelsDal.AddAsync(u);
        }
        public async Task<int> UpdateAsync(int id,Dto_Common_Enteties.CarModelDto u)
        {            //מקום של בדיקת תקינות
            var CarModelsDal = new Dal_Repository.CarModels();
            return await CarModelsDal.UpdateAsync(id,u);
        }
        public async Task<int> DeleteAsync(int id)
        {            //מקום של בדיקת תקינות
            var CarModelsDal = new Dal_Repository.CarModels();
            return await CarModelsDal.DeleteAsync(id);
        }
    }
}
