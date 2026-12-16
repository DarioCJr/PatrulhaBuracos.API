using Entities;
using PatrulhaBuracos.API.Domain.Entities;
using PatrulhaBuracos.API.Domain.Interface.Repository.Generic;
using PatrulhaBuracos.API.Pagination;

namespace PatrulhaBuracos.API.Domain.Interface.Repository
{
    public interface IGeodataRepository : IAPIRepository<Geodata>
    {
        Geodata GetGeodata(int id);
        Task<IEnumerable<Geodata>> GetGeobankAsync();

    }
}
