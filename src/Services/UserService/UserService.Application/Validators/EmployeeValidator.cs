using FluentValidation;

namespace UserService.Application.Validators;

public class EmployeeValidator : AbstractValidator<CreateEmployeeCommand>
{
    public EmployeeValidator()
    {
        RuleFor(_=>_.DepartmentId).NotEqual(Guid.Empty);
        RuleFor(_=>_.DesignationId).NotEqual(Guid.Empty);
        RuleFor(_=>_.FirstName).NotEmpty().MaximumLength(50);
        RuleFor(_=>_.LastName).NotEmpty().MaximumLength(50);
        RuleFor(_=>_.Email).NotEmpty().EmailAddress();
        RuleFor(_=>_.Role).NotEmpty();
        RuleFor(_=>_.JoiningDate).NotEmpty();
    }
}
