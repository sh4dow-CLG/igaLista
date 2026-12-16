using System.Globalization;
using System.Xml.Linq;

namespace ShoppingListApp.Models;

public class ShoppingList
{
    private readonly string filePath = Path.Combine(FileSystem.Current.AppDataDirectory, "shopping-list.xml");
    private bool canSave;

    public List<Category> Categories { get; private set; } = new();

    public void Load()
    {
        canSave = false;
        var categories = new List<Category>();

        if (!File.Exists(filePath))
        {
            string[] names = { "Pieczywo", "Nabiał", "Mięso i ryby", "Warzywa i owoce",
                "Napoje", "Słodycze", "Przetwory", "Chemia" };

            foreach (string name in names)
            {
                categories.Add(new Category { Name = name });
            }
        }
        else
        {
            XDocument document = XDocument.Load(filePath);
            XElement? section = document.Root?.Element("Categories");

            if (document.Root?.Name != "ShoppingListApp" || section == null)
                throw new FormatException("Plik nie zawiera listy zakupów.");

            foreach (XElement element in section.Elements("Category"))
            {
                var category = new Category { Name = ReadField(element, "Name") };

                foreach (XElement item in element.Elements("Product"))
                {
                    bool validQuantity = decimal.TryParse(
                        ReadField(item, "Quantity"), CultureInfo.InvariantCulture, out decimal quantity);
                    bool validPurchased = bool.TryParse(ReadField(item, "Purchased"), out bool purchased);

                    if (!validQuantity || quantity <= 0 || !validPurchased)
                        throw new FormatException("Plik zawiera niepoprawne dane produktu.");

                    category.Products.Add(new Product
                    {
                        Name = ReadField(item, "Name"),
                        Unit = ReadField(item, "Unit"),
                        Quantity = quantity,
                        Purchased = purchased
                    });
                }

                categories.Add(category);
            }
        }

        Categories = categories;
        canSave = true;
    }

    private static string ReadField(XElement element, string name)
    {
        string? value = element.Element(name)?.Value.Trim();

        if (string.IsNullOrWhiteSpace(value))
            throw new FormatException("W pliku brakuje pola: " + name);

        return value;
    }

    public void Save()
    {
        if (!canSave)
            throw new InvalidOperationException("Nie można zapisać danych po błędzie odczytu.");

        var categories = new XElement("Categories");

        foreach (Category category in Categories)
        {
            var element = new XElement("Category", new XElement("Name", category.Name));

            foreach (Product product in category.Products)
            {
                element.Add(new XElement("Product",
                    new XElement("Name", product.Name),
                    new XElement("Unit", product.Unit),
                    new XElement("Quantity", product.Quantity),
                    new XElement("Purchased", product.Purchased)));
            }

            categories.Add(element);
        }

        var document = new XDocument(new XElement("ShoppingListApp", categories));
        string temporaryFile = filePath + ".tmp";
        document.Save(temporaryFile);
        File.Move(temporaryFile, filePath, true);
    }
}
