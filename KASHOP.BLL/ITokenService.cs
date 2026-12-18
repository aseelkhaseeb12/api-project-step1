using KASHOP.DAL.Models;

namespace KASHOP.BLL
{
    public interface ITokenService
    {
        Task<string> GenerateJwt(ApplicationUser user);
        string GenerateRefreshToken();
        string HashToken(string token);
    }
}