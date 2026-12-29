using CleanCart.Domain.Entities;

namespace CleanCart.Application.Interfaces.Data;

public interface IShoppingCartRepository
{
    Task<ShoppingCart?> GetByCustomerIdAsync(Guid customerId);
    Task SaveAsync(ShoppingCart shoppingCart);
}
