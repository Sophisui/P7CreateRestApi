namespace P7CreateRestApi.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        IEnumerable<T> GetAllAsync();
        T? GetByIdAsync(int id);
        T AddAsync(T entity);
        T? UpdateAsync(T entity);
        void DeleteAsync(int id);
        bool Exists(int id);
    }

    public interface IGenericRepository<T, TKey> where T : class
    {
        IEnumerable<T> GetAllAsync();
        T? GetByIdAsync(TKey id);
        T AddAsync(T entity);
        T? UpdateAsync(T entity);
        void DeleteAsync(TKey id);
        bool Exists(TKey id);
    }
}