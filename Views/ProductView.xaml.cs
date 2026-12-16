using System.Globalization;
using ShoppingListApp.Controllers;
using ShoppingListApp.Models;

namespace ShoppingListApp.Views;

public partial class ProductView : ContentView
{
    private readonly Product product;
    private readonly Category category;
    private readonly ShoppingListController controller;
    private readonly Action refreshPage;

    public ProductView(
        Category category,
        Product product,
        ShoppingListController controller,
        Action refreshPage)
    {
        InitializeComponent();
        this.category = category;
        this.product = product;
        this.controller = controller;
        this.refreshPage = refreshPage;
        BindingContext = product;
        QuantityEntry.Text = product.Quantity.ToString(CultureInfo.CurrentCulture);
        PurchasedCheckBox.IsChecked = product.Purchased;
        DetailsLabel.Text = $"{product.Unit} · {category.Name}";

        if (product.Purchased)
        {
            NameLabel.TextDecorations = TextDecorations.Strikethrough;
            DetailsLabel.Text += " · Kupiony";
        }
    }

    private async Task SaveQuantityAsync(decimal quantity)
    {
        try
        {
            controller.ChangeQuantity(product, quantity);
            refreshPage();
        }
        catch (Exception ex) when (
            ex is IOException or UnauthorizedAccessException or InvalidOperationException or FormatException)
        {
            QuantityEntry.Text = product.Quantity.ToString(CultureInfo.CurrentCulture);
            await Shell.Current.DisplayAlertAsync("Ilość", ex.Message, "OK");
        }
    }

    private async Task ReadQuantityAsync()
    {
        if (!ShoppingListController.TryParseQuantity(QuantityEntry.Text, out decimal quantity) || quantity <= 0)
        {
            QuantityEntry.Text = product.Quantity.ToString(CultureInfo.CurrentCulture);
            await Shell.Current.DisplayAlertAsync("Ilość", "Wpisz ilość większą od zera.", "OK");
            return;
        }

        if (quantity != product.Quantity)
            await SaveQuantityAsync(quantity);
    }

    private async void Quantity_Unfocused(object sender, FocusEventArgs e) => await ReadQuantityAsync();

    private async void Quantity_Completed(object sender, EventArgs e) => await ReadQuantityAsync();

    private async void Decrease_Clicked(object sender, EventArgs e)
    {
        if (product.Quantity <= 1)
        {
            await Shell.Current.DisplayAlertAsync("Ilość", "Po odjęciu jednego ilość byłaby równa zero lub ujemna.", "OK");
            return;
        }

        await SaveQuantityAsync(product.Quantity - 1);
    }

    private async void Increase_Clicked(object sender, EventArgs e)
    {
        if (product.Quantity > decimal.MaxValue - 1)
        {
            await Shell.Current.DisplayAlertAsync("Ilość", "Osiągnięto maksymalną ilość.", "OK");
            return;
        }

        await SaveQuantityAsync(product.Quantity + 1);
    }

    private async void Purchased_Changed(object sender, CheckedChangedEventArgs e)
    {
        if (product.Purchased == e.Value)
            return;

        try
        {
            controller.ChangePurchased(product, e.Value);
            refreshPage();
        }
        catch (Exception ex) when (
            ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            PurchasedCheckBox.IsChecked = product.Purchased;
            await Shell.Current.DisplayAlertAsync("Stan zakupu", ex.Message, "OK");
        }
    }

    private async void Delete_Clicked(object sender, EventArgs e)
    {
        bool confirmed = await Shell.Current.DisplayAlertAsync(
            "Usuwanie produktu",
            $"Usunąć produkt „{product.Name}”?",
            "Usuń",
            "Anuluj");

        if (!confirmed)
            return;

        try
        {
            controller.DeleteProduct(category, product);
            refreshPage();
        }
        catch (Exception ex) when (
            ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            await Shell.Current.DisplayAlertAsync("Usuwanie produktu", ex.Message, "OK");
        }
    }
}
