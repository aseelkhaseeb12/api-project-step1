using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;

namespace KASHOP.BLL
{
    public interface IAuthService
    {
        Task<(bool Success, List<string> Errors)> RegisterAsync(RegisterRequest request);
        Task<(bool Success, List<string> Errors, LoginResponse response)> LoginAsync(LoginRequest request);
        Task<(bool Success, string? Error)> ConfirmEmailAsync(string userId, string token);
    }
}
