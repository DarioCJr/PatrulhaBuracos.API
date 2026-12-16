using Entities.Generics;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PatrulhaBuracos.API.Domain.Entities
{
    public class Geodata : Base
    {

        [Required]
        public int IdRua { get; set; }
        [Required]
        public int IdBairro { get; set; }
        [Required]
        public int IdCidade { get; set; }
        [Required]
        public int IdEstado { get; set; }
        [Required]
        public float Latitude { get; set; }
        [Required]
        public float Longitude { get; set; }
        [ForeignKey(nameof(IdRua))]
        public Line? Line { get; set; }
        [ForeignKey(nameof(IdBairro))]
        public Point? Point { get; set; }
        [ForeignKey(nameof(IdCidade))]
        public Multipolygon? CityMultipolygon { get; set; }
        [ForeignKey(nameof(IdEstado))]
        
        public Multipolygon? StateMultipolygon { get; set; }

    }
}
