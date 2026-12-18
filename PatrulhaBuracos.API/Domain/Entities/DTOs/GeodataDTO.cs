using PatrulhaBuracos.API.Domain.Entities.Enumerator;
using System.ComponentModel.DataAnnotations;

namespace PatrulhaBuracos.API.Domain.Entities.DTOs
{
    public class GeodataDTO
    {
        public int IdForm { get; set; }
        public int? IdRua { get; set; }

        public int? IdBairro { get; set; }

        public int? IdCidade { get; set; }

        public int? IdEstado { get; set; }
        public float? latitude { get; set; }
        public float? longitude { get; set; }

        public Guid IdImage { get; set; }

        public GeodataStatus Status { get; set; }
    }
}
