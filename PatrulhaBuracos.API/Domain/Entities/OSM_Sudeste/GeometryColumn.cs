using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace PatrulhaBuracos.API.Domain.Entities.OSM_Sudeste
{
    [Table("geometry_columns")]
    [Keyless]
    
    public class GeometryColumn
    {
        
        [Column("F_TABLE_CATALOG")]
        public string? FTableCatalog { get; set; }
        [Column("F_TABLE_SCHEMA")]
        public string? FTableSchema { get; set; }
        [Column("F_TABLE_NAME")]
        public required string FTableName { get; set; }
        [Column("F_GEOMETRY_COLUMN")]
        public required string FGeometryColumn { get; set; }
        [Column("COORD_DIMENSION")]
        public int? CoordDimension { get; set; }
        public int? Srid { get; set; }
        public required string Type { get; set; }
    }
}
