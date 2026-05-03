using ECommerce.Domain.Common.Errors;

namespace ECommerce.Domain.Common.Exceptions;

public class DomainException : Exception
{
    public Error Error { get; }
    public DomainException(Error error): base(error.Message)
    {
        Error = error;
    }
}