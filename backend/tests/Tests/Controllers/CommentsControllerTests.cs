using Api.Controllers;
using Application.DTOs;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Tests.Controllers;

public class CommentsControllerTests
{
    private readonly Mock<ICommentService> _service = new(MockBehavior.Strict);
    private readonly CommentsController _sut;

    public CommentsControllerTests()
    {
        _sut = new CommentsController(_service.Object);
    }

    [Fact]
    public async Task ListByTask_ReturnsOkWithComments()
    {
        IReadOnlyList<CommentResponse> comments = new[]
        {
            new CommentResponse(1, "hi", 4, 7, "alice", DateTime.UtcNow),
            new CommentResponse(2, "lo", 4, 8, "bob", DateTime.UtcNow),
        };
        _service.Setup(s => s.ListByTaskAsync(4, It.IsAny<CancellationToken>())).ReturnsAsync(comments);

        var result = await _sut.ListByTask(4, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(comments, ok.Value);
    }

    [Fact]
    public async Task Create_OverridesTaskIdFromRoute()
    {
        var bodyRequest = new CreateCommentRequest("hello", TaskItemId: 999);
        var created = new CommentResponse(11, "hello", 42, 7, "alice", DateTime.UtcNow);
        CreateCommentRequest? captured = null;
        _service
            .Setup(s => s.CreateAsync(It.IsAny<CreateCommentRequest>(), It.IsAny<CancellationToken>()))
            .Callback<CreateCommentRequest, CancellationToken>((r, _) => captured = r)
            .ReturnsAsync(created);

        var result = await _sut.Create(taskId: 42, bodyRequest, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(created, ok.Value);
        Assert.NotNull(captured);
        Assert.Equal(42, captured!.TaskItemId);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent()
    {
        _service.Setup(s => s.DeleteAsync(5, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var result = await _sut.Delete(5, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        _service.Verify(s => s.DeleteAsync(5, It.IsAny<CancellationToken>()), Times.Once);
    }
}
