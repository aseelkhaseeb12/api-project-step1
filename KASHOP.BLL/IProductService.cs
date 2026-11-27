using KASHOP.BLL.Common;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;

namespace KASHOP.BLL
{
    public interface IProductService
    {
        Task<List<ProductResponse>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Result<ProductResponse?>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Result<bool>> CreateAsync(ProductRequest request, CancellationToken cancellationToken = default);
        Task<Result<bool>> UpdateAsync(int id, ProductRequest request, CancellationToken cancellationToken = default);
        Task<Result<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
