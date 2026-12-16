using Microsoft.EntityFrameworkCore;
using PatrulhaBuracos.API.Domain.Interface.Repositories;
using PatrulhaBuracos.API.Infra.Context;
using PatrulhaBuracos.API.Infra.Generic;

namespace PatrulhaBuracos.API.Infra.Repositories
{
    public class PointRepository : OSMRepository<Point>, IPointRepository
    {
        readonly private OSMContext _context;

        public PointRepository(OSMContext context) : base(context)
        {
            _context = context;
        }
        public Point GetPoint(int? id)
        {
            var point = (
                from p in _context.Points
                where p.Id == id
                select p
                ).FirstOrDefault();
            return point;
        }

        public async Task<IEnumerable<Point>> GetPoints()
        {
            var points = await (
                from p in _context.Points
                select p
                ).ToListAsync();

            return points;
        }
    }
}
