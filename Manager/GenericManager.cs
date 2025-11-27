using RestApi.Base;
using RestApi.Interface;

namespace RestApi.Manager
{
    public class GenericManager<TEntity, TRepository> : IGenericManager<TEntity, TRepository> where TEntity : BaseCore where TRepository : IGenericRepository<TEntity>
    {
        protected readonly TRepository _repository;

        public GenericManager(TRepository repository)
        {
            _repository = repository;
        }
        public async Task AddAsync(TEntity entity)
        {
            await _repository.AddAsync(entity);
        }

        public async Task DeleteByIdAsync(int id)
        {
            await _repository.DeleteByIdAsync(id);
        }

        public async Task<List<TEntity>> GetAllAsync()
        {
            var entityList = await _repository.GetAllAsync();
            return entityList.ToList();
        }

        public async Task<TEntity> GetByIdAsync(int id)
        {
            TEntity? entity = await _repository.GetByIdAsync(id);
            if (entity is null)
                throw new KeyNotFoundException($"{typeof(TEntity).Name} with id : {id} not found");
            return entity;
        }

        public async Task UpdateAsync(TEntity entity)
        {
            await _repository.UpdateAsync(entity);
        }
    }
}
