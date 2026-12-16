using Infra.Context;
using Infra.Repositories;
using PatrulhaBuracos.API.Domain.Interface;
using PatrulhaBuracos.API.Domain.Interface.Repository;
using PatrulhaBuracos.API.Infra.Generic;

namespace PatrulhaBuracos.API.Infra.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        public APIContext _context;

        public UnitOfWork(APIContext context)
        {
            _context = context;
        }
        

        public async Task CommitAsync()
        {
            await _context.SaveChangesAsync();
        }
        public bool Commit()
        {
            try { _context.SaveChanges(); return true; }

            catch (Exception)
            {
                return false;
            }
            
            
        }
        public void Dispose()
        {
            _context.Dispose();
        }


        
    }
}
