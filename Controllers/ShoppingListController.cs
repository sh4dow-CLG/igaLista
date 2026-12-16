using System.Globalization;
using ShoppingListApp.Models;

namespace ShoppingListApp.Controllers;

public class ShoppingListController
{
    public ShoppingList Model { get; } = new();

    public static bool TryParseQuantity(string? text, out decimal quantity)
    {
        string value = (text ?? "").Trim().Replace(',', '.');
        return decimal.TryParse(value, CultureInfo.InvariantCulture, out quantity);
    }

    public void AddCategory(string name)
    {
        name = name.Trim();

        if (name.Length == 0)
            throw new FormatException("Podaj nazwę kategorii.");

        foreach (Category existing in Model.Categories)
        {
            if (existing.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                throw new FormatException("Taka kategoria już istnieje.");
        }

        var category = new Category { Name = name };
        Model.Categories.Add(category);

        try
        {
            Model.Save();
        }
        catch
        {
            Model.Categories.Remove(category);
            throw;
        }
    }

    public void AddProduct(string name, decimal quantity, string unit, Category category)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new FormatException("Podaj nazwę produktu.");

        if (string.IsNullOrWhiteSpace(unit))
            throw new FormatException("Podaj jednostkę produktu.");

        if (quantity <= 0)
            throw new FormatException("Ilość musi być większa od zera.");

        if (!Model.Categories.Contains(category))
            throw new FormatException("Wybierz istniejącą kategorię.");

        var product = new Product { Name = name.Trim(), Quantity = quantity, Unit = unit.Trim() };
        category.Products.Add(product);

        try
        {
            Model.Save();
        }
        catch
        {
            category.Products.Remove(product);
            throw;
        }
    }

    public void ChangeQuantity(Product product, decimal quantity)
    {
        if (quantity <= 0)
            throw new FormatException("Ilość musi być większa od zera.");

        decimal previous = product.Quantity;
        product.Quantity = quantity;

        try
        {
            Model.Save();
        }
        catch
        {
            product.Quantity = previous;
            throw;
        }
    }

    public void ChangePurchased(Product product, bool purchased)
    {
        bool previous = product.Purchased;
        product.Purchased = purchased;

        try
        {
            Model.Save();
        }
        catch
        {
            product.Purchased = previous;
            throw;
        }
    }

    public void DeleteProduct(Category category, Product product)
    {
        int index = category.Products.IndexOf(product);

        if (index < 0)
            return;

        category.Products.RemoveAt(index);

        try
        {
            Model.Save();
        }
        catch
        {
            category.Products.Insert(index, product);
            throw;
        }
    }
}
