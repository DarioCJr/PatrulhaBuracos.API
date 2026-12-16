using Microsoft.EntityFrameworkCore;
using NetTopologySuite;
using NetTopologySuite.Geometries;
using PatrulhaBuracos.API.Domain.Entities.DTOs;
using PatrulhaBuracos.API.Domain.Interface.Repositories.Generic;
using PatrulhaBuracos.API.Infra.Context;
using System.Linq.Expressions;

namespace PatrulhaBuracos.API.Infra.Generic
{
    public class OSMRepository<T> : IOSMRepository<T> where T : class
    {
        private readonly OSMContext _context;

        public OSMRepository(OSMContext context)
        {
            _context = context;
        }

        public T Get(Expression<Func<T, bool>> predicate)
        {
            return _context.Set<T>().FirstOrDefault(predicate);
        }

        public async Task<IEnumerable<T>> GetAll(int limit)
        {
            return await _context.Set<T>().Take(limit).AsNoTracking().ToListAsync();
        }


    }
}
