using Entities.Generics;
using PatrulhaBuracos.API.Domain.Entities;
using PatrulhaBuracos.API.Domain.Entities.DTOs;
using PatrulhaBuracos.API.Domain.Interface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Entities
{
    public class FormDTO
    {
        public GeodataDTO Geodata { get; set; }
        public float Latitude { get; set; }
        public float Longitude { get; set; }
        public string Arquivo { get; set; }
        public string Email { get; set; }
        public string NumContato { get; set; }
        public DateTime Data { get; set; } = DateTime.UtcNow;

    }
}
