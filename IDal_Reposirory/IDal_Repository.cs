namespace IDal_Reposirory
{
    public interface IDal_Repository<T>
    {
        Task<List<T>> SelectAllAsync();
        Task <int> AddAsync(T t);
        Task<int> UpdateAsync(int id, T t);
        Task<int> DeleteAsync(int id);

    }
}
