using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using TaskManagerApi.Models;

namespace TaskManagerApi.Services
{
    public sealed class RoleInitializer
    {
        private readonly RoleManager<IdentityRole<int>> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<RoleInitializer> _logger;

        private static readonly string[]
            Roles =
            [
                "User",
                "Admin"
            ];

        public RoleInitializer(RoleManager<IdentityRole<int>> roleManager, UserManager<ApplicationUser> userManager, ILogger<RoleInitializer> logger)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _logger = logger;
        }

        public async System.Threading.Tasks.Task InitializeAsync()
        {
            foreach (var roleName in Roles)
            {
                if (await _roleManager.RoleExistsAsync(roleName))
                {
                    continue;
                }

                var roleResult = await _roleManager.CreateAsync(new IdentityRole<int>(roleName));

                if (!roleResult.Succeeded)
                {
                    var errors = string.Join("; ", roleResult.Errors.Select(e => e.Description));

                    throw new InvalidOperationException(errors);
                }

                _logger.LogInformation("Created role {RoleName}", roleName);
            }

            // Give existing users without any roles the default User role.

            var users = await _userManager.Users.ToListAsync();

            foreach (var user in users)
            {
                var existingRoles = await _userManager.GetRolesAsync(user);

                if (existingRoles.Count > 0)
                {
                    continue;
                }

                var userRoleResult = await _userManager.AddToRoleAsync(user, "User");

                if (!userRoleResult.Succeeded)
                {
                    var errors = string.Join("; ", userRoleResult.Errors.Select(e => e.Description));

                    throw new InvalidOperationException(errors);
                }

                _logger.LogInformation("Assigned the User role to existing user {UserId}", user.Id);
            }
        }
    }
}