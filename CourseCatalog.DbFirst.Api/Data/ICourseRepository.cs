using CourseCatalog.DbFirst.Api.Models;

namespace CourseCatalog.DbFirst.Api.Data;

public interface ICourseRepository
{
    Task<IReadOnlyList<CourseResponse>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<CourseResponse> CreateAsync(
        CreateCourseRequest request,
        int createdByUserId,
        CancellationToken cancellationToken);

    Task<bool> UpdateAsync(
        int id,
        CreateCourseRequest request,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}