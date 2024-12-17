using Dto_Common_Enteties;

namespace IDal_Reposirory
{
    public interface IDal_Repository_Lend : IDal_Repository<Dto_Common_Enteties.LendDto>
    {
        Task<int> AddAsync(Dto_Common_Enteties.LendDto lendDto);


        public Task<int> DeleteAsync(int id);


        public Task<List<LendDto>> SelectAllAsync();


        public Task<int> UpdateAsync(int id, Dto_Common_Enteties.LendDto lendDto);
       }
}
