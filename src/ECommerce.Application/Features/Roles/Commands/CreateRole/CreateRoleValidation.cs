using ECommerce.Application.Features.Roles.Commands.CreateRole;
using FluentValidation;

namespace ECommerce.Application.Products.Commands.CreateProduct;

public class CreateRoleValidation : AbstractValidator<CreateRoleCommand>
{
    public CreateRoleValidation()
    {
        RuleFor(x => x.RoleName)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(50)
            .WithMessage("role name is required");
        
    }
}