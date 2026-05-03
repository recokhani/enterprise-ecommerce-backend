using ECommerce.Domain.Common.Errors;

namespace ECommerce.Domain.Common.Models;

public class Result
{
    public bool Succeeded { get; }
    public Error[]  Errors { get; }
    
    internal Result(bool succeeded, IEnumerable<Error> errors)
    {
        Succeeded = succeeded;
        Errors = errors.ToArray();
    }
    
    
    public static Result Success() => new (true, Array.Empty<Error>());
    public static Result Failure(IEnumerable<Error> errors) => new (false, errors);
   
}