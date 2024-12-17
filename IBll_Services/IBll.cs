namespace IBll_Services
{
    public interface IBll<T>
    {

         Task<List<T>> SelectAllAsync();

          Task<int> AddAsync(T u);
         Task<int> UpdateAsync(int id, T u);

         Task<int> UpdateIsEmptyAsync(int id, bool empty);

        Task<int> DeleteAsync(int id);
       
    }
}
