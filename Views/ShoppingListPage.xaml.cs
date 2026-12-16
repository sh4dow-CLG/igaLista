using System.Xml;
using ShoppingListApp.Controllers;
using ShoppingListApp.Models;

namespace ShoppingListApp.Views;

public partial class ShoppingListPage : ContentPage
{
    private readonly ShoppingListController controller = new();
    private bool loadAttempted;

    public ShoppingListPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (loadAttempted)
            return;

        loadAttempted = true;

        try
        {
            controller.Model.Load();
            RefreshCategories();
        }
        catch (Exception ex) when (
            ex is IOException or UnauthorizedAccessException or XmlException or FormatException)
        {
            PageContent.IsEnabled = false;
            await DisplayAlertAsync("Błąd odczytu", ex.Message, "OK");
        }
    }

    private void RefreshCategories()
    {
        var expanded = new Dictionary<Category, bool>();

        foreach (CategoryView view in CategoryList.Children)
        {
            expanded[view.Category] = view.IsExpanded;
        }

        CategoryList.Children.Clear();

        foreach (Category category in controller.Model.Categories)
        {
            if (category.Products.Count == 0)
                continue;

            bool isExpanded = true;

            if (expanded.ContainsKey(category))
                isExpanded = expanded[category];

            CategoryList.Children.Add(new CategoryView(category, controller, isExpanded, RefreshCategories));
        }

        EmptyList.IsVisible = CategoryList.Children.Count == 0;
    }

    private void ShowPanel(VerticalStackLayout panel)
    {
        ListPanel.IsVisible = panel == ListPanel;
        ProductPanel.IsVisible = panel == ProductPanel;
        CategoryPanel.IsVisible = panel == CategoryPanel;
    }

    private void OpenProduct_Clicked(object sender, EventArgs e)
    {
        ProductCategory.ItemsSource = null;
        ProductCategory.ItemsSource = controller.Model.Categories;
        ProductCategory.SelectedIndex = 0;
        ShowPanel(ProductPanel);
        ProductName.Focus();
    }

    private void OpenCategory_Clicked(object sender, EventArgs e)
    {
        ShowPanel(CategoryPanel);
        CategoryName.Focus();
    }

    private void Cancel_Clicked(object sender, EventArgs e) => ShowPanel(ListPanel);

    private async void AddCategory_Clicked(object sender, EventArgs e)
    {
        try
        {
            controller.AddCategory(CategoryName.Text ?? "");
            CategoryName.Text = "";
            ShowPanel(ListPanel);
        }
        catch (Exception ex) when (
            ex is IOException or UnauthorizedAccessException or InvalidOperationException or FormatException)
        {
            await DisplayAlertAsync("Kategoria", ex.Message, "OK");
        }
    }

    private async void AddProduct_Clicked(object sender, EventArgs e)
    {
        if (!ShoppingListController.TryParseQuantity(ProductQuantity.Text, out decimal quantity))
        {
            await DisplayAlertAsync("Produkt", "Wpisz poprawną ilość.", "OK");
            return;
        }

        if (ProductCategory.SelectedItem is not Category category)
        {
            await DisplayAlertAsync("Produkt", "Najpierw dodaj i wybierz kategorię.", "OK");
            return;
        }

        try
        {
            controller.AddProduct(ProductName.Text ?? "", quantity, ProductUnit.Text ?? "", category);
            ProductName.Text = "";
            ProductQuantity.Text = "1";
            ProductUnit.Text = "szt.";
            RefreshCategories();
            ShowPanel(ListPanel);
        }
        catch (Exception ex) when (
            ex is IOException or UnauthorizedAccessException or InvalidOperationException or FormatException)
        {
            await DisplayAlertAsync("Produkt", ex.Message, "OK");
        }
    }
}
