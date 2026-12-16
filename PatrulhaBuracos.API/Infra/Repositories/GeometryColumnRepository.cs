using Microsoft.EntityFrameworkCore;
using PatrulhaBuracos.API.Domain.Entities.OSM_Sudeste;
using PatrulhaBuracos.API.Domain.Interface.Repositories;
using PatrulhaBuracos.API.Domain.Interface.Repository;
using PatrulhaBuracos.API.Infra.Context;
using PatrulhaBuracos.API.Infra.Generic;
using System.Linq.Expressions;

namespace PatrulhaBuracos.API.Infra.Repositories
{
    public class GeometryColumnRepository : OSMRepository<GeometryColumn>, IGeometryColumnRepository
    {
        private readonly OSMContext _context;
        public GeometryColumnRepository(OSMContext context) : base(context)
        {
            _context = context;
        }

        public GeometryColumn GetGeometryColumn(GeometryColumn geometryColumn)
        {
            var geoCol = (
                         from col in _context.GeometryColumns
                         where col == geometryColumn
                         select col).FirstOrDefault();
            return geoCol;
        }

        public async Task<IEnumerable<GeometryColumn>> GetGeometryColumns()
        {
            var geoCols = await (from col in _context.GeometryColumns
                          select col).ToListAsync();
            return geoCols;
        }
    }
}
