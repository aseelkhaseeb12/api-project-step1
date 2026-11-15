using KASHOP.DAL.DTO.Requests;

namespace KASHOP.BLL
{
    public interface IAuthService
    {
        Task<(bool Success, List<string> Errors)> RegisterAsync(RegisterRequest request);
    }
}
