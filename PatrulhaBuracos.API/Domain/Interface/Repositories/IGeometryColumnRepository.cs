using PatrulhaBuracos.API.Domain.Entities.OSM_Sudeste;
using PatrulhaBuracos.API.Domain.Interface.Repositories.Generic;

namespace PatrulhaBuracos.API.Domain.Interface.Repositories
{
    public interface IGeometryColumnRepository : IOSMRepository<GeometryColumn>
    {
        GeometryColumn GetGeometryColumn(GeometryColumn geometryColumn);

        Task<IEnumerable<GeometryColumn>> GetGeometryColumns();
    }
}
