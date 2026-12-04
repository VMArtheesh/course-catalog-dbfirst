using CourseCatalog.DbFirst.Api.Data;
using CourseCatalog.DbFirst.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseCatalog.DbFirst.Api.Controllers;

[ApiController]
[Route("api/courses")]
[Authorize(Roles = "Student,Teacher")]
public sealed class CoursesController(ICourseRepository courses) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CourseResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var result = await courses.GetAllAsync(cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Teacher")]
    public async Task<ActionResult<CourseResponse>> Create(
        CreateCourseRequest request,
        CancellationToken cancellationToken)
    {
        var subject = User.FindFirst("sub")?.Value;

        if (!int.TryParse(subject, out var userId) || userId <= 0)
        {
            return Unauthorized();
        }

        try
        {
            var course = await courses.CreateAsync(
                request, userId, cancellationToken);

            return StatusCode(StatusCodes.Status201Created, course);
        }
        catch (DbUpdateException)
        {
            return Problem(
                title: "The course could not be saved.",
                statusCode: StatusCodes.Status500InternalServerError);
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> Update(
        int id,
        CreateCourseRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await courses.UpdateAsync(id, request, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var deleted = await courses.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}