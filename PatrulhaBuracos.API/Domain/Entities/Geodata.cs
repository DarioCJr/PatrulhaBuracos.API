using Entities;
using Entities.Generics;
using PatrulhaBuracos.API.Domain.Entities.Enumerator;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static System.Net.Mime.MediaTypeNames;

namespace PatrulhaBuracos.API.Domain.Entities
{
    public class Geodata : Base
    {
        [Required]
        public int IdForm { get; set; }
        [Required]
        public int IdRua { get; set; }
        [Required]
        public int IdBairro { get; set; }
        [Required]
        public int IdCidade { get; set; }
        [Required]
        public int IdEstado { get; set; }
        [Required]
        public Guid IdImage { get; set; }
        [Required]
        public GeodataStatus Status { get; set; } = 0;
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
        [ForeignKey(nameof(IdImage))]
        public Image Image { get; set; } = null!;
        [ForeignKey(nameof(IdForm))]
        public Form Form { get; set; } = null!;
    }
}
