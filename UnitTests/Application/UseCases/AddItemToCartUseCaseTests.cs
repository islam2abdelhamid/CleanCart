using CleanCart.Application.Interfaces.Data;
using NSubstitute;

namespace CleanCart.UnitTests.Application.UseCases;

public class AddItemToCartUseCaseTests
{
    [Fact]
    public async Task AddItemToCartAsync_ValidInput_AddsItemToCart()
    {

        var shoppingCartRepository = Substitute.For<IShoppingCartRepository>();
        

    }
}