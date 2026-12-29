namespace CleanCart.Domain.Entities;
public class ShoppingCartItem(Guid productId, string productName, decimal productPrice, int quantity)
{
    public Guid ProductId { get; set; } = productId;
    public string ProductName { get; set; } = productName;
    public decimal ProductPrice { get; set; } = productPrice;
    public int Quantity { get; set; } = quantity;
}
