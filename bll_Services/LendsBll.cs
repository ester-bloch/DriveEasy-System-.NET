namespace Bll_Services
{
    public class LendsBll
    {
        
        public async Task<List<Dto_Common_Enteties.LendDto>> SelectAllAsync()
        {
            var LendsDal = new Dal_Repository.Lends();
            var q1 =await LendsDal.SelectAllAsync();
            //מקום של לוגיקה
            return q1;
        }
        public async Task<int> AddAsync(Dto_Common_Enteties.LendDto u)
        {            //מקום של בדיקת תקינות
            Dal_Repository.Lends LendsDal = new Dal_Repository.Lends();
            return await LendsDal.AddAsync(u);
        }
        public async Task<int> UpdateAsync(int id,Boolean u)
        {            //מקום של בדיקת תקינות
            var LendsDal = new Dal_Repository.Lends();
            return await LendsDal.UpdateAsync(id,u);
        }
        public async Task<int> DeleteAsync(int id)
        {            //מקום של בדיקת תקינות
            var LendsDal = new Dal_Repository.Lends();
            return await LendsDal.DeleteAsync(id);
        }
    }
}
