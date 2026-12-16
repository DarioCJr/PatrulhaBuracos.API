using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

[Keyless]
[Table("spatial_ref_sys")]
public class SpatialRefSys
{
    public int Srid { get; set; }

    [Column("AUTH_NAME")]
    public string? AuthName { get; set; }

    [Column("AUTH_SRID")]
    public int? AuthSrid { get; set; }

    [Column("SRTEXT")]
    public string? Srtext { get; set; }
}