using CourseCatalog.DbFirst.Api.Data.Generated;
using CourseCatalog.DbFirst.Api.Data;
using CourseCatalog.DbFirst.Api.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace CourseCatalog.DbFirst.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();

        var connectionString = builder.Configuration.GetConnectionString("CourseCatalog")
            ?? throw new InvalidOperationException(
                "The CourseCatalog connection string is missing.");

        builder.Services.AddDbContext<CourseCatalogDbContext>(options =>
            options.UseSqlServer(connectionString));

        builder.Services.AddScoped<UserRepository>();
        builder.Services.AddScoped<ICourseRepository, CourseRepository>();
        builder.Services.AddScoped<
            IPasswordHasher<RegisterRequest>, PasswordHasher<RegisterRequest>>();

        var signingKey = builder.Configuration["Jwt:SigningKey"]
            ?? throw new InvalidOperationException(
                "Set Jwt:SigningKey in the Day 3 project's User Secrets.");

        builder.Services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = "CourseCatalog.Api",
                    ValidateAudience = true,
                    ValidAudience = "CourseCatalog.Web",
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Convert.FromBase64String(signingKey)),
                    RoleClaimType = "role"
                };
            });

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();

        app.UseDefaultFiles();
        app.UseStaticFiles();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}