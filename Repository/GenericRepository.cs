using Microsoft.EntityFrameworkCore;
using RestApi.Base;
using RestApi.Interface;
using System.Linq.Expressions;

namespace RestApi.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseCore
    {
        protected readonly DbContext _dbContext;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
            _dbSet = dbContext.Set<T>();
        }
        public async Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet.AsQueryable();
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            return await query.FirstOrDefaultAsync(row => row.Id == id);
        }

        public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? condition = null, int? pageNo = null, int? pageSize = null, params Expression<Func<T, object>>[] includes)
        {
            if (pageNo.HasValue ^ pageSize.HasValue)
                throw new ArgumentException("Both pageNo and pageSize must be provided together for pagination, or omitted entirely.");
            IQueryable<T> query = _dbSet.AsQueryable();
            if (condition is not null)
            {
                query = query.Where(condition);
            }
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            if (pageSize.HasValue && pageNo.HasValue)
            {
                query = query.Skip((pageNo.Value - 1) * pageSize.Value).Take(pageSize.Value);
            }
            return await query.ToListAsync();
        }
        public async Task AddAsync(T entity)
        {
            if (entity is null)
                throw new ArgumentNullException(typeof(T).Name + "can not be null");
            await _dbSet.AddAsync(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteByIdAsync(int id)
        {
            T? entity = await GetByIdAsync(id);
            if (entity is null)
                throw new KeyNotFoundException($"No {typeof(T).Name} found with id {id}");
            _dbSet.Remove(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            if (entity is null)
                throw new ArgumentNullException(typeof(T).Name + "can not be null");
            T? databaseEntity = await GetByIdAsync(entity.Id);
            if (databaseEntity is null)
                throw new KeyNotFoundException($"No {typeof(T).Name} found with id {entity.Id}");
            _dbContext.Entry(databaseEntity).CurrentValues.SetValues(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<int> DeleteAllAsync(Expression<Func<T, bool>> condition)
        {
            int rowsDeleted = await _dbSet.Where(condition).ExecuteDeleteAsync();
            return rowsDeleted;
        }
    }
}
