namespace Bll_Services
{
    public class CarTypesBll
    {
        
        public async Task<List<Dto_Common_Enteties.CarTypeDto>> SelectAllAsync()
        {
            var CarTypesDal = new Dal_Repository.CarTypes();
            var q1 =await CarTypesDal.SelectAllAsync();
            //מקום של לוגיקה
            return q1;
        }
        public async Task<int> AddAsync(Dto_Common_Enteties.CarTypeDto u)
        {            //מקום של בדיקת תקינות
            Dal_Repository.CarTypes CarTypesDal = new Dal_Repository.CarTypes();
            return await CarTypesDal.AddAsync(u);
        }
        public async Task<int> UpdateAsync(int id,Dto_Common_Enteties.CarTypeDto u)
        {            //מקום של בדיקת תקינות
            var CarTypesDal = new Dal_Repository.CarTypes();
            return await CarTypesDal.UpdateAsync(id,u);
        }
        public async Task<int> DeleteAsync(int id)
        {            //מקום של בדיקת תקינות
            var CarTypesDal = new Dal_Repository.CarTypes();
            return await CarTypesDal.DeleteAsync(id);
        }
    }
}
