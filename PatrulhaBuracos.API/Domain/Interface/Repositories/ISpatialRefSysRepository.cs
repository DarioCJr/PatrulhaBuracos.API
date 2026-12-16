using PatrulhaBuracos.API.Domain.Interface.Repositories.Generic;

namespace PatrulhaBuracos.API.Domain.Interface.Repositories
{
    public interface ISpatialRefSysRepository : IOSMRepository<SpatialRefSys>
    {
        SpatialRefSys GetSpatialRefSys(SpatialRefSys spatialRefSys);

        Task<IEnumerable<SpatialRefSys>> GetAllSpatialRefSys();

    }
}
