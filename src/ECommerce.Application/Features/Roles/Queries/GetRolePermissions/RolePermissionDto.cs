namespace ECommerce.Application.Features.Roles.Queries.GetRolePermissions;

public class GetRolePermissionDto
{
    public string PermissionName { get; set; } = string.Empty;
    public bool IsSelected { get; set; } = false;
}