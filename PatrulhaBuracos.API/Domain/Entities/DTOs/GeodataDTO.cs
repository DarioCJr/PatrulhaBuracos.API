using System.ComponentModel.DataAnnotations;

namespace PatrulhaBuracos.API.Domain.Entities.DTOs
{
    public class GeodataDTO
    {

        public int? IdRua { get; set; }

        public int? IdBairro { get; set; }

        public int? IdCidade { get; set; }

        public int? IdEstado { get; set; }

        public Guid IdImage { get; set; }
    }
}
