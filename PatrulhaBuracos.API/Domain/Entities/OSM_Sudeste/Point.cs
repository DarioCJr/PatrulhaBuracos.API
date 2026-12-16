using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("points")]
public class Point
{
    [Key]
    public int Id { get; set; }

    [Column("geom")]
    public required Geometry Geom { get; set; }

    [Column("osm_id")]
    public string? OsmId { get; set; }

    public string? Name { get; set; }
    public string? Barrier { get; set; }
    public string? Highway { get; set; }
    public string? Ref { get; set; }

    [Column("address")]
    public string? Address { get; set; }

    [Column("is_in")]
    public string? IsIn { get; set; }

    public string? Place { get; set; }

    [Column("man_made")]
    public string? ManMade { get; set; }

    [Column("other_tags")]
    public string? OtherTags { get; set; }
}