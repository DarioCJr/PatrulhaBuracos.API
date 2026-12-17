
using Infra.Context;
using Infra.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PatrulhaBuracos.API.Domain.Entities;
using PatrulhaBuracos.API.Domain.Interface;
using PatrulhaBuracos.API.Domain.Interface.Repositories;
using PatrulhaBuracos.API.Domain.Interface.Repository;
using PatrulhaBuracos.API.Domain.Services;
using PatrulhaBuracos.API.Entensions;
using PatrulhaBuracos.API.Infra.Context;
using PatrulhaBuracos.API.Infra.Repositories;
using Scalar.AspNetCore;
using System.Text;

namespace PatrulhaBuracos.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            

            var builder = WebApplication.CreateBuilder(args);

            // Replace with your connection string.
            var connectionString1 = "server=localhost;user=root;password=;database=PatrBuraAPI";
            var connectionString2 = "server=localhost;user=readonly;password=;database=OSM_Sudeste";

            // Replace with your server version and type.
            // Use 'MariaDbServerVersion' for MariaDB.
            // Alternatively, use 'ServerVersion.AutoDetect(connectionString)'.
            // For common usages, see pull request #1233.
            var serverVersion = new MariaDbServerVersion(new Version(8, 0, 29));

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
                            .AddEntityFrameworkStores<APIContext>()
                            .AddDefaultTokenProviders();

            var secretKey = builder.Configuration["JWT:SecretKey"]
                                ?? throw new ArgumentException("Invalid Secret Key!");

            builder.Services.AddAuthentication(options =>
                            {
                                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                                options.DefaultForbidScheme = JwtBearerDefaults.AuthenticationScheme;
                            })
                .AddJwtBearer(options =>
                        {
                            options.SaveToken = true;
                            options.RequireHttpsMetadata = false;
                            options.TokenValidationParameters = new TokenValidationParameters()
                            {
                                ValidateIssuer = true,
                                ValidateAudience = true,
                                ValidateLifetime = true,
                                ValidateIssuerSigningKey = true,
                                ClockSkew = TimeSpan.Zero,
                                ValidAudience = builder.Configuration["JWT:ValidAudience"],
                                ValidIssuer = builder.Configuration["JWT:ValidIssuer"],
                                IssuerSigningKey = new SymmetricSecurityKey(
                                                   Encoding.UTF8.GetBytes(secretKey))
                            };

                         });

            builder.Services.AddAuthorization(options =>
            {
            options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
            });
            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddRateLimiter(options =>
            {
                options.AddFixedWindowLimiter("fixed", options =>
                {
                    options.PermitLimit = 3;
                    options.Window = TimeSpan.FromSeconds(10);
                    options.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
                    options.QueueLimit = 3;
                });
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            });

            builder.Services.AddRateLimiter(options =>
            {
                options.AddSlidingWindowLimiter("sliding", options =>
                {
                    options.PermitLimit = 5;
                    options.Window = TimeSpan.FromSeconds(3);
                    options.SegmentsPerWindow = 2;
                    options.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
                    options.QueueLimit = 2;
                });
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            });





            // Replace 'YourDbContext' with the name of your own DbContext derived class.
            builder.Services.AddDbContext<APIContext>(options =>
                options.UseMySql(connectionString1, serverVersion, 
                options => options.UseNetTopologySuite()));

            builder.Services.AddDbContext<OSMContext>(options =>
                options.UseMySql(connectionString2, serverVersion, 
                options => options.UseNetTopologySuite()));

            builder.Services.AddScoped<IFormRepository, FormRepository>();
            builder.Services.AddScoped<IGeodataRepository, GeodataRepository>();
            builder.Services.AddScoped<IMultipolygonRepository, MultipolygonRepository>();
            builder.Services.AddScoped<ILineRepository, LineRepository>();
            builder.Services.AddScoped<IPointRepository, PointRepository>();
            builder.Services.AddScoped<IImageRepository, ImageRepository>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<ITokenService, TokenService>();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
                app.ConfigureExceptionHandler();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();

            app.UseRateLimiter();


            app.UseDefaultFiles();

            app.UseStaticFiles();

            app.MapControllers();

            app.Run();

            
        }
    }
}
