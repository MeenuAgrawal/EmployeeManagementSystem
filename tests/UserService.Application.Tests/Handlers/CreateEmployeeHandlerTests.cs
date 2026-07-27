using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Moq;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using UserService.Application.Service;
using UserService.Domain;
using UserService.Domain.Entities;
using Xunit;
using UserService.Application.Tests.Handlers;
using Shared.Commom.Exceptions;

namespace UserService.Application.Tests;

public class CreateEmployeeHandlerTests
{
    private readonly Mock<IEmployeeRepository> _employeeReposiotryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
    private readonly Mock<RoleManager<ApplicationRole>> _roleManagerMock;
    private readonly CreateEmployeeHandler _handler;

    public CreateEmployeeHandlerTests()
    {
        _employeeReposiotryMock = new Mock<IEmployeeRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _userManagerMock = UserManagerMockHelper.Create();
        _roleManagerMock = RoleManagerMockHelper.Create();
        _handler = new CreateEmployeeHandler(_userManagerMock.Object, _roleManagerMock.Object,
        _employeeReposiotryMock.Object, _unitOfWorkMock.Object);
    }

    private CreateEmployeeCommand CreateCommand()
    {
        return new CreateEmployeeCommand
        {
            FirstName = "Meenu_Test",
            LastName = "Agrawal_Test",
            DepartmentId = Guid.NewGuid(),
            DesignationId = Guid.NewGuid(),
            Email = "Meenutest@gmail.com",
            Role = "Employee",
            JoiningDate = DateOnly.FromDateTime(DateTime.Today),
            //EmployeeCode = $"{DateTime.Now.Year}-{Guid.NewGuid().ToString().Substring(0, 3)}"
        };
    }

    [Fact]
    public async Task Handle_EmailAlreadyExists_ShouldThrowConflictException()
    {
        //Arrange
        var command = CreateCommand();
        var existingUser = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Email = command.Email
        };
        _userManagerMock
        .Setup(_ => _.FindByEmailAsync(command.Email))
        .ReturnsAsync(existingUser);


        //Act

        var exception = await Assert.ThrowsAsync<ConflictException>(() => _handler.Handle(command, CancellationToken.None));

        Assert.Equal("Email already exists", exception.Message);

        //verify krnge ki employee table m ya aspnetusers table m entity add to nhi hui h  or transaction

        _userManagerMock.Verify(_ => _.CreateAsync(It.IsAny<ApplicationUser>(),
         It.IsAny<string>()), Times.Never);

        _employeeReposiotryMock.Verify(_ => _.AddAsync(It.IsAny<Employee>()), Times.Never);

