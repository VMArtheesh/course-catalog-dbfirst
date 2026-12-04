using System.Security.Claims;
using CourseCatalog.DbFirst.Api.Controllers;
using CourseCatalog.DbFirst.Api.Data;
using CourseCatalog.DbFirst.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace CourseCatalog.DbFirst.Api.Tests;

public sealed class CoursesControllerTests
{
    private readonly Mock<ICourseRepository> _repository = new();

    [Fact]
    public async Task GetAll_ReturnsCourses()
    {
        IReadOnlyList<CourseResponse> expected = new[]
        {
            new CourseResponse(1, "EF Core Basics", "Code First demo", 7)
        };

        _repository
            .Setup(repository => repository.GetAllAsync(CancellationToken.None))
            .ReturnsAsync(expected);

        var controller = new CoursesController(_repository.Object);

        var response = await controller.GetAll(CancellationToken.None);

        var result = Assert.IsType<OkObjectResult>(response.Result);
        Assert.Same(expected, result.Value);
    }

    [Fact]
    public async Task Create_WhenInsertSucceeds_ReturnsCreatedCourse()
    {
        var request = new CreateCourseRequest
        {
            Title = "EF Core Basics",
            Description = "Code First demo"
        };

        var savedCourse = new CourseResponse(
            1, request.Title, request.Description, 7);

        _repository
            .Setup(repository => repository.CreateAsync(
                request, 7, CancellationToken.None))
            .ReturnsAsync(savedCourse);

        var controller = CreateControllerWithUser();

        var response = await controller.Create(request, CancellationToken.None);

        var result = Assert.IsType<ObjectResult>(response.Result);
        Assert.Equal(StatusCodes.Status201Created, result.StatusCode);
        Assert.Equal(savedCourse, Assert.IsType<CourseResponse>(result.Value));
    }

    [Fact]
    public async Task Create_WhenDatabaseFails_ReturnsServerError()
    {
        var request = new CreateCourseRequest
        {
            Title = "EF Core Basics",
            Description = "Code First demo"
        };

        _repository
            .Setup(repository => repository.CreateAsync(
                request, 7, CancellationToken.None))
            .ThrowsAsync(new DbUpdateException("Simulated database failure."));

        var controller = CreateControllerWithUser();

        var response = await controller.Create(request, CancellationToken.None);

        var result = Assert.IsType<ObjectResult>(response.Result);
        Assert.Equal(StatusCodes.Status500InternalServerError, result.StatusCode);

        var problem = Assert.IsType<ProblemDetails>(result.Value);
        Assert.Equal("The course could not be saved.", problem.Title);
    }

    [Theory]
    [InlineData(true, typeof(NoContentResult))]
    [InlineData(false, typeof(NotFoundResult))]
    public async Task Update_ReturnsExpectedResult(
        bool courseExists, Type expectedResultType)
    {
        var request = new CreateCourseRequest
        {
            Title = "Updated course",
            Description = "Updated description"
        };

        _repository
            .Setup(repository => repository.UpdateAsync(
                1, request, CancellationToken.None))
            .ReturnsAsync(courseExists);

        var controller = new CoursesController(_repository.Object);

        var result = await controller.Update(1, request, CancellationToken.None);

        Assert.Equal(expectedResultType, result.GetType());
    }

    [Theory]
    [InlineData(true, typeof(NoContentResult))]
    [InlineData(false, typeof(NotFoundResult))]
    public async Task Delete_ReturnsExpectedResult(
        bool courseExists, Type expectedResultType)
    {
        _repository
            .Setup(repository => repository.DeleteAsync(1, CancellationToken.None))
            .ReturnsAsync(courseExists);

        var controller = new CoursesController(_repository.Object);

        var result = await controller.Delete(1, CancellationToken.None);

        Assert.Equal(expectedResultType, result.GetType());
    }
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void CourseRequest_RejectsBlankTitle(string title)
    {
        // Arrange
        var request = new CreateCourseRequest
        {
            Title = title,
            Description = "A valid course description"
        };
        var errors = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(
            request,
            new ValidationContext(request),
            errors,
            validateAllProperties: true);

        // Assert
        Assert.False(isValid);
        Assert.Contains(errors, error =>
            error.MemberNames.Contains(nameof(CreateCourseRequest.Title)));
    }
    private CoursesController CreateControllerWithUser()
    {
        return new CoursesController(_repository.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                        new[] { new Claim("sub", "7") }, "Test"))
                }
            }
        };
    }
}