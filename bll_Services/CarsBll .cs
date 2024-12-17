using IBll_Services;
using IDal_Reposirory;
using System.Runtime.InteropServices;

namespace Bll_Services
{
    public class CarsBll:IcarsBll
    {
        IDal_Repository_Cars carsDal;
        public CarsBll(IDal_Repository_Cars car) {
            carsDal = car;
        }
        public async Task<List<Dto_Common_Enteties.CarDto>> SelectAllAsync()
        {
            var q1 =await carsDal.SelectAllAsync();
            //מקום של לוגיקה
            return q1;
        }
        public async Task<int> AddAsync(Dto_Common_Enteties.CarDto u)
        {            //מקום של בדיקת תקינות
            return await carsDal.AddAsync(u);
        }
        public async Task<int> UpdateAsync(int id, Dto_Common_Enteties.CarDto u)
        {            //מקום של בדיקת תקינות
            return await carsDal.UpdateAsync(id, u);
        }
        public async Task<int> UpdateIsEmptyAsync(int id, bool empty)
        {            //מקום של בדיקת תקינות
            return await carsDal.UpdateIsEmptyAsync(id, empty);
        }
        public async Task<int> DeleteAsync(int id)
        {            //מקום של בדיקת תקינות
            return await carsDal.DeleteAsync(id);
        }
    }
}
