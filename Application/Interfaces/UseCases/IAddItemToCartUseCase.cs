using CleanCart.Application.UseCases.AddItemToCart;

namespace CleanCart.Application.Interfaces.UseCases;

public interface IAddItemToCartUseCase
{
    Task AddItemToCartAsync(AddItemToCartInput input);
}
