
using CleanCart.Domain.Entities;

namespace CleanCart.Application.Interfaces;

public interface IProductRepository
{
    Task<Product?> GetProductAsync(Guid id);
    Task UpdateProductAsnc(Guid id);
}
