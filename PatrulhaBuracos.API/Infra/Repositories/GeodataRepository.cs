using Entities;
using Infra.Context;
using Microsoft.EntityFrameworkCore;
using PatrulhaBuracos.API.Domain.Entities;
using PatrulhaBuracos.API.Domain.Interface.Repository;
using PatrulhaBuracos.API.Domain.Interface.Repository.Generic;
using PatrulhaBuracos.API.Infra.Generic;
using PatrulhaBuracos.API.Pagination;
using System.Linq.Expressions;

namespace PatrulhaBuracos.API.Infra.Repositories
{
    public class GeodataRepository : APIRepository<Geodata>, IGeodataRepository
    {

        private readonly APIContext _context;

        public GeodataRepository(APIContext context) : base(context)
        {
            _context = context;
        }

        public Geodata GetGeodata(int id)
        {
            var geodata =
                (
                from f in _context.Geobank
                where f.Id == id
                select f
                ).First();

            return geodata;
        }


        public async Task<IEnumerable<Geodata>> GetGeobankAsync()
        {
            var geobank =
                (
                from f in _context.Geobank
                select f
                ).ToListAsync();

            return await geobank;
        }
    }
}
