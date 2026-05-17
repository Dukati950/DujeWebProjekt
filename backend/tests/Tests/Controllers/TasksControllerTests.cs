using Api.Controllers;
using Application.DTOs;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Tests.Controllers;

public class TasksControllerTests
{
    private readonly Mock<ITaskService> _service = new(MockBehavior.Strict);
    private readonly TasksController _sut;

    public TasksControllerTests()
    {
        _sut = new TasksController(_service.Object);
    }

    private static TaskResponse SampleTask(int id = 1, int projectId = 10) =>
        new(id, "Task " + id, "desc", projectId, "Project", 1, "ToDo", 2, "Medium", null, DateTime.UtcNow);

    [Fact]
    public async Task ListByProject_ReturnsOkWithTasks()
    {
        IReadOnlyList<TaskResponse> tasks = new[] { SampleTask(1), SampleTask(2) };
        _service.Setup(s => s.ListByProjectAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync(tasks);

        var result = await _sut.ListByProject(10, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(tasks, ok.Value);
    }

    [Fact]
    public async Task GetById_WhenExists_ReturnsOk()
    {
        var detail = new TaskDetailResponse(
            1, "t", null, 10, "p", 1, "ToDo", 2, "Medium", null, DateTime.UtcNow,
            Array.Empty<TaskAssignmentResponse>(), Array.Empty<CommentResponse>());
        _service.Setup(s => s.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(detail);

        var result = await _sut.GetById(1, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(detail, ok.Value);
    }

    [Fact]
    public async Task GetById_WhenMissing_ReturnsNotFound()
    {
        _service.Setup(s => s.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((TaskDetailResponse?)null);

        var result = await _sut.GetById(99, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Create_OverridesProjectIdFromRoute()
    {
        var bodyRequest = new CreateTaskRequest("title", "desc", ProjectId: 999, StatusId: 1, PriorityId: 2, DueDate: null);
        var created = SampleTask(7, projectId: 42);
        CreateTaskRequest? captured = null;
        _service
            .Setup(s => s.CreateAsync(It.IsAny<CreateTaskRequest>(), It.IsAny<CancellationToken>()))
            .Callback<CreateTaskRequest, CancellationToken>((r, _) => captured = r)
            .ReturnsAsync(created);

        var result = await _sut.Create(projectId: 42, bodyRequest, CancellationToken.None);

        var createdAt = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(TasksController.GetById), createdAt.ActionName);
        Assert.Equal(7, createdAt.RouteValues!["id"]);
        Assert.Same(created, createdAt.Value);
        Assert.NotNull(captured);
        Assert.Equal(42, captured!.ProjectId);
    }

    [Fact]
    public async Task Update_ReturnsOkWithUpdatedTask()
    {
        var request = new UpdateTaskRequest("new", null, 1, 2, null);
        var updated = SampleTask(3);
        _service.Setup(s => s.UpdateAsync(3, request, It.IsAny<CancellationToken>())).ReturnsAsync(updated);

        var result = await _sut.Update(3, request, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(updated, ok.Value);
    }

    [Fact]
    public async Task ChangeStatus_PassesStatusIdToService()
    {
        var request = new ChangeTaskStatusRequest(StatusId: 3);
        var updated = SampleTask(8);
        _service.Setup(s => s.ChangeStatusAsync(8, 3, It.IsAny<CancellationToken>())).ReturnsAsync(updated);

        var result = await _sut.ChangeStatus(8, request, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(updated, ok.Value);
        _service.VerifyAll();
    }

    [Fact]
    public async Task Delete_ReturnsNoContent()
    {
        _service.Setup(s => s.DeleteAsync(4, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var result = await _sut.Delete(4, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Assign_ReturnsOkWithAssignment()
    {
        var request = new AssignUserRequest(UserId: 5);
        var assignment = new TaskAssignmentResponse(5, "alice", 4, DateTime.UtcNow);
        _service.Setup(s => s.AssignUserAsync(4, 5, It.IsAny<CancellationToken>())).ReturnsAsync(assignment);

        var result = await _sut.Assign(4, request, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(assignment, ok.Value);
    }

    [Fact]
    public async Task Unassign_ReturnsNoContent()
    {
        _service.Setup(s => s.UnassignUserAsync(4, 5, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var result = await _sut.Unassign(4, 5, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        _service.Verify(s => s.UnassignUserAsync(4, 5, It.IsAny<CancellationToken>()), Times.Once);
    }
}
