namespace Lab01.Services;

public interface IService<T>
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task<T?> CreateAsync(T item);
    Task<bool> UpdateAsync(int id, T item);
    Task<bool> DeleteAsync(int id);
}
