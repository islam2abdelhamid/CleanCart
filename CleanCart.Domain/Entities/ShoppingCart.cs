namespace CleanCart.Domain.Entities;
public class ShoppingCart(Guid customerId)
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CustomerId { get; set; } = customerId;
    public IReadOnlyCollection<ShoppingCartItem> Items => _items.AsReadOnly();
    private readonly List<ShoppingCartItem> _items = new();

    public void AddItem(Guid productId, string productName, decimal
                        productPrice, int quantit)
    {
        var existingItem = _items.SingleOrDefault(item => item.ProductId == productId);

        if(existingItem is not null)
        {
            existingItem.Quantity++;
        }

        else
        {
            _items.Add(new ShoppingCartItem(productId, productName, productPrice, quantit));
        }
    }

}
