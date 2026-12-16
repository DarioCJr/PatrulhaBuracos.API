using Entities;
using Infra.Context;
using Microsoft.EntityFrameworkCore;
using PatrulhaBuracos.API.Domain.Interface.Repository.Generic;
using System.Linq.Expressions;

namespace PatrulhaBuracos.API.Infra.Generic
{
    public class APIRepository<T> : IAPIRepository<T> where T : class
    {
        private readonly APIContext _context;

        public APIRepository(APIContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<T>> GetAll()
        {
            return await _context.Set<T>().AsNoTracking().ToListAsync();
        }

        public T Get(Expression<Func<T, bool>> predicate)
        {
            return _context.Set<T>().FirstOrDefault(predicate);
        }

        public T Create(T entity)
        {
            _context.Set<T>().Add(entity);
            //_context.SaveChanges();
            return entity;
        }
        public async Task<T> CreateAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            //_context.SaveChanges();
            return entity;
        }
        public T Update(T entity)
        {
            _context.Set<T>().Update(entity);
            //_context.Entry(entity).State = EntityState.Modified;
            //_context.SaveChanges();
            return entity;
        }
        public T Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
            //_context.SaveChanges();
            return entity;
        }


    }
}
