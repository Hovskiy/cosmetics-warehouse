using System.Text.RegularExpressions;
using CosmeticsWarehouse.Services;
using CosmeticsWarehouse.Views;

namespace CosmeticsWarehouse.Controllers;

public interface ICommand
{
    string Name { get; }
    string Help { get; }
    void Execute(string arguments);
}

public class ListCommand(IInventoryService inventory, IView view) : ICommand
{
    public string Name => "list";
    public string Help => "list [id|name|brand|category|price|quantity] [asc|desc]";

    public void Execute(string arguments)
    {
        string[] a = arguments.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (a.Length > 2) throw new ArgumentException($"Usage: {Help}");

        string order = a.Length > 1 ? a[1] : "asc";
        if (order is not ("asc" or "desc")) throw new ArgumentException("Order must be 'asc' or 'desc'.");

        view.ShowProducts(inventory.Sort(a.Length > 0 ? a[0] : "id", order == "desc"));
    }
}

public partial class SearchCommand(IInventoryService inventory, IView view) : ICommand
{
    public string Name => "search";
    public string Help => "search key=value ... (id, name, brand, category, minprice, maxprice, minqty, maxqty)";

    public void Execute(string arguments) => view.ShowProducts(inventory.Search(ParseCriteria(arguments)));

    [GeneratedRegex("(?<!\\S)(\\w+)=(?:\"([^\"]+)\"|([^\\s\"]+))(?!\\S)")]
    private static partial Regex Pair();

    private Dictionary<string, string> ParseCriteria(string arguments)
    {
        var criteria = new Dictionary<string, string>();
        foreach (Match m in Pair().Matches(arguments))
        {
            string key = m.Groups[1].Value.ToLowerInvariant();
            string value = m.Groups[2].Success ? m.Groups[2].Value : m.Groups[3].Value;
            if (!criteria.TryAdd(key, value))
                throw new ArgumentException($"Parameter '{key}' is repeated.");
        }

        if (criteria.Count == 0 || !string.IsNullOrWhiteSpace(Pair().Replace(arguments, "")))
            throw new ArgumentException($"Usage: {Help}. Use quotes for spaces: name=\"face cream\"");
        return criteria;
    }
}
