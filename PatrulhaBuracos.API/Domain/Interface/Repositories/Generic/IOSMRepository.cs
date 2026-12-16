using PatrulhaBuracos.API.Domain.Entities.DTOs;
using PatrulhaBuracos.API.Domain.Entities.OSM_Sudeste;
using System.Linq.Expressions;

namespace PatrulhaBuracos.API.Domain.Interface.Repositories.Generic
{
    public interface IOSMRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAll(int limit);
        T? Get(Expression<Func<T, bool>> predicate);


    }
}
