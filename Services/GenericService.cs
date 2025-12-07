using BookApi.Data.DatabaseContext;
using BookApi.Data.Models;
using BookApi.Exceptions;
using BookApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookApi.Services
{
    public class GenericService<T, IDType> : IGenericService<T, IDType> where T : class
    {
        protected readonly DatabaseContext db;
        private readonly DbSet<T> _dbSet;

        public GenericService(DatabaseContext context)
        {
            db = context;
            _dbSet = db.Set<T>();
        }

        public virtual async Task<Pagination<T>> GetAllAsync(Filter filter)
        {
            return await Pagination<T>.CreateAsync(_dbSet, filter.Page, filter.PageSize);
        }

        public async Task<T> AddAsync(T entity)
        {
            var x = await _dbSet.AddAsync(entity);
            await db.SaveChangesAsync();
            return x.Entity;
        }

        public async Task<T> UpdateAsync(T entity)
        {
            _dbSet.Attach(entity);
            db.Entry(entity).State = EntityState.Modified;
            await db.SaveChangesAsync();
            return entity;
        }

        public virtual async Task<T> GetByIdAsync(IDType id)
        {
            return await _dbSet.FindAsync(id) ?? throw new NotFoundException($"{id} Not Found");
        }
        public async Task<bool> DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteByIdAsync(IDType id)
        {
            return await DeleteAsync(await GetByIdAsync(id));
        }
    }

}
