using MediatR;
using UserService.Application.Responses;

namespace UserService.Application.Commands;

public class LoginCommand : IRequest<LoginResponse>
{
    public string Email { get; set; }
    public string Password { get; set; }
}
