using FluentValidation;
using UserService.Application.Commands;

namespace UserService.Application.Validators;

public class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        RuleFor(_=>_.Email).NotEmpty().EmailAddress();
        RuleFor(_=>_.Password).NotEmpty();
    }
}
