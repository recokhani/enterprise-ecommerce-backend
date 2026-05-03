using FluentValidation;

namespace ECommerce.Application.Products.Commands.CreateProduct;

public class CreateProductValidation : AbstractValidator<CreateProductCommand>
{
    public  CreateProductValidation()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Price)
            .GreaterThan(0);

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.Sku)
            .NotEmpty()
            .MinimumLength(5)
            .MaximumLength(20);
    }
}