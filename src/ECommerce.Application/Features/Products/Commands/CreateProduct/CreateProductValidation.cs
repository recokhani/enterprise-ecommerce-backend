using ECommerce.Domain.Enums;
using FluentValidation;

namespace ECommerce.Application.Products.Commands.CreateProduct;

public class CreateProductValidation : AbstractValidator<CreateProductCommand>
{
    public  CreateProductValidation()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("Product name must be 100 characters or less");

        RuleFor(x => x.Price)
            .NotNull();
        RuleFor(x => x.Currency)
            .NotEmpty()
            .Must(BeValidCurrency)
            .WithMessage("Currency must be one of: USD, EUR, IRR, JPY");

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0);
        
        RuleFor(x => x.Sku)
            .NotEmpty()
            .WithMessage("SKU is required")
            .DependentRules(() =>
            {
                RuleFor(x => x.Sku)
                    .Matches(@"^[A-Z0-9\-]{8,20}$")
                    .WithMessage("Invalid SKU format");
            });
    }
    
    private bool BeValidCurrency(string currency)
    {
        return Enum.TryParse<Currency>(currency, true, out _);
    }
}