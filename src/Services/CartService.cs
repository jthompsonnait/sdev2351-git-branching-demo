namespace ShopDemo.Services;

public class CartService
{
    public List<CartItem> Items { get; } = new();

    // TODO: add a method that totals the items in the cart
}

public record CartItem(string Name, decimal Price, int Quantity, bool IsActive = true);
