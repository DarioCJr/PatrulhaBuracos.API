using PatrulhaBuracos.API.Domain.Entities.Enumerator;

namespace PatrulhaBuracos.API.Domain.Entities.DTOs
{
    public sealed class UpdateGeodataStatusRequest
    {
        public GeodataStatus Status { get; set; }
    }

}