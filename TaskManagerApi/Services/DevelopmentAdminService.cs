using Microsoft.AspNetCore.Identity;
using TaskManagerApi.Models;

namespace TaskManagerApi.Services
{
    public sealed class DevelopmentAdminService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public DevelopmentAdminService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async System.Threading.Tasks.Task PromoteToAdminAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user is null)
            {
                throw new InvalidOperationException($"No account was found for {email}.");
            }

            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return;
            }

            var result = await _userManager.AddToRoleAsync(user, "Admin");

            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));

                throw new InvalidProgramException(errors);
            }
        }
    }
}
