using CleanCart.Application.UseCases.RemoveItemFromCart;

namespace CleanCart.Application.Interfaces.UseCases;

public interface IRemoveItemFromCartUseCase
{
    Task RemoveITemFromCartAsync(RemoveItemFromCartInput input);
}
