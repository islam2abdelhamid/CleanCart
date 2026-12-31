using CleanCart.Application.UseCases.CalculateCartTotal;

namespace CleanCart.Application.Interfaces.UseCases;

public interface ICalculateCartTotalUseCase
{
    Task<decimal> CalculateCartTotalAsync(CalculateCartTotalInput input);
}
