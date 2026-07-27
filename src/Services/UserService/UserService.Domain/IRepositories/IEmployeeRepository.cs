using UserService.Domain.Entities;

namespace UserService.Domain;

public interface IEmployeeRepository
{
    Task<Employee?> AddAsync(Employee employee);
    Task UpdateAsync(Employee employee);
    Task<Employee?> GetByUserId(Guid UserId);
}
