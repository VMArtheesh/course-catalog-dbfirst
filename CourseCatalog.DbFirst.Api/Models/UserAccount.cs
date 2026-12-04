namespace CourseCatalog.DbFirst.Api.Models;
public sealed record UserAccount(
    int Id,
    string Name,
    string Email,
    string Designation,
    string PasswordHash);