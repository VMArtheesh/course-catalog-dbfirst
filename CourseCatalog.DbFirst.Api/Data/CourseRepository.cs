using CourseCatalog.DbFirst.Api.Data.Generated;
using CourseCatalog.DbFirst.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseCatalog.DbFirst.Api.Data;

public sealed class CourseRepository(CourseCatalogDbContext db)
    : ICourseRepository
{
    public async Task<IReadOnlyList<CourseResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await db.Courses
            .AsNoTracking()
            .OrderBy(course => course.Id)
            .Select(course => new CourseResponse(
                course.Id,
                course.Title,
                course.Description,
                course.CreatedByUserId))
            .ToListAsync(cancellationToken);
    }

    public async Task<CourseResponse> CreateAsync(
        CreateCourseRequest request,
        int createdByUserId,
        CancellationToken cancellationToken)
    {
        var course = new Course
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            CreatedByUserId = createdByUserId
        };

        db.Courses.Add(course);
        await db.SaveChangesAsync(cancellationToken);

        return new CourseResponse(
            course.Id,
            course.Title,
            course.Description,
            course.CreatedByUserId);
    }

    public async Task<bool> UpdateAsync(
        int id,
        CreateCourseRequest request,
        CancellationToken cancellationToken)
    {
        var title = request.Title.Trim();
        var description = request.Description.Trim();

        var affectedRows = await db.Courses
            .Where(course => course.Id == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(course => course.Title, title)
                .SetProperty(course => course.Description, description),
                cancellationToken);

        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var affectedRows = await db.Courses
            .Where(course => course.Id == id)
            .ExecuteDeleteAsync(cancellationToken);

        return affectedRows > 0;
    }
}