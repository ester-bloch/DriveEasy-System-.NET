using Dto_Common_Enteties;
using System.Reflection;

namespace IDal_Reposirory
{
    public interface IDal_Repository_Cars : IDal_Repository<Dto_Common_Enteties.CarDto>
    {
         Task<int> AddAsync(Dto_Common_Enteties.CarDto carDto);


        Task<int> DeleteAsync(int id);


        Task<List<CarDto>> SelectAllAsync();


        Task<int> UpdateAsync(int id, Dto_Common_Enteties.CarDto userDto);
        Task<int> UpdateIsEmptyAsync(int id, bool isEmpty);
        

    }
}
