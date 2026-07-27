using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Moq;
using UserService.Domain.Entities;

namespace UserService.Application.Tests.Handlers;

public static class RoleManagerMockHelper
{
    public static Mock<RoleManager<ApplicationRole>> Create()
    {
        var store = new Mock<IRoleStore<ApplicationRole>>();
        var roleValidators = new List<IRoleValidator<ApplicationRole>>();
        var keyNormalizer = new Mock<ILookupNormalizer>();
        var errors = new IdentityErrorDescriber();
        var logger = new Mock<ILogger<RoleManager<ApplicationRole>>>();

        return new Mock<RoleManager<ApplicationRole>>(
            store.Object,
            roleValidators,
            keyNormalizer.Object,
            errors,
            logger.Object
        );
    }
}
