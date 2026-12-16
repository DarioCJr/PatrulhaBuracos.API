using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Multipolygon
{
    [Key]
    public int Id { get; set; }
    public required Geometry Geom { get; set; }
    [Column("osm_id")]
    public string? OsmId { get; set; }
    [Column("osm_way_id")]
    public string? OsmWayId { get; set; }
    public string? Name { get; set; }
    public string? Type { get; set; }
    public string? Aeroway { get; set; }
    public string? Amenity { get; set; }
    [Column("admin_level")]
    public string? AdminLevel { get; set; }
    public string? Barrier { get; set; }
    public string? Boundary { get; set; }
    public string? Building { get; set; }
    public string? Craft { get; set; }
    public string? Geological { get; set; }
    public string? Historic { get; set; }
    [Column("land_area")]
    public string? LandArea { get; set; }
    public string? Landuse { get; set; }
    public string? Leisure { get; set; }
    [Column("man_made")]
    public string? ManMade { get; set; }
    public string? Military { get; set; }
    public string? Natural { get; set; }
    public string? Office { get; set; }
    public string? Place { get; set; }
    public string? Shop { get; set; }
    public string? Sport { get; set; }
    public string? Tourism { get; set; }
    [Column("other_tags")]
    public string? OtherTags { get; set; }
}