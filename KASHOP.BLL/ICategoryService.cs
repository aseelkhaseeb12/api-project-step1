using KASHOP.BLL.Common;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;

namespace KASHOP.BLL
{
    public interface ICategoryService
    {
        Task<List<CategoryResponse>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Result<CategoryResponse?>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Result<bool>> CreateAsync(CategoryRequest request, CancellationToken cancellationToken = default);
        Task<Result<bool>> UpdateAsync(int id, CategoryRequest request, CancellationToken cancellationToken = default);
        Task<Result<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