        _unitOfWorkMock.Verify(_ => _.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(_ => _.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWorkMock.Verify(_ => _.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
    [Fact]

    public async Task Handle_RoleDoesntExists_ShouldThrowNotFoundException()
    {

        var command = CreateCommand();
        _userManagerMock.Setup(_ => _.FindByEmailAsync(command.Email)).ReturnsAsync((ApplicationUser?)null);

        _userManagerMock.Setup(_ => _.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Success);

        _roleManagerMock.Setup(_ => _.RoleExistsAsync(command.Role)).ReturnsAsync(false);
        var exception = await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(command, CancellationToken.None));
        Assert.Equal($"Role: {command.Role} not found", exception.Message);

        _userManagerMock.Verify(_ => _.FindByEmailAsync(command.Email), Times.Once);
        _userManagerMock.Verify(_ => _.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()),
        Times.Once);
        _roleManagerMock.Verify(_ => _.RoleExistsAsync(command.Role), Times.Once);
        _userManagerMock.Verify(_ => _.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
        _employeeReposiotryMock.Verify(_ => _.AddAsync(It.IsAny<Employee>()), Times.Never);
        _unitOfWorkMock.Verify(_ => _.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(_ => _.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWorkMock.Verify(_ => _.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CreateUserFailed_ShouldThrowException()
    {
        var command = CreateCommand();

        _userManagerMock.Setup(_ => _.FindByEmailAsync(command.Email)).ReturnsAsync((ApplicationUser?)null);
        _userManagerMock.Setup(_ => _.CreateAsync(It.IsAny<ApplicationUser>(),
        It.IsAny<string>())).ReturnsAsync(IdentityResult.Failed(
            new IdentityError
            {
                Code = "PaaswordTooShort",
                Description = " Lenght of the password needs to be minimum 8"
            },
            new IdentityError
            {
                Code = "PasswordRequiresLower",
                Description = "Password must have lower case letter"
            }
        ));

        var exception = await Assert.ThrowsAsync<Exception>(() => _handler.Handle(command, CancellationToken.None));
        Assert.Contains("minimum 8", exception.Message);
        _userManagerMock.Verify(_ => _.FindByEmailAsync(command.Email), Times.Once);
        _userManagerMock.Verify(_ => _.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()),
        Times.Once);
        _roleManagerMock.Verify(_ => _.RoleExistsAsync(command.Role), Times.Never);
        _userManagerMock.Verify(_ => _.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
        _employeeReposiotryMock.Verify(_ => _.AddAsync(It.IsAny<Employee>()), Times.Never);
        _unitOfWorkMock.Verify(_ => _.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(_ => _.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWorkMock.Verify(_ => _.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_EmployeeRepositoryThrows_ShouldRollbackTransaction()
    {
        var command = CreateCommand();

        _userManagerMock.Setup(_ => _.FindByEmailAsync(command.Email)).ReturnsAsync((ApplicationUser?)null);
        _userManagerMock.Setup(_ => _.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Success);
        _roleManagerMock.Setup(_ => _.RoleExistsAsync(command.Role)).ReturnsAsync(true);
        _userManagerMock.Setup(_ => _.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Success);
        _employeeReposiotryMock.Setup(_ => _.AddAsync(It.IsAny<Employee>())).ThrowsAsync(new Exception("Database error"));
        var exception = await Assert.ThrowsAsync<Exception>(() => _handler.Handle(command, CancellationToken.None));
        Assert.Equal("Database error", exception.Message);

        _userManagerMock.Verify(_ => _.FindByEmailAsync(command.Email), Times.Once);
        _userManagerMock.Verify(_ => _.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Once);
        _roleManagerMock.Verify(_ => _.RoleExistsAsync(command.Role), Times.Once);
        _userManagerMock.Verify(_ => _.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Once);
        _employeeReposiotryMock.Verify(_ => _.AddAsync(It.IsAny<Employee>()), Times.Once);
        _unitOfWorkMock.Verify(_ => _.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(_ => _.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWorkMock.Verify(_ => _.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AddToRoleFails_ShouldRollback()
    {
        var command = CreateCommand();

        _userManagerMock.Setup(_ => _.FindByEmailAsync(command.Email)).ReturnsAsync((ApplicationUser?)null);
        _userManagerMock.Setup(_ => _.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Success);
        _roleManagerMock.Setup(_ => _.RoleExistsAsync(command.Role)).ReturnsAsync(true);
        _userManagerMock.Setup(_ => _.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>())).ThrowsAsync(new Exception("Database error"));
        var exception = await Assert.ThrowsAsync<Exception>(() => _handler.Handle(command, CancellationToken.None));
        Assert.Equal("Database error", exception.Message);

        _userManagerMock.Verify(_ => _.FindByEmailAsync(command.Email), Times.Once);
        _userManagerMock.Verify(_ => _.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Once);
        _roleManagerMock.Verify(_ => _.RoleExistsAsync(command.Role), Times.Once);
        _userManagerMock.Verify(_ => _.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Once);
        _employeeReposiotryMock.Verify(_ => _.AddAsync(It.IsAny<Employee>()), Times.Never);
        _unitOfWorkMock.Verify(_ => _.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(_ => _.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWorkMock.Verify(_ => _.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CommitTransactionFails_ShouldRollbackTransaction()
    {
        var command = CreateCommand();
        _userManagerMock.Setup(_ => _.FindByEmailAsync(command.Email)).ReturnsAsync((ApplicationUser?)null);
        _userManagerMock.Setup(_ => _.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Success);
        _roleManagerMock.Setup(_ => _.RoleExistsAsync(command.Role)).ReturnsAsync(true);
        _userManagerMock.Setup(_ => _.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Success);
        _employeeReposiotryMock.Setup(_ => _.AddAsync(It.IsAny<Employee>())).ReturnsAsync(new Employee());
        _unitOfWorkMock.Setup(_ => _.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(_ => _.CommitTransactionAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new Exception("Commit failed"));

        var exception = await Assert.ThrowsAsync<Exception>(() => _handler.Handle(command, CancellationToken.None));
        Assert.Equal("Commit failed", exception.Message);

        _userManagerMock.Verify(_ => _.FindByEmailAsync(command.Email), Times.Once);
        _userManagerMock.Verify(_ => _.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Once);
        _roleManagerMock.Verify(_ => _.RoleExistsAsync(command.Role), Times.Once);
        _userManagerMock.Verify(_ => _.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Once);
        _employeeReposiotryMock.Verify(_ => _.AddAsync(It.IsAny<Employee>()), Times.Once);
        _unitOfWorkMock.Verify(_ => _.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(_ => _.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(_ => _.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);


    }

    [Fact]
    public async Task Handle_ValidRequest_ShouldCreateEmployeeSuccessfully()
    {
        var command = CreateCommand();
        var userId = Guid.NewGuid();
        Employee? savedEmployee = null;


        _userManagerMock.Setup(_ => _.FindByEmailAsync(command.Email)).ReturnsAsync((ApplicationUser?)null);
        _userManagerMock.Setup(_ => _.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()))
        .Callback<ApplicationUser, string>((user, Password) =>
        {
            user.Id = userId;

        }).ReturnsAsync(IdentityResult.Success);
        _roleManagerMock.Setup(_ => _.RoleExistsAsync(command.Role)).ReturnsAsync(true);
        _userManagerMock.Setup(_ => _.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Success);
        _employeeReposiotryMock.Setup(_ => _.AddAsync(It.IsAny<Employee>()))
        .Callback<Employee>(e =>
        {
            savedEmployee = e;
        }).ReturnsAsync((Employee e) => e);

        _unitOfWorkMock.Setup(_ => _.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(_ => _.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var result = await _handler.Handle(command, CancellationToken.None);
        Assert.NotEqual(Guid.Empty, result);

        _userManagerMock.Verify(_ => _.FindByEmailAsync(command.Email), Times.Once);
        _userManagerMock.Verify(_ => _.CreateAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Once);
        _roleManagerMock.Verify(_ => _.RoleExistsAsync(command.Role), Times.Once);
        _userManagerMock.Verify(_ => _.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Once);
        _employeeReposiotryMock.Verify(_ => _.AddAsync(It.Is<Employee>(_ =>
        _.FirstName == command.FirstName &&
        _.LastName == command.LastName &&
        _.DepartmentId == command.DepartmentId &&
        _.DesignationId == command.DesignationId &&
        _.JoiningDate == command.JoiningDate &&
        _.UserId == userId &&
        _.IsActive &&
        !_.IsDeleted
        )), Times.Once);
        _unitOfWorkMock.Verify(_ => _.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(_ => _.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(_ => _.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }


}

