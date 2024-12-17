namespace IBll_Services
{
    public interface IcarsBll:IBll<Dto_Common_Enteties.CarDto>
    {
        Task<List<Dto_Common_Enteties.CarDto>> SelectAllAsync();

        Task<int> AddAsync(Dto_Common_Enteties.CarDto u);
        Task<int> UpdateAsync(int id, Dto_Common_Enteties.CarDto u);

        Task<int> UpdateIsEmptyAsync(int id, bool empty);

        Task<int> DeleteAsync(int id);
    }
}
