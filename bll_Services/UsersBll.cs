using Dto_Common_Enteties;

namespace Bll_Services
{
    public class UsersBll
    {
        public async Task<List<Dto_Common_Enteties.UserDto>> SelectAllAsync()
        {
            Dal_Repository.Users users = new Dal_Repository.Users();
            var q1 =await users.SelctAllAsync();
            //מקום של לוגיקה
            return q1;
        }
        public async Task<int> AddAsync(Dto_Common_Enteties.UserDto u)
        {            //מקום של בדיקת תקינות

            Dal_Repository.Users users = new Dal_Repository.Users();
            return await  users.AddAsync(u);
        }
        public async Task<int> UpdateAsync(int id,Dto_Common_Enteties.UserDto u)
        {            //מקום של בדיקת תקינות

            Dal_Repository.Users users = new Dal_Repository.Users();
            return await  users.UpdateAsync(id,u);
        }
        public async Task<int> DeleteAsync(int id)
        {            //מקום של בדיקת תקינות

            Dal_Repository.Users users = new Dal_Repository.Users();
            return await users.DeleteAsync(id);
        }

        public async Task<UserDto> SelectOneAsync(string name, string password)
        {
            Dal_Repository.Users users = new Dal_Repository.Users();
            var q1 = await users.SelctOneAsync(name, password);
            return q1;
        }
    }
}
