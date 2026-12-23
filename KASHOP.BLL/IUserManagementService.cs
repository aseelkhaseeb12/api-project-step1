using KASHOP.DAL.DTO.Responses;

namespace KASHOP.BLL
{
    public interface IUserManagementService
    {
        Task<List<UserResponse>> GetUserAsync(CancellationToken cancellationToken = default);
    }
}
