using CleanCart.Application.UseCases;
namespace CleanCart.Application.Interfaces.UseCases;

public interface IAddItemToCartUseCase
{
    Task AddItemToCartAsync(AddItemToCartInput input);
}
