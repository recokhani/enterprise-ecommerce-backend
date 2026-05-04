using ECommerce.Domain.Enums;

namespace ECommerce.Api.Contracts.Products;

public record CreateProductRequest(string Name, string Description, decimal Price, string Currency, int Stock, string Sku);
