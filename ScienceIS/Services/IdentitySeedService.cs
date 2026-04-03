using Microsoft.AspNetCore.Identity;
using ScienceIS.Models.Auth;

namespace ScienceIS.Services
{
    public class IdentitySeedService
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public IdentitySeedService(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task SeedAsync()
        {
            var roles = new[] { AppRoles.Manager, AppRoles.Worker, AppRoles.User };
            foreach (var role in roles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    await _roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            await EnsureUserAsync("manager@scienceis.local", "Manager123!", "Системный менеджер", AppRoles.Manager);
            await EnsureUserAsync("worker@scienceis.local", "Worker123!", "Научный работник", AppRoles.Worker);
            await EnsureUserAsync("user@scienceis.local", "User123!", "Пользователь системы", AppRoles.User);
        }

        private async Task EnsureUserAsync(string email, string password, string fullName, string role)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = fullName,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
                }
            }

            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Contains(role))
            {
                await _userManager.AddToRoleAsync(user, role);
            }
        }
    }
}
