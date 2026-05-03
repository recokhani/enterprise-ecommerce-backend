namespace ECommerce.Domain.Common.Errors;

public static class UserErrors
{
    public static Error NotFound(Guid userId) =>
        new(
            "User.NotFound",
            $"User with id '{userId}' was not found",
            ErrorType.NotFound
        );

    public static Error InvalidEmail =>
        new(
            "User.EmailInvalid",
            "Email format is invalid",
            ErrorType.Validation
        );

    public static Error CannotDeleteAdmin =>
        new("User.CannotDeleteAdmin",
            "Admin user can't be deleted",
            ErrorType.Conflict);
    
    public static Error EmailExists(string email) =>
        new(
            "User.AlreadyExists",
            $"User with email '{email}' already exists",
            ErrorType.Conflict
        );

    public static Error Unauthorized =>
        new(
            "User.Unauthorized",
            "User is not authorized to perform this action",
            ErrorType.Unauthorized
        );

    public static Error PasswordTooWeak =>
        new(
            "User.PasswordWeak",
            "Password does not meet security requirements",
            ErrorType.Validation
        );
}