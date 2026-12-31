namespace CleanCart.Domain.Entities;
public class ShoppingCart(Guid customerId)
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CustomerId { get; set; } = customerId;
    public IReadOnlyCollection<ShoppingCartItem> Items => _items.AsReadOnly();
    private readonly List<ShoppingCartItem> _items = new();

    public void AddItem(Guid productId, string productName, decimal
                        productPrice, int quantity)
    {
        var existingItem = _items.SingleOrDefault(item => item.ProductId == productId);

        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
        }

        else
        {
            _items.Add(new ShoppingCartItem(productId, productName, productPrice, quantity));
        }
    }


    public void RemoveItem(Guid productId, int quantity)
    {
        var existingItem = _items.SingleOrDefault(item => item.ProductId == productId);

        if (existingItem != null)
        {
            existingItem.Quantity -= quantity;
            if (existingItem.Quantity <= 0) _items.Remove(existingItem);
        }
    }
}
