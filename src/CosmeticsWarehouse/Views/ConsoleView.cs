using System.Globalization;
using CosmeticsWarehouse.Domain;

namespace CosmeticsWarehouse.Views;

public class ConsoleView(TextReader input, TextWriter output) : IView
{
    private const string Row = "{0,-4} {1,-28} {2,-14} {3,-10} {4,10} {5,6}";

    public string? ReadCommand()
    {
        output.Write("\n> ");
        return input.ReadLine();
    }

    public void ShowMessage(string message) => output.WriteLine(message);

    public void ShowMenu(IEnumerable<string> commandHelp)
    {
        output.WriteLine("\nCommands:");
        foreach (string help in commandHelp) output.WriteLine($"  {help}");
        output.WriteLine("  help\n  exit");
    }

    public void ShowProducts(IReadOnlyList<Product> products)
    {
        if (products.Count == 0)
        {
            output.WriteLine("No products found.");
            return;
        }

        string line = new('-', 77);
        output.WriteLine(Row, "ID", "Name", "Brand", "Category", "Price $", "Qty");
        output.WriteLine(line);
        foreach (Product p in products)
            output.WriteLine(Row, p.Id, p.Name, p.Brand, p.Category, Money(p.Price), p.Quantity);

        output.WriteLine(line);
        output.WriteLine($"Found: {products.Count}   Units: {products.Sum(p => (long)p.Quantity)}   " +
                          $"Stock value: ${Money(products.Sum(p => p.Price * p.Quantity))}");
    }

    private static string Money(decimal value) => value.ToString("F2", CultureInfo.InvariantCulture);
}
