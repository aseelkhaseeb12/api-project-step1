using KASHOP.DAL.Models;

namespace KASHOP.DAL.Repositories
{
    public interface IUnitofWork
    {
        IGenericRepository<Category> Categories { get; }
        IGenericRepository<Product> Products { get; }
        Task<int> SaveChangeAsync(CancellationToken cancellationToken = default);
    }
}
