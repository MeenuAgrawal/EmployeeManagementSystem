using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Moq;
using UserService.Application.Tests.Handlers;
using UserService.Domain.Entities;

namespace UserService.Application.Tests;

public static class SignInManagerMockHelper
{
    public static Mock<SignInManager<ApplicationUser>> Create(Mock<UserManager<ApplicationUser>> userManagerMock)
    {
       
        var contextAccessor = new Mock<IHttpContextAccessor>();
        var claimsFactory = new Mock<IUserClaimsPrincipalFactory<ApplicationUser>>();

        return new Mock<SignInManager<ApplicationUser>>(userManagerMock.Object, contextAccessor.Object, claimsFactory.Object, null, null, null, null);
    }
}
