using Interface;

namespace PatrulhaBuracos.API.Domain.Interface
{
    public interface IUnitOfWork
    {
        IFormRepository FormRepository { get; }

        Task CommitAsync();
        void Commit();

    }
}
