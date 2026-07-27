using Microsoft.AspNetCore.Identity;
using Microsoft.VisualBasic;
using Moq;
using UserService.Application.Commands;
using UserService.Application.Tests.Handlers;
using UserService.Domain.Entities;

namespace UserService.Application.Tests;

public class LoginCommandHandlerTests
{
    private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
    private readonly Mock<SignInManager<ApplicationUser>> _signinManagerMock;
    private readonly Mock<IJWTokenService> _jwTokenServiceMock;
    private readonly LoginCommandHandler _handle;

    public LoginCommandHandlerTests()
    {
        _jwTokenServiceMock = new Mock<IJWTokenService>();
        _userManagerMock = UserManagerMockHelper.Create();
        _signinManagerMock = SignInManagerMockHelper.Create(_userManagerMock);
        _handle = new LoginCommandHandler(_jwTokenServiceMock.Object, _signinManagerMock.Object, _userManagerMock.Object);
    }

    private LoginCommand CreateCommand()
    {
        return new LoginCommand
        {
            Email = "Meenutest@gmail.com",
            Password = "Emp@1234"
        };
    }


    [Fact]
    public async Task Handle_InvalidUser_ShouldThrowUnauthorizedException()
    {
        var command = CreateCommand();

        _userManagerMock.Setup(_ => _.FindByEmailAsync(command.Email)).ReturnsAsync((ApplicationUser?)null);

        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _handle.Handle(command, CancellationToken.None));
        Assert.Equal("User is invalid", exception.Message);

        _userManagerMock.Verify(_ => _.FindByEmailAsync(command.Email), Times.Once);
        _signinManagerMock.Verify(_ => _.PasswordSignInAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()), Times.Never);
        _userManagerMock.Verify(_ => _.GetRolesAsync(It.IsAny<ApplicationUser>()), Times.Never);
        _jwTokenServiceMock.Verify(_ => _.GenerateTokenAsyc(It.IsAny<ApplicationUser>()), Times.Never);
    }
    [Fact]
    public async Task Handle_InvalidPassword_ShouldReturnFailedResponse()
    {
        var command = CreateCommand();
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = command.Email,
            UserName = command.Email
        };
        _userManagerMock.Setup(_ => _.FindByEmailAsync(command.Email)).ReturnsAsync(user);
        _signinManagerMock.Setup(_ => _.PasswordSignInAsync(user, command.Password, true, true)).ReturnsAsync(SignInResult.Failed);

        var result = await _handle.Handle(command, CancellationToken.None);
        Assert.Equal("Creds are invalid", result.Message);
        Assert.False(result.Success);
        Assert.Null(result.Token);

        _userManagerMock.Verify(_ => _.FindByEmailAsync(command.Email), Times.Once);
        _signinManagerMock.Verify(_ => _.PasswordSignInAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);
        _userManagerMock.Verify(_ => _.GetRolesAsync(It.IsAny<ApplicationUser>()), Times.Never);
        _jwTokenServiceMock.Verify(_ => _.GenerateTokenAsyc(It.IsAny<ApplicationUser>()), Times.Never);

    }

 [Fact]
    public async Task Handle_UserLockedOut_ShouldReturnLockedOutResponse()
    {
        var command = CreateCommand();
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = command.Email,
            UserName = command.Email
        };
        _userManagerMock.Setup(_ => _.FindByEmailAsync(command.Email)).ReturnsAsync(user);
        _signinManagerMock.Setup(_ => _.PasswordSignInAsync(user, command.Password, true, true)).ReturnsAsync(SignInResult.LockedOut);

        var result = await _handle.Handle(command, CancellationToken.None);
        Assert.Equal($"User {user.UserName} is locked out! Please try after a minute", result.Message);
        Assert.False(result.Success);
        Assert.Null(result.Token);

        _userManagerMock.Verify(_ => _.FindByEmailAsync(command.Email), Times.Once);
        _signinManagerMock.Verify(_ => _.PasswordSignInAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);
        _userManagerMock.Verify(_ => _.GetRolesAsync(It.IsAny<ApplicationUser>()), Times.Never);
        _jwTokenServiceMock.Verify(_ => _.GenerateTokenAsyc(It.IsAny<ApplicationUser>()), Times.Never);

    }


    [Fact]
    public async Task Handle_TokenException_ShouldThrowException()
    {
        var command = CreateCommand();
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = command.Email,
            UserName = command.Email

        };
        _userManagerMock.Setup(_ => _.FindByEmailAsync(command.Email)).ReturnsAsync(user);
        _signinManagerMock.Setup(_ => _.PasswordSignInAsync(user, command.Password, true, true)).ReturnsAsync(SignInResult.Success);
        _userManagerMock.Setup(_ => _.GetRolesAsync(user)).ReturnsAsync(new List<string>
        {
            "Employee"
        });
        _jwTokenServiceMock.Setup(_ => _.GenerateTokenAsyc(It.IsAny<ApplicationUser>())).ThrowsAsync(new Exception("Something went wrong!"));
        var exception = await Assert.ThrowsAsync<Exception>(() => _handle.Handle(command, CancellationToken.None));
        Assert.Equal("Something went wrong!", exception.Message);

        _userManagerMock.Verify(_ => _.FindByEmailAsync(command.Email), Times.Once);
        _signinManagerMock.Verify(_ => _.PasswordSignInAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);
        _userManagerMock.Verify(_ => _.GetRolesAsync(It.IsAny<ApplicationUser>()), Times.Once);
        _jwTokenServiceMock.Verify(_ => _.GenerateTokenAsyc(It.IsAny<ApplicationUser>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ValidLogin_ShouldLoginSuccessfully()
    {
        var command = CreateCommand();
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = command.Email,
            UserName = command.Email
        };
        _userManagerMock.Setup(_ => _.FindByEmailAsync(command.Email)).ReturnsAsync(user);
        _signinManagerMock.Setup(_ => _.PasswordSignInAsync(user, command.Password, It.IsAny<bool>(), It.IsAny<bool>())).ReturnsAsync(SignInResult.Success);
        _userManagerMock.Setup(_ => _.GetRolesAsync(user)).ReturnsAsync(new List<string>
        {
            "Admin"
        });
        _jwTokenServiceMock.Setup(_ => _.GenerateTokenAsyc(It.IsAny<ApplicationUser>())).ReturnsAsync("Fake_JWT_Token");
        var result = await _handle.Handle(command, CancellationToken.None);
        Assert.NotNull(result);
        Assert.Equal(command.Email, result.Email);
        Assert.NotEmpty(result.Role);
        Assert.Equal(user.Id, result.UserId);
        Assert.Equal(user.UserName, result.Name);
        Assert.Equal("Fake_JWT_Token", result.Token);
        Assert.Equal("Admin", result.Role.First());
        Assert.Equal($"User {result.Name} logged in successfully!", result.Message);
        Assert.True(result.Success);
        _userManagerMock.Verify(_ => _.FindByEmailAsync(command.Email), Times.Once);
        _signinManagerMock.Verify(_ => _.PasswordSignInAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()), Times.Once);
        _userManagerMock.Verify(_ => _.GetRolesAsync(It.IsAny<ApplicationUser>()), Times.Once);
        _jwTokenServiceMock.Verify(_ => _.GenerateTokenAsyc(It.IsAny<ApplicationUser>()), Times.Once);
    }

}
