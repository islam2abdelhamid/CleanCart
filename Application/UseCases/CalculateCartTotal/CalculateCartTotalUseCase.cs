using CleanCart.Application.Interfaces.Data;
using CleanCart.Application.Interfaces.UseCases;
using CleanCart.Domain.Entities;

namespace CleanCart.Application.UseCases.CalculateCartTotal;

public class CalculateCartTotalUseCase(IShoppingCartRepository shoppingCartRepository) : ICalculateCartTotalUseCase
{
    const decimal TAX_RATE = 0.8m;

    public async Task<decimal> CalculateCartTotalAsync(CalculateCartTotalInput input)
    {
        var shoppingCart = await shoppingCartRepository.GetByCustomerIdAsync(input.CustomerId);

        var subtotal = CalculateSubtotal(shoppingCart);
        var tax = CalculateTax(subtotal);

        return subtotal + tax;
    }

    decimal CalculateSubtotal(ShoppingCart? shoppingCart) => shoppingCart?.Items.Sum(item => item.ProductPrice * item.Quantity) ?? 0;

    decimal CalculateTax(decimal subtotal) => subtotal * TAX_RATE;
}
