using PatrulhaBuracos.API.Domain.Interface.Repositories.Generic;

namespace PatrulhaBuracos.API.Domain.Interface.Repositories
{
    public interface IMultilinestringRepository : IOSMRepository<Multilinestring>
    {
        Multilinestring GetMultilinestring(int id);

        Task<IEnumerable<Multilinestring>> GetMultilinestrings();
    }
}
