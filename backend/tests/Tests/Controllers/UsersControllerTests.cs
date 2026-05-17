using Api.Controllers;
using Application.DTOs;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Tests.Controllers;

public class UsersControllerTests
{
    private readonly Mock<IUserService> _service = new(MockBehavior.Strict);
    private readonly UsersController _sut;

    public UsersControllerTests()
    {
        _sut = new UsersController(_service.Object);
    }

    private static UserResponse SampleUser(int id = 1, int roleId = 2, string roleName = "User") =>
        new(id, "user" + id, $"user{id}@example.com", roleId, roleName, DateTime.UtcNow);

    [Fact]
    public async Task List_ReturnsOkWithUsers()
    {
        IReadOnlyList<UserResponse> users = new[] { SampleUser(1), SampleUser(2, 1, "Admin") };
        _service.Setup(s => s.ListAsync(It.IsAny<CancellationToken>())).ReturnsAsync(users);

        var result = await _sut.List(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(users, ok.Value);
    }

    [Fact]
    public async Task ListAssignable_ReturnsOkWithUsers()
    {
        IReadOnlyList<UserResponse> users = new[] { SampleUser(1) };
        _service.Setup(s => s.ListAssignableAsync(It.IsAny<CancellationToken>())).ReturnsAsync(users);

        var result = await _sut.ListAssignable(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(users, ok.Value);
    }

    [Fact]
    public async Task GetById_WhenExists_ReturnsOk()
    {
        var user = SampleUser(3);
        _service.Setup(s => s.GetByIdAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync(user);

        var result = await _sut.GetById(3, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(user, ok.Value);
    }

    [Fact]
    public async Task GetById_WhenMissing_ReturnsNotFound()
    {
        _service.Setup(s => s.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((UserResponse?)null);

        var result = await _sut.GetById(99, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task UpdateRole_ReturnsOkWithUpdatedUser()
    {
        var request = new UpdateUserRoleRequest(RoleId: 1);
        var updated = SampleUser(5, roleId: 1, roleName: "Admin");
        _service.Setup(s => s.UpdateRoleAsync(5, request, It.IsAny<CancellationToken>())).ReturnsAsync(updated);

        var result = await _sut.UpdateRole(5, request, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(updated, ok.Value);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent()
    {
        _service.Setup(s => s.DeleteAsync(6, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var result = await _sut.Delete(6, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        _service.Verify(s => s.DeleteAsync(6, It.IsAny<CancellationToken>()), Times.Once);
    }
}
