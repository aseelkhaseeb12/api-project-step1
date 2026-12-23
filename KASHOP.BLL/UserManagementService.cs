using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Models;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KASHOP.BLL
{
    public class UserManagementService : IUserManagementService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserManagementService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public async Task<List<UserResponse>> GetUserAsync(CancellationToken cancellationToken = default)
        {
            var users = await _userManager.Users.AsNoTracking().ToListAsync(cancellationToken); // Query رقم 1 (بجيب كل اليوزرز)
            var response = new List<UserResponse>();
            foreach (var user in users)
            {
                var role = await _userManager.GetRolesAsync(user); // Query لكل يوزر (N مرة)
                var userResponse = user.Adapt<UserResponse>();
                userResponse.Role = role.FirstOrDefault();
                userResponse.IsBlocked = IsBlocked(user);
                response.Add(userResponse);
            }
            return response;
        }

        private static bool IsBlocked(ApplicationUser user)
        {
            return user.LockoutEnd.HasValue
                && user.LockoutEnd.Value > DateTimeOffset.UtcNow.AddYears(100);
        }
    }
}
