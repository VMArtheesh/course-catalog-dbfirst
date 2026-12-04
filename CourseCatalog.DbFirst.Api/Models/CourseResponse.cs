namespace CourseCatalog.DbFirst.Api.Models;

public sealed record CourseResponse(
    int Id,
    string Title,
    string Description,
    int CreatedByUserId);