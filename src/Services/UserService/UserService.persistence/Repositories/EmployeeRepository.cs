using Microsoft.EntityFrameworkCore;
using UserService.Domain;
using UserService.Domain.Entities;

namespace UserService.persistence;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly ApplicationDbContext _applicationDbContext;

    public EmployeeRepository(ApplicationDbContext applicationDbContext)
    {
        _applicationDbContext = applicationDbContext;
    }

    public async Task<Employee?> AddAsync(Employee employee)
    {
        System.Console.WriteLine("Repository call");
        await _applicationDbContext.AddAsync(employee);
        await _applicationDbContext.SaveChangesAsync();
        return employee;
    }

    public async Task<Employee?> GetByUserId(Guid UserId)
    {
        return await _applicationDbContext.Employees.Where(_=>_.UserId == UserId).AsNoTracking().FirstOrDefaultAsync();
    }

    public async Task UpdateAsync(Employee employee)
    {
        _applicationDbContext.Update(employee);
        await _applicationDbContext.SaveChangesAsync();
    }
}
