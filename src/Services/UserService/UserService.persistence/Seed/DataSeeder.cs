using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UserService.Domain;
using UserService.Domain.Entities;

namespace UserService.persistence;

public static class DataSeeder
{
    public static async Task RoleSeedAsync(RoleManager<ApplicationRole> roleManager, ApplicationDbContext context)
    {
        var roles = new[]
        {
            "Admin","Manager","HR","Employee"
        };
        foreach(var role in roles)
        {
            var exists = await roleManager.RoleExistsAsync(role);
            if(!exists)
            {
                await roleManager.CreateAsync(new ApplicationRole
                {
                    Name = role
                });
            }
        }

        //Department

    if(!await context.Departments.AnyAsync())
        {
            context.Departments.AddRange( 
                new Department
            {
                Code = "IT",
                Name="Information Technology",
                Description ="IT Department"
            },
            new Department
            {
                Code = "HR",
                Name="Human Resource",
                Description ="HR Department"
            },
            new Department
            {
                Code = "ADM",
                Name="Admin",
                Description ="Admin Department"
            },
            new Department
            {
                Code = "FIN",
                Name="Finance",
                Description ="FIN Department"
            }
            );
        }

        if(!await context.Designations.AnyAsync())
        {
            context.Designations.AddRange(
                new Designation
            {
                Code = "SE",
                Name = "Software Engineer",
                Description = "Software Development Role"
            },
            new Designation
            {
                Code = "SSE",
                Name = "Senior Software Engineer",
                Description = "Senior Development Role"
            },
            new Designation
            {
                Code = "PM",
                Name = "Project Manager",
                Description = "Project Management Role"
            }
            );
        }

        await context.SaveChangesAsync();
    }
}
