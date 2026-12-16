using PatrulhaBuracos.API.Domain.Interface.Repositories.Generic;

namespace PatrulhaBuracos.API.Domain.Interface.Repositories
{
    public interface ILineRepository : IOSMRepository<Line>
    {
        Line GetLine(int? id);

        Task<IEnumerable<Line>> GetLines();
    }
}
