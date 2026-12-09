using Entities.Generics;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Entities
{
    public class Form : Base
    {

        [Required]
        [StringLength(80)]
        public string Endereco { get; set; }
        [Required]
        public decimal Latitude { get; set; }
        [Required]
        public decimal Longitude { get; set; }
        [Required]
        [StringLength(300)]
        public string Arquivo { get; set; }
        [Required]
        [StringLength(80)]
        public string Email { get; set; }

        [Required]
        [StringLength(11)]
        public string NumContato { get; set; }

        public DateTime Data { get; set; } = DateTime.UtcNow;
    }
}
