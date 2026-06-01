namespace ShopDemo.Services;

public class CartService
{
    public List<CartItem> Items { get; } = new();

    public decimal CalculateTotal()
    {
        return Items.Where(i => i.Quantity > 0).Sum(i => i.Price * i.Quantity);
    }
}

public record CartItem(string Name, decimal Price, int Quantity, bool IsActive = true);
