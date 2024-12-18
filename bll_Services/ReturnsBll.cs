namespace Bll_Services
{
    public class ReturnsBll
    {
        
        public async Task<List<Dto_Common_Enteties.ReturnDto>> SelectAllAsync()
        {
            var ReturnsDal = new Dal_Repository.Returns();
            var q1 =await ReturnsDal.SelectAllAsync();
            //מקום של לוגיקה
            return q1;
        }
        public async Task<int> AddAsync(Dto_Common_Enteties.ReturnDto u)
        {            //מקום של בדיקת תקינות
            Dal_Repository.Returns ReturnsDal = new Dal_Repository.Returns();
            return await ReturnsDal.AddAsync(u);
        }
        public async Task<int> UpdateAsync(int id,Boolean u)
        {            //מקום של בדיקת תקינות
            var ReturnsDal = new Dal_Repository.Returns();
            return await ReturnsDal.UpdateAsync(id,u);
        }
        public async Task<int> DeleteAsync(int id)
        {            //מקום של בדיקת תקינות
            var ReturnsDal = new Dal_Repository.Returns();
            return await ReturnsDal.DeleteAsync(id);
        }
    }
}
