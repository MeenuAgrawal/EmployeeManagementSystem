using MediatR;

namespace UserService.Application;

public class CreateEmployeeCommand : IRequest<Guid>
{
    public Guid UserId { get; set; }
    public string EmployeeCode { get; set; }
    public string FirstName { get; set; } 
    public string LastName { get; set; } 
    public Guid DepartmentId { get; set; }
    public Guid DesignationId { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }
    public DateOnly JoiningDate { get; set; }
}

