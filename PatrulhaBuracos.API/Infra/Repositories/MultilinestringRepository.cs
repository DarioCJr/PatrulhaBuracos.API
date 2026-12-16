using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Abstractions;
using PatrulhaBuracos.API.Domain.Interface.Repositories;
using PatrulhaBuracos.API.Infra.Context;
using PatrulhaBuracos.API.Infra.Generic;

namespace PatrulhaBuracos.API.Infra.Repositories
{
    public class MultilinestringRepository : OSMRepository<Multilinestring>, IMultilinestringRepository
    {
        readonly private OSMContext _context;

        public MultilinestringRepository(OSMContext context) : base(context)
        {
            _context = context;
        }
        public Multilinestring GetMultilinestring(int id)
        {
            var multiLine = (
                from ml in _context.Multilinestrings
                where ml.Id == id
                select ml

                ).FirstOrDefault();
            return multiLine;
        }

        public async Task<IEnumerable<Multilinestring>> GetMultilinestrings()
        {
            var multiLines = await (
                from ml in _context.Multilinestrings
                select ml
                ).ToListAsync();

            return multiLines;
        }
    }
}
