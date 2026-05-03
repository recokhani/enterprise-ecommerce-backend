namespace ECommerce.Domain.Common.Errors;

public static class ProductErrors
{
    public static Error NotFound(Guid id) => new ("Product.NotFound",$"product with id {id} not found",  ErrorType.NotFound);
    public static Error InvalidName => new("Product.InvalidName", "product name is required", ErrorType.Validation);
    public static Error InvalidCurrency => new("Product.InvalidCurrency", "product currency is not valid", ErrorType.Validation);
    public static Error InvalidPrice => new("Product.InvalidPrice", "product price must be greater than zero", ErrorType.Validation);
    public static Error InvalidStock => new("Product.InvalidStock", "product stock cannot be negative", ErrorType.Validation);
    public static Error DuplicateSku => new("Product.DuplicateSku", "A product with the same sku already exists", ErrorType.Conflict);
    public static Error InvalidSkuName => new("Product.InvalidSkuName", "Sku name is not valid", ErrorType.Validation);
    public static Error InvalidSkuFormat => new("Product.InvalidSkuFormat", "Sku format is not valid", ErrorType.Validation);
    public static Error CannotDeleteProductWithOrders => new ("Product.CannotDeleteProductWithOrders","Product cannot be deleted because it is used in orders.", ErrorType.Conflict);
    public static Error OutOfStock => new("Product.OutOfStock", "product is out of stock", ErrorType.Conflict);
    
}