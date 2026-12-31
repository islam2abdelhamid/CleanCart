using CleanCart.Domain.Entities;

namespace CleanCart.Application.Interfaces.Data;

public interface IShoppingCartRepository
{
    Task<ShoppingCart?> GetByUserIdAsync(Guid userId);
    Task SaveAsync(ShoppingCart shoppingCart);
}
