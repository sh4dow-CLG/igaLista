using ShoppingListApp.Controllers;
using ShoppingListApp.Models;

namespace ShoppingListApp.Views;

public partial class CategoryView : ContentView
{
    public Category Category { get; }
    public bool IsExpanded => ProductList.IsVisible;

    public CategoryView(
        Category category,
        ShoppingListController controller,
        bool expanded,
        Action refreshPage)
    {
        InitializeComponent();
        Category = category;
        ProductList.IsVisible = expanded;

        var products = category.Products.OrderBy(product => product.Purchased);

        foreach (Product product in products)
        {
            var view = new ProductView(category, product, controller, refreshPage);
            ProductList.Children.Add(view);
        }

        UpdateHeader();
    }

    private void Header_Clicked(object sender, EventArgs e)
    {
        ProductList.IsVisible = !ProductList.IsVisible;
        UpdateHeader();
    }

    private void UpdateHeader()
    {
        string action = IsExpanded ? "Zwiń" : "Rozwiń";
        CategoryHeader.Text = $"{Category.Name} ({Category.Products.Count}) · {action}";
    }
}
