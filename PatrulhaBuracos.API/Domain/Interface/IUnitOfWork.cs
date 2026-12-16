using PatrulhaBuracos.API.Domain.Interface.Repository;
using PatrulhaBuracos.API.Infra.Generic;

namespace PatrulhaBuracos.API.Domain.Interface
{
    public interface IUnitOfWork
    {
        Task CommitAsync();
        bool Commit();
        void Dispose();
    }
}
