using System.Linq.Expressions;

namespace PatrulhaBuracos.API.Domain.Interface.Repository.Generic
{
    public interface IAPIRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAll();
        T? Get(Expression<Func<T, bool>> predicate);
        T Create(T entity);
        Task<T> CreateAsync(T entity);
        T Update(T entity);
        T Delete(T entity);
    }
}
