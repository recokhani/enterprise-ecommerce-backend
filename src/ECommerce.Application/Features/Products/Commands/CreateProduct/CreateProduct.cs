using ECommerce.Domain.Common.Interfaces;
using ECommerce.Domain.Common.Models;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.ValueObject;
using MediatR;
/*builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});*/
namespace ECommerce.Application.Products.Commands.CreateProduct;

public record CreateProductCommand(string Name, string Description, decimal Price, string Currency, int Stock, string Sku): IRequest<Guid>;


public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>
{
    private readonly IAppDbContext _dbContext;
    
    public CreateProductCommandHandler(IAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = Product.Create(
            request.Name,
            request.Description,
            new Price(request.Price,  request.Currency),
            request.Stock,
            new Sku(request.Sku)
        );
        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return product.Id;
    }
}