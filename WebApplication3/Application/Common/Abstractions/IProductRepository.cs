using WebApplication3.Domain;

namespace WebApplication3.Application.Common.Abstractions
{
    public interface IProductRepository
    {
        Task<Product?> GetAsync(Guid id, CancellationToken ct);
        Task<List<Product>> GetAllAsync(CancellationToken ct);
        void Add(Product product);
    }
}
