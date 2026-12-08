using Infra.Context;
using Infra.Repositories;
using Interface;
using PatrulhaBuracos.API.Domain.Interface;

namespace PatrulhaBuracos.API.Infra.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private IFormRepository? _formRepository;
        public APIContext _context;

        public UnitOfWork(APIContext context)
        {
            _context = context;
        }

        public IFormRepository FormRepository

        {        
            get
            {
                return _formRepository = _formRepository ?? new FormRepository(_context);
            }
        }

        public async Task CommitAsync()
        {
            _context.SaveChangesAsync();
        }
        public void Commit()
        {
            _context.SaveChanges();
        }
        public void Dispose()
        {
            _context.Dispose();
        }


        
    }
}
