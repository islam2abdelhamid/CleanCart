using CleanCart.Application.Interfaces.Data;
using CleanCart.Application.Interfaces.UseCases;
using CleanCart.Domain.Entities;

namespace CleanCart.Application.UseCases.RemoveItemFromCart;

public class RemoveItemFromCartUseCase(IShoppingCartRepository shoppingCartRepository) : IRemoveItemFromCartUseCase
{
    public async Task RemoveITemFromCartAsync(RemoveItemFromCartInput input)
    {
        ShoppingCart? cart = await shoppingCartRepository.GetByCustomerIdAsync(input.UserId);

        if (cart != null)
        {
            cart.RemoveItem(input.ProductId, input.Quantity);
            await shoppingCartRepository.SaveAsync(cart);
        }
    }
}
