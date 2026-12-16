

using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("other_relations")]
public class OtherRelation
{
    [Key]
    public int Id { get; set; }
    public required Geometry Geom { get; set; }
    [Column("osm_id")]
    public string? OsmId { get; set; }
    public string? Name { get; set; }
    public string? Type { get; set; }
    [Column("other_tags")]
    public string? OtherTags { get; set; }
}