using KASHOP.BLL.Common;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repositories;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KASHOP.BLL
{
    public class UserManagementService : IUserManagementService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IUnitofWork _unitofWork;
        private readonly ILogger<AuthService> _logger;

        public UserManagementService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IUnitofWork unitofWork, ILogger<AuthService> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _unitofWork = unitofWork;
            _logger = logger;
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

        public async Task<Result<bool>> BlockUserAsync(string userId, BlockUserRequest request, string currentUserId)
        {
            if (userId == currentUserId)
                return Result<bool>.Forbidden(["You can't Block Yourself"]);

            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
                return Result<bool>.NotFound(["User not Found"]);

            var targetRoles = await _userManager.GetRolesAsync(user);

            if (targetRoles.Contains(AppRoles.SuperAdmin))
                return Result<bool>.Forbidden(["SuperAdmin can't Be Blocked"]);

            if (targetRoles.Contains(AppRoles.Admin))
            {
                var currentUser = await _userManager.FindByIdAsync(userId);
                var isSuperAdmin = currentUserId is not null &&
                    await _userManager.IsInRoleAsync(currentUser, AppRoles.SuperAdmin);

                if (!isSuperAdmin)
                    Result<bool>.Forbidden(["Only SuperAdmin can Block Admin"]);
            }

            var blockedUntil = request.DurationInDays is null ? DateTimeOffset.MaxValue :
                DateTimeOffset.UtcNow.AddDays(request.DurationInDays.Value);

            user.BlockUntil = blockedUntil;
            user.BlockReason = request.Reason;
            user.LockoutEnd = blockedUntil;

            await _userManager.UpdateAsync(user);

            await RevokedRefreshTokenAsync(userId);

            _logger.LogWarning("User {userId} was blocked by {AdminId} until {BlockUntil}, Reason {Reason}", userId, currentUserId, blockedUntil, request.Reason);

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> UnBlockUserAsync(string userId, string currentUserId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
                return Result<bool>.NotFound(["User not Found"]);

            var targetRoles = await _userManager.GetRolesAsync(user);

            if (targetRoles.Contains(AppRoles.Admin))
            {
                var currentUser = await _userManager.FindByIdAsync(userId);
                var isSuperAdmin = currentUserId is not null &&
                    await _userManager.IsInRoleAsync(currentUser, AppRoles.SuperAdmin);

                if (!isSuperAdmin)
                    Result<bool>.Forbidden(["Only SuperAdmin can UnBlock Admin"]);
            }

            user.BlockUntil = null;
            user.BlockReason = null;
            user.LockoutEnd = null;
            user.AccessFailedCount = 0;

            await _userManager.UpdateAsync(user);
            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> ChangeRoleAsync(string userId, string currentUserId, ChangeRoleRequest request)
        {
            if (userId == currentUserId)
                return Result<bool>.Forbidden(["You can't Change Your Role"]);

            var role = await _roleManager.FindByNameAsync(request.Role);

            if (role is null)
                return Result<bool>.Validation([$"role {request.Role} does not exist"]);

            var newRole = role.Name;

            var user = await _userManager.FindByIdAsync(userId);
            var currentRoles = await _userManager.GetRolesAsync(user);

            if (currentRoles.Count == 1 && currentRoles[0] == request.Role)
                return Result<bool>.Success(true);

            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, newRole);

            await RevokedRefreshTokenAsync(user.Id);

            return Result<bool>.Success(true);
        }

        //helper methods
        private async Task RevokedRefreshTokenAsync(string userId)
        {
            var activeTokens = await _unitofWork.RefreshTokens.GetAsync(
                filter: t => t.UserId == userId
                && t.RevokedAt == null
                && t.ExpiresAt > DateTimeOffset.UtcNow,
                tracked: true
                );

            foreach (var token in activeTokens)
            {
                token.RevokedAt = DateTime.UtcNow;
            }

            await _unitofWork.SaveChangeAsync();
        }

        private static bool IsBlocked(ApplicationUser user)
        {
            return user.BlockUntil.HasValue
                && user.BlockUntil.Value > DateTimeOffset.UtcNow;
        }
    }
}
