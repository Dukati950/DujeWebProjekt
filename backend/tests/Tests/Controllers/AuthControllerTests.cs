using Api.Controllers;
using Application.DTOs;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Tests.Controllers;

public class AuthControllerTests
{
    private readonly Mock<IAuthService> _authService = new(MockBehavior.Strict);
    private readonly AuthController _sut;

    public AuthControllerTests()
    {
        _sut = new AuthController(_authService.Object);
    }

    [Fact]
    public async Task Register_ReturnsCreatedWithUser()
    {
        var request = new RegisterRequest("alice", "alice@example.com", "password123");
        var user = new UserResponse(7, "alice", "alice@example.com", 2, "User", DateTime.UtcNow);
        _authService
            .Setup(s => s.RegisterAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var result = await _sut.Register(request, CancellationToken.None);

        var status = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status201Created, status.StatusCode);
        Assert.Same(user, status.Value);
        _authService.VerifyAll();
    }

    [Fact]
    public async Task Login_ReturnsOkWithLoginResponse()
    {
        var request = new LoginRequest("alice", "password123");
        var user = new UserResponse(7, "alice", "alice@example.com", 2, "User", DateTime.UtcNow);
        var login = new LoginResponse("token-abc", DateTime.UtcNow.AddHours(1), user);
        _authService
            .Setup(s => s.LoginAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(login);

        var result = await _sut.Login(request, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(login, ok.Value);
        _authService.VerifyAll();
    }
}
