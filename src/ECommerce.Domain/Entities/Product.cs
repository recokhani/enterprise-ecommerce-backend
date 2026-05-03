using ECommerce.Domain.Common;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Common.Exceptions;
using ECommerce.Domain.Events;
using ECommerce.Domain.ValueObject;

namespace ECommerce.Domain.Entities;

public class Product : BaseAuditableEntity
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    public Price Price { get; private set; }
    public int Stock { get; private set; }
    public Sku Sku { get; private set; }
    public bool IsActive { get; private set; }


    private Product()
    {
        
    }
    
    private Product(string name, string description, Price price, int stock, Sku sku)
    {
        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
        Sku = sku;
        IsActive = true;
    }

  
    public static Product Create(string name, string description, Price price, int stock, Sku sku)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException(ProductErrors.InvalidName);

        if (price.Amount <= 0)
            throw new DomainException(ProductErrors.InvalidPrice);

        if (stock < 0)
            throw new DomainException(ProductErrors.InvalidStock);

        var product =  new Product(name, description, price, stock, sku);
        
        product.AddDomainEvent(new ProductCreatedEvent(product.Id));
        return product;
    }

    public void ChangePrice(Price newPrice)
    {
        Price = newPrice;
    }

    public void DecreaseStock(int quantity)
    {
        if (Stock < quantity)
            throw new DomainException(ProductErrors.OutOfStock);

        Stock -= quantity;
    }

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
    
}