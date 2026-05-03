using System.Text.RegularExpressions;
using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Common.Exceptions;

namespace ECommerce.Domain.ValueObject;

public class Sku
{
    public string Value { get; }
    private static readonly Regex _skuRegex =  new(@"^[A-Z0-9\-]{8,20}$");

    public Sku(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException(ProductErrors.InvalidSkuName);
        
        value = value.ToUpper();
        if(!_skuRegex.IsMatch(value))
            throw new DomainException(ProductErrors.InvalidSkuFormat);
        
        Value = value;
    }
    
    public override string ToString()=> Value;
}