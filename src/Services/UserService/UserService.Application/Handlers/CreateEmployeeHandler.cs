using System.Threading.Tasks.Dataflow;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Shared.Commom.Exceptions;
using UserService.Domain;
using UserService.Domain.Entities;

namespace UserService.Application;

public class CreateEmployeeHandler : IRequestHandler<CreateEmployeeCommand, Guid>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateEmployeeHandler(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, IEmployeeRepository employeeRepository, IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
    }


    public async Task<Guid> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var userExists = await _userManager.FindByEmailAsync(request.Email);
            if (userExists != null)
            {
                throw new ConflictException("Email already exists");
            }
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                EmailConfirmed = true,

            };
            var password = "Emp@1234";
            var userResult = await _userManager.CreateAsync(user, password);

            if (!userResult.Succeeded)
            {
                throw new Exception(string.Join(",", userResult.Errors.Select(_ => _.Description)));
            }

            if (!await _roleManager.RoleExistsAsync(request.Role))
            {
                throw new NotFoundException($"Role: {request.Role} not found");
            }
            await _userManager.AddToRoleAsync(user, request.Role);

            var employeeCode =
           //$"EMP-{DateTime.UtcNow.Year}-{Guid.NewGuid().ToString()[..6].ToUpper()}";
           $"{DateTime.Now.Year}-{Guid.NewGuid().ToString().Substring(0, 3)}";

            var employee = new Employee
            {
                UserId = user.Id,
                FirstName = request.FirstName,
                LastName = request.LastName,
                DepartmentId = request.DepartmentId,
                DesignationId = request.DesignationId,
                JoiningDate = request.JoiningDate,
                IsActive = true,
                IsDeleted = false,
                EmployeeCode = employeeCode.ToString()
            };

            await _employeeRepository.AddAsync(employee);
            await _unitOfWork.CommitTransactionAsync();
            System.Console.WriteLine(employee.Id);
            return employee.Id;
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }

    }
}
