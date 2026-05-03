using ECommerce.Domain.Common.Errors;
using ECommerce.Domain.Common.Interfaces;
using ECommerce.Domain.Common.Models;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Infrastructure.Identity;

public class IdentityService : IIdentityService

{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public IdentityService(UserManager<ApplicationUser> userManager,  RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }
    
    public async Task<(Result Result, string UserId)> CreateUserAsync(string userName, string password)
    {
        var user = new ApplicationUser()
        {
            UserName = userName,
            Email = userName,
        };
        
        var result = await _userManager.CreateAsync(user, password);
        return (result.ToIdentityResult(), user.Id);
        
    }

    public async Task<Result> DeleteUserAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        
        return user != null ? await DeleteUserAsync(user) : Result.Success();
    }

    public async Task<Result> CreateRoleAsync(string roleName)
    {
        var roleExists = await _roleManager.RoleExistsAsync(roleName);
        if (roleExists)
            return Result.Failure(new[] {RoleErrors.RoleAlreadyExists(roleName)});
        
        var result = await _roleManager.CreateAsync(new IdentityRole(roleName));
        
        return result.ToIdentityResult();
        
    }

    public Task<Result> DeleteRoleAsync(string roleName)
    {
        throw new NotImplementedException();
    }

    public Task<bool> IsUserInRoleAsync(string userId, string roleName)
    {
        throw new NotImplementedException();
    }

    public Task<Result> AddUserToRoleAsync(string userId, string roleName)
    {
        throw new NotImplementedException();
    }

    private async Task<Result> DeleteUserAsync(ApplicationUser user)
    {
        var result = await _userManager.DeleteAsync(user);

        return result.ToIdentityResult();

    }
}