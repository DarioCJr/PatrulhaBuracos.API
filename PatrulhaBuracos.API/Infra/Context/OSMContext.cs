using Entities;
using Infra.Context;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PatrulhaBuracos.API.Domain.Entities;
using PatrulhaBuracos.API.Domain.Entities.OSM_Sudeste;

namespace PatrulhaBuracos.API.Infra.Context
{
    public class OSMContext : IdentityDbContext
    {
        public OSMContext(DbContextOptions<OSMContext> options) : base(options) { }
        public DbSet<GeometryColumn> GeometryColumns { get; set; }
        public DbSet<Line> Lines { get; set; }
        public DbSet<Multilinestring> Multilinestrings { get; set; }
        public DbSet<Multipolygon> Multipolygons { get; set; }
        public DbSet<OtherRelation> OtherRelations { get; set; }
        public DbSet<Point> Points { get; set; }
        public DbSet<SpatialRefSys> SpatialRefSys { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
    }
}
