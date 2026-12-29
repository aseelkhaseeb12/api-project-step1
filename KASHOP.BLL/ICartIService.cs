using KASHOP.BLL.Common;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;

namespace KASHOP.BLL
{
    public interface ICartService
    {
        Task<CartResponse> GetCartAsync(string userId, CancellationToken cancellationToken = default);
        Task<Result<bool>> AddToCartAsync(string userId, AddToCartRequest request, CancellationToken cancellationToken = default);
    }
}
