using BookApi.Data.Models;

namespace BookApi.Services.Interfaces
{
    public interface IGenericService<T, IDType> where T : class
    {
        Task<Pagination<T>> GetAllAsync(Filter filter);
        Task<T> GetByIdAsync(IDType id);
        Task<T> AddAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task<bool> DeleteAsync(T entity);
        Task<bool> DeleteByIdAsync(IDType id);
    }
}
