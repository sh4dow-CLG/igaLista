namespace ShoppingListApp.Models;

public class Product
{
    public string Name { get; set; } = "";
    public string Unit { get; set; } = "";
    public decimal Quantity { get; set; }
    public bool Purchased { get; set; }
}
