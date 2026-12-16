using Microsoft.EntityFrameworkCore;
using PatrulhaBuracos.API.Domain.Interface.Repositories;
using PatrulhaBuracos.API.Infra.Context;
using PatrulhaBuracos.API.Infra.Generic;

namespace PatrulhaBuracos.API.Infra.Repositories
{
    public class SpatialRefSysRepository : OSMRepository<SpatialRefSys>, ISpatialRefSysRepository
    {
        readonly private OSMContext _context;

        public SpatialRefSysRepository(OSMContext context) : base(context)
        {
            _context = context;
        }

        public SpatialRefSys GetSpatialRefSys(SpatialRefSys spatialRefSys)
        {
            var spatialRef = (
                from spr in _context.SpatialRefSys
                where spr == spatialRefSys
                select spr
                ).FirstOrDefault();

            return spatialRef;
        }
        public async Task<IEnumerable<SpatialRefSys>> GetAllSpatialRefSys()
        {
            var spatialRefs = await (
                from spr in _context.SpatialRefSys
                select spr
                ).ToListAsync();

            return spatialRefs;
        }
    }
}
