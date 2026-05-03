using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Common.Exceptions;
using ECommerce.Domain.Entities;

namespace ECommerce.Domain.ValueObject;

public class Price
{
    public decimal Amount { get; }
    public string Currency { get; }
    
    public Price(decimal amount, string currency)
    {
        if (amount <= 0)
            throw new DomainException(ProductErrors.InvalidPrice);

        if (string.IsNullOrWhiteSpace(currency))
            throw new DomainException(ProductErrors.InvalidCurrency);
        
        Amount = amount;
        Currency = currency;
    }
    
    
    public override string ToString() => $"{Amount} {Currency}";
}