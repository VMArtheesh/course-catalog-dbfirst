using System.ComponentModel.DataAnnotations;

namespace CourseCatalog.DbFirst.Api.Models;
public sealed class RegisterRequest
{
    [Required, StringLength(100)]
    public string Name { get; init; } = "";

    [Required]
    public DateOnly? DateOfBirth { get; init; }

    [Required, RegularExpression("^(Student|Teacher)$")]
    public string Designation { get; init; } = "";

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; init; } = "";

    [Required, StringLength(128, MinimumLength = 8)]
    public string Password { get; init; } = "";
}