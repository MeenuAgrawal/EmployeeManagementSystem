using MediatR;
using Microsoft.AspNetCore.Identity;
using UserService.Application.Service;
using UserService.Application.Responses;
using UserService.Domain.Entities;
using UserService.Application.Commands;
using Shared.Commom.Exceptions;

namespace UserService.Application;

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IJWTokenService _jWTokenService;

    public LoginCommandHandler(IJWTokenService jWTokenService, SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
    {
        _jWTokenService = jWTokenService;
        _signInManager = signInManager;
        _userManager = userManager;
    }

    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
       
            var hasUser = await _userManager.FindByEmailAsync(request.Email);
            if (hasUser is null)
            {
                throw new UnauthorizedAccessException("User is invalid");
            }
            var loginResult = await _signInManager.PasswordSignInAsync(hasUser, request.Password, true, true);
            if (loginResult.Succeeded)
            {
                var userRoles = await _userManager.GetRolesAsync(hasUser);
                var token = await _jWTokenService.GenerateTokenAsyc(hasUser);
                return new LoginResponse
                {
                    Token = token,
                    Email = hasUser.Email!,
                    Role = userRoles.ToList(),
                    Name = hasUser.UserName!,
                    UserId = hasUser.Id,
                    Success = true,
                    Message = $"User {hasUser.UserName} logged in successfully!"
                };
            }
            if (loginResult.IsLockedOut)
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = $"User {hasUser.UserName} is locked out! Please try after a minute"
                };
            }
            if (!loginResult.Succeeded)
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = "Creds are invalid"
                };
            }
            return new LoginResponse
            {
                Success = false,
                Message = "Something went wrong!"
            };
    }
}
