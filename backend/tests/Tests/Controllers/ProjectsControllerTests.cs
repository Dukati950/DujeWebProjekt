using Api.Controllers;
using Application.DTOs;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Tests.Controllers;

public class ProjectsControllerTests
{
    private readonly Mock<IProjectService> _service = new(MockBehavior.Strict);
    private readonly ProjectsController _sut;

    public ProjectsControllerTests()
    {
        _sut = new ProjectsController(_service.Object);
    }

    private static ProjectResponse SampleProject(int id = 1) =>
        new(id, "Project " + id, "desc", 10, "owner", DateTime.UtcNow, null);

    [Fact]
    public async Task List_ReturnsOkWithProjects()
    {
        IReadOnlyList<ProjectResponse> projects = new[] { SampleProject(1), SampleProject(2) };
        _service.Setup(s => s.ListAsync(It.IsAny<CancellationToken>())).ReturnsAsync(projects);

        var result = await _sut.List(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(projects, ok.Value);
        _service.VerifyAll();
    }

    [Fact]
    public async Task GetById_WhenExists_ReturnsOk()
    {
        var detail = new ProjectDetailResponse(1, "p", null, 10, "o", DateTime.UtcNow, null, Array.Empty<TaskResponse>());
        _service.Setup(s => s.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(detail);

        var result = await _sut.GetById(1, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(detail, ok.Value);
    }

    [Fact]
    public async Task GetById_WhenMissing_ReturnsNotFound()
    {
        _service.Setup(s => s.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((ProjectDetailResponse?)null);

        var result = await _sut.GetById(99, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtAction()
    {
        var request = new CreateProjectRequest("name", "desc", null);
        var created = SampleProject(5);
        _service.Setup(s => s.CreateAsync(request, It.IsAny<CancellationToken>())).ReturnsAsync(created);

        var result = await _sut.Create(request, CancellationToken.None);

        var createdAt = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(ProjectsController.GetById), createdAt.ActionName);
        Assert.Equal(5, createdAt.RouteValues!["id"]);
        Assert.Same(created, createdAt.Value);
    }

    [Fact]
    public async Task Update_ReturnsOkWithUpdatedProject()
    {
        var request = new UpdateProjectRequest("new", null, null);
        var updated = SampleProject(3);
        _service.Setup(s => s.UpdateAsync(3, request, It.IsAny<CancellationToken>())).ReturnsAsync(updated);

        var result = await _sut.Update(3, request, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(updated, ok.Value);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent()
    {
        _service.Setup(s => s.DeleteAsync(4, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var result = await _sut.Delete(4, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        _service.Verify(s => s.DeleteAsync(4, It.IsAny<CancellationToken>()), Times.Once);
    }
}
