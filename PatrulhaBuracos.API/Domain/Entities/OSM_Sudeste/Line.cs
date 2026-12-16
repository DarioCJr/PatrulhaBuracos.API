using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("lines")]
public class Line 
{
    [Key]
    public int Id { get; set; }
    public required Geometry Geom { get; set; }
    [Column("osm_id")]
    public string? OsmId { get; set; }
    public string? Name { get; set; }
    public string? Highway { get; set; }
    public string? Waterway { get; set; }
    public string? Aerialway { get; set; }
    public string? Barrier { get; set; }
    [Column("man_made")]
    public string? ManMade { get; set; }
    public string? Railway { get; set; }
    [Column("z_order")]
    public int? ZOrder { get; set; }
    [Column("other_tags")]
    public string? OtherTags { get; set; }
}