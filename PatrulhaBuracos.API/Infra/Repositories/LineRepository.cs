using Microsoft.EntityFrameworkCore;
using PatrulhaBuracos.API.Domain.Interface.Repositories;
using PatrulhaBuracos.API.Infra.Context;
using PatrulhaBuracos.API.Infra.Generic;

namespace PatrulhaBuracos.API.Infra.Repositories
{
    public class LineRepository : OSMRepository<Line>, ILineRepository
    {
        readonly private OSMContext _context;

        public LineRepository(OSMContext context) : base(context)
        {
            _context = context;
        }

        public Line GetLine(int? id)
        {
            var line = (
                from l in _context.Lines
                where l.Id == id
                select l
                ).FirstOrDefault();
            return line;
        }

        public async Task<IEnumerable<Line> >GetLines()
        {
            var lines = await (
                from l in _context.Lines
                select l
                ).ToListAsync();

            return lines;
        }
    }
}
