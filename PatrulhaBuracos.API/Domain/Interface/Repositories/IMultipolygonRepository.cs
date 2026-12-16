using PatrulhaBuracos.API.Domain.Entities.DTOs;
using PatrulhaBuracos.API.Domain.Interface.Repositories.Generic;

namespace PatrulhaBuracos.API.Domain.Interface
{
    public interface IMultipolygonRepository : IOSMRepository<Multipolygon>
    {
        //Multipolygon GetMultilinestring(int id);

        //Task<IEnumerable<Multilinestring>> GetMultilinestrings();

        Multipolygon GetMultipolygon(int? id);

        Task<IEnumerable<Multipolygon>> GetMultipolygonsAsync();

        Task<GeodataDTO> ReverseGeocodeAsync(float lon, float lat);
    }
}
