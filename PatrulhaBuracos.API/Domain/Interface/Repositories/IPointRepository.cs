using PatrulhaBuracos.API.Domain.Interface.Repositories.Generic;

namespace PatrulhaBuracos.API.Domain.Interface.Repositories
{
    public interface IPointRepository : IOSMRepository<Point>
    {
        Point GetPoint(int?  id);

        Task<IEnumerable<Point>> GetPoints();
    }
}
