namespace IDal_Reposirory
{
    public interface IDal_Repository_User: IDal_Reposirory.IDal_Repository<Dto_Common_Enteties.UserDto>
    {
        Task<List<Dto_Common_Enteties.UserDto>> SelectAllAsync();
        Task<int> AddAsync(Dto_Common_Enteties.UserDto userDto);
        Task<int> UpdateAsync (int id,Dto_Common_Enteties.UserDto userDto);
        Task<int> DeleteAsync(int id);
    }
}
