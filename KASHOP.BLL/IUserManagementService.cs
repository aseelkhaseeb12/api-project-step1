using KASHOP.BLL.Common;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;

namespace KASHOP.BLL
{
    public interface IUserManagementService
    {
        Task<List<UserResponse>> GetUserAsync(CancellationToken cancellationToken = default);
        Task<Result<bool>> BlockUserAsync(string userId, BlockUserRequest request, string currentUserId);
        Task<Result<bool>> UnBlockUserAsync(string userId, string currentUserId);
        Task<Result<bool>> ChangeRoleAsync(string userId, string currentUserId, ChangeRoleRequest request);
    }
}
