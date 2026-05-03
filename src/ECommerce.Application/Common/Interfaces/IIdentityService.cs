using ECommerce.Domain.Common.Models;

namespace ECommerce.Domain.Common.Interfaces;

public interface IIdentityService
{
    Task<(Result Result, string UserId )> CreateUserAsync(string userName, string password);
    Task<Result> DeleteUserAsync(string userId);
    
    Task<Result> CreateRoleAsync(string roleName);
    Task<Result> DeleteRoleAsync(string roleName);
    Task<bool> IsUserInRoleAsync(string userId, string roleName);
    Task<Result> AddUserToRoleAsync(string userId, string roleName);
}