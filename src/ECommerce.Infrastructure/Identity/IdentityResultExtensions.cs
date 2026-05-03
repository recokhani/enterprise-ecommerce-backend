using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Common.Models;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Infrastructure.Identity;

public static class IdentityResultExtensions
{
    public static Result ToIdentityResult(this IdentityResult result)
    {
        return result.Succeeded
            ? Result.Success()
            : Result.Failure(
                result.Errors.Select(e =>
                    new Error("Identity.Error", e.Description, ErrorType.Conflict)
                )
            );
    }
}