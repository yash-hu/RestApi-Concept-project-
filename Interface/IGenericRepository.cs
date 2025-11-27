using System.Linq.Expressions;

namespace RestApi.Interface
{
    public interface IGenericRepository<T> where T : class
    {
        public Task<T?> GetByIdAsync(int id,params Expression<Func<T, object>>[] includes);

        public Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? condition=null, int? pageNo = null, int? pageSize = null, params Expression<Func<T, object>>[] includes);

        public Task AddAsync(T entity);
        public Task UpdateAsync(T entity);
        public Task DeleteByIdAsync(int id);

        public Task<int> DeleteAllAsync(Expression<Func<T, bool>> condition);

    }
}
