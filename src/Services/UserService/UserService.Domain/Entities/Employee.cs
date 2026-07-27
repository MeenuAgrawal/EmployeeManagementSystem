using Shared.Commom.Entities;

namespace UserService.Domain.Entities;

public class Employee : BaseEntity
{
public Guid UserId { get; set; } 
public ApplicationUser ApplicationUser { get; set; } = default!;
public string EmployeeCode { get; set; } = string.Empty;
public string FirstName { get; set; } = string.Empty;
public string LastName { get; set; }  = string.Empty;
public Guid DepartmentId { get; set; }
public Department Department { get; set; } = default!;
public Guid DesignationId { get; set; }
public Designation Designation { get; set; } = default!;
public DateOnly JoiningDate { get; set; }
}
