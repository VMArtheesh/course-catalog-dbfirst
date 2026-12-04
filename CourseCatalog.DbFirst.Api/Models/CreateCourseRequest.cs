using System.ComponentModel.DataAnnotations;

namespace CourseCatalog.DbFirst.Api.Models;

public sealed class CreateCourseRequest
{
    [Required, StringLength(150)]
    public string Title { get; init; } = "";

    [Required, StringLength(1000)]
    public string Description { get; init; } = "";
}