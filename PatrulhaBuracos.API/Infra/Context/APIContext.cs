using Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PatrulhaBuracos.API.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Infra.Context
{
    public class APIContext : IdentityDbContext
    {
        public APIContext(DbContextOptions<APIContext> options) : base(options) { }
        public DbSet<Form> Forms { get; set; }
        public DbSet<Image> Images { get; set; }
        public DbSet<ApplicationUser> Users { get; set; }
        public DbSet<Geodata> Geobank { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
    }
    
}
