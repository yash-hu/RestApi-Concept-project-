using RestApi.Base;
using RestApi.Models;

namespace RestApi.Interface
{
    public interface IGenericManager<TEntity,TRepository> where TEntity:BaseCore where TRepository : IGenericRepository<TEntity>
    {
        public Task<List<TEntity>> GetAllAsync();
        public Task<TEntity> GetByIdAsync(int id);
        public Task AddAsync(TEntity entity);
        public Task DeleteByIdAsync(int id);
        public Task UpdateAsync(TEntity entity);
    }
}
