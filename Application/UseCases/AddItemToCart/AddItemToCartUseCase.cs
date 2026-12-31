
using CleanCart.Application.Interfaces.Data;
using CleanCart.Application.Interfaces.UseCases;
using CleanCart.Domain.Entities;

namespace CleanCart.Application.UseCases.AddItemToCart;

public class AddItemToCartUseCase(IShoppingCartRepository shoppingCartRepository, IProductRepository productRepository) : IAddItemToCartUseCase
{
    public async Task AddItemToCartAsync(AddItemToCartInput input)
    {
        var product = await productRepository.GetProductAsync(input.ProductId);

        if (product is null)
            return; // Alternatively, throw an exception or handle the error as needed

        if (product.StockLevel < input.Quantity)
        {
            throw new InvalidOperationException(
                $"Not enough stock for '{product.Name}'. Requested: {input.Quantity}, Available: {product.StockLevel}");
        }

        var shoppingCart = await shoppingCartRepository.GetByCustomerIdAsync(input.CustomerId)
                           ?? new ShoppingCart(input.CustomerId);

        shoppingCart.AddItem(product.Id, product.Name, product.Price, input.Quantity);

        await shoppingCartRepository.SaveAsync(shoppingCart);

    }
}
