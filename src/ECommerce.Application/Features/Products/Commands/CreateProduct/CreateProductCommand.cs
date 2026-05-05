using ECommerce.Domain.Common.Interfaces;
using ECommerce.Domain.Common.Models;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.ValueObject;
using MediatR;
using Microsoft.Extensions.Logging;

/*builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});*/
namespace ECommerce.Application.Products.Commands.CreateProduct;

public record CreateProductCommand(string Name, string Description, decimal Price, string Currency, int Stock, string Sku): IRequest<Guid>;


public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>
{
    private readonly ILogger<CreateProductCommandHandler> _logger;
    private readonly IAppDbContext _dbContext;
    
    public CreateProductCommandHandler(IAppDbContext dbContext,  ILogger<CreateProductCommandHandler> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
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
        _logger.LogInformation("TEST LOG FROM API");
        _logger.LogError("TEST ERROR FROM API");
        return product.Id;
    }
}