using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using CourseCatalog.DbFirst.Api.Data;
using CourseCatalog.DbFirst.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace CourseCatalog.DbFirst.Api.Controllers;
[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    UserRepository users,
    IPasswordHasher<RegisterRequest> passwordHasher,
    IConfiguration configuration) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(
        RegisterRequest request, CancellationToken cancellationToken)
    {
        if (request.DateOfBirth is not { } dateOfBirth ||
            dateOfBirth > DateOnly.FromDateTime(DateTime.Today))
        {
            return BadRequest(new { message = "Enter a valid date of birth." });
        }

        var passwordHash = passwordHasher.HashPassword(request, request.Password);

        var created = await users.TryCreateAsync(
            request, passwordHash, cancellationToken);

        if (!created)
        {
            return Conflict(new { message = "That email is already registered." });
        }

        return StatusCode(
            StatusCodes.Status201Created, new { message = "Account created." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await users.FindByEmailAsync(request.Email, cancellationToken);

        if (user is null ||
            passwordHasher.VerifyHashedPassword(
                new RegisterRequest(),
                user.PasswordHash,
                request.Password) == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { message = "Invalid email or password." });
        }

        var signingKeyValue = configuration["Jwt:SigningKey"]
            ?? throw new InvalidOperationException(
                "Set Jwt:SigningKey in User Secrets.");

        var signingKey = new SymmetricSecurityKey(
            Convert.FromBase64String(signingKeyValue));

        var token = new JwtSecurityToken(
            issuer: "CourseCatalog.Api",
            audience: "CourseCatalog.Web",
            claims: new[]
            {
                new Claim(
                    JwtRegisteredClaimNames.Sub,
                    user.Id.ToString(CultureInfo.InvariantCulture)),
                new Claim("role", user.Designation)
            },
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: new SigningCredentials(
                signingKey, SecurityAlgorithms.HmacSha256));

        return Ok(new
        {
            token = new JwtSecurityTokenHandler().WriteToken(token),
            name = user.Name,
            role = user.Designation
        });
    }
}