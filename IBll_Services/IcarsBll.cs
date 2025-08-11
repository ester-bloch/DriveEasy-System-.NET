using Dto_Common_Enteties;
namespace IBll_Services
{
    public interface IcarsBll:IBll<CarDto>
    {
        Task<List<CarDto>> SelectAllAsync();

        Task<int> AddAsync(CarDto u);
        Task<int> UpdateAsync(int id, CarDto u);

        Task<int> UpdateIsEmptyAsync(int id, bool empty);

        Task<int> DeleteAsync(int id);
    }
}