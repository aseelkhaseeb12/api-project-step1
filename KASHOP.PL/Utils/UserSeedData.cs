using KASHOP.BLL.Common;
using KASHOP.DAL.Models;
using Microsoft.AspNetCore.Identity;

namespace KASHOP.PL.Utils
{
    public class UserSeedData : ISeedData
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;

        public UserSeedData(UserManager<ApplicationUser> userManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }
        public async Task DataSeed()
        {
            await CreateUserAsync("super@kashop.com", "superadmin", "super_admin", _configuration["SeedUser:SuperAdminPassword"], AppRoles.SuperAdmin);
            await CreateUserAsync("admin@kashop.com", "admin", "admin", _configuration["SeedUser:AdminPassword"], AppRoles.Admin);
            await CreateUserAsync("user@kashop.com", "user", "user", _configuration["SeedUser:UserPassword"], AppRoles.User);
        }

        private async Task CreateUserAsync(string Email, string FullName, string UserName, string Password, string Role)
        {
            if (await _userManager.FindByEmailAsync(Email) is not null) return;

            var user = new ApplicationUser
            {
                UserName = UserName,
                Email = Email,
                FullName = FullName,
                EmailConfirmed = true
            };

            var createResult = await _userManager.CreateAsync(user, Password);
            if (!createResult.Succeeded)
                throw new InvalidOperationException($"Failed to Seed User {Email} : {GetErrors(createResult)}");

            var roleResult = await _userManager.AddToRoleAsync(user, Role);
            if (!roleResult.Succeeded)
                throw new InvalidOperationException($"Failed to Seed Role {Role} to {Email} : {GetErrors(createResult)}");
        }

        private static string GetErrors(IdentityResult result)
        {
            return string.Join(", ", result.Errors.Select(e => e.Description));
        }
    }
}
