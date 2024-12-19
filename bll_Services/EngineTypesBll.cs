using IBll_Services;
using IDal_Reposirory;
using System.Runtime.InteropServices;

namespace Bll_Services
{
    public class EngineTypesBll { 
    
        
        public async Task<List<Dto_Common_Enteties.EngineTypeDto>> SelectAllAsync()
        {Dal_Repository.EngineTypes engineTypes = new Dal_Repository.EngineTypes();
            var q1 =await engineTypes.SelectAllAsync();
            //מקום של לוגיקה
            return q1;
        }
        public async Task<int> AddAsync(Dto_Common_Enteties.EngineTypeDto u)
        {
            Dal_Repository.EngineTypes engineTypes = new Dal_Repository.EngineTypes();
            //מקום של בדיקת תקינות
            return await engineTypes.AddAsync(u);
        }
        public async Task<int> UpdateAsync(int id, Dto_Common_Enteties.EngineTypeDto u)
        {
            Dal_Repository.EngineTypes engineTypes = new Dal_Repository.EngineTypes();
            //מקום של בדיקת תקינות
            return await engineTypes.UpdateAsync(id, u);
        }
       
        public async Task<int> DeleteAsync(int id)
        {
            Dal_Repository.EngineTypes engineTypes = new Dal_Repository.EngineTypes();
            //מקום של בדיקת תקינות
            return await engineTypes.DeleteAsync(id);
        }
    }
}
