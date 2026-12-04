using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using CourseCatalog.DbFirst.Api;
using CourseCatalog.DbFirst.Api.Data;
using CourseCatalog.DbFirst.Api.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using Moq;
using Xunit;

namespace CourseCatalog.DbFirst.Api.Tests;

public sealed class CourseAuthorizationTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public CourseAuthorizationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData("GET", null, HttpStatusCode.Unauthorized)]
    [InlineData("GET", "Student", HttpStatusCode.OK)]
    [InlineData("POST", "Student", HttpStatusCode.Forbidden)]
    [InlineData("POST", "Teacher", HttpStatusCode.Created)]
    public async Task Courses_EnforcesAccessRules(
        string method, string? role, HttpStatusCode expectedStatus)
    {
        var repository = new Mock<ICourseRepository>();

        repository
            .Setup(repo => repo.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<CourseResponse>)Array.Empty<CourseResponse>());

        repository
            .Setup(repo => repo.CreateAsync(
                It.IsAny<CreateCourseRequest>(), 7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CourseResponse(
                1, "EF Core Basics", "Code First demo", 7));

        using var app = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<ICourseRepository>();
                services.AddScoped<ICourseRepository>(_ => repository.Object);
            });
        });

        using var client = app.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

        using var request = new HttpRequestMessage(
            new HttpMethod(method), "/api/courses");

        if (role is not null)
        {
            var configuration = app.Services.GetRequiredService<IConfiguration>();
            request.Headers.Authorization = new AuthenticationHeaderValue(
                "Bearer", CreateToken(configuration, role));
        }

        if (method == "POST")
        {
            request.Content = JsonContent.Create(new
            {
                title = "EF Core Basics",
                description = "Code First demo"
            });
        }

        using var response = await client.SendAsync(request);

        Assert.Equal(expectedStatus, response.StatusCode);

        if (expectedStatus == HttpStatusCode.Forbidden)
        {
            repository.VerifyNoOtherCalls();
        }
    }

    private static string CreateToken(IConfiguration configuration, string role)
    {
        var signingKey = configuration["Jwt:SigningKey"]
            ?? throw new InvalidOperationException(
                "Set Jwt:SigningKey in the Day 3 project's User Secrets.");

        var key = new SymmetricSecurityKey(Convert.FromBase64String(signingKey));

        var token = new JwtSecurityToken(
            issuer: "CourseCatalog.Api",
            audience: "CourseCatalog.Web",
            claims: new[]
            {
                new Claim("sub", "7"),
                new Claim("role", role)
            },
            expires: DateTime.UtcNow.AddMinutes(5),
            signingCredentials: new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}