namespace ECommerce.Domain.Common.Errors;

public static class RoleErrors
{
    public static Error RoleNotFound(string roleName) => new ("Role.NotFound", $"role { roleName}  not found", ErrorType.NotFound);
    public static Error RoleAlreadyExists(string roleName) => new("Role.AlreadyExists", $"role { roleName } already exists", ErrorType.Conflict);
    public static Error UserAlreadyInRole(string roleName) =>
        new(
            "User.AlreadyInRole",
            $"User is already assigned to the '{roleName}' role",
            ErrorType.Conflict
        );

    public static Error UserNotInRole(string roleName) =>
        new(
            "User.NotInRole",
            $"User is not in the '{roleName}' role",
            ErrorType.NotFound 
        );

    public static Error CannotModifySystemRole(string roleName) =>
        new(
            "Role.CannotModifySystemRole",
            $"System role '{roleName}' cannot be modified or deleted",
            ErrorType.Conflict
        );
    
    
}