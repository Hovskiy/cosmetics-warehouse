using System.Globalization;
using CosmeticsWarehouse.DAL;
using CosmeticsWarehouse.Domain;

namespace CosmeticsWarehouse.Services;

public class InventoryService : IInventoryService
{
    private readonly IReadOnlyList<Product> _products;

    public InventoryService(IProductRepository repository)
    {
        LoadResult data = repository.Load();
        _products = data.Products;
        Warnings = data.Warnings;
    }

    public int Count => _products.Count;
    public IReadOnlyList<string> Warnings { get; }

    public IReadOnlyList<Product> Search(IReadOnlyDictionary<string, string> criteria)
    {
        List<Func<Product, bool>> filters = criteria.Select(c => BuildFilter(c.Key, c.Value)).ToList();
        CheckRange(criteria, "minprice", "maxprice");
        CheckRange(criteria, "minqty", "maxqty");
        return _products.Where(p => filters.All(f => f(p))).ToList();
    }

    public IReadOnlyList<Product> Sort(string field, bool descending)
    {
        var text = StringComparer.OrdinalIgnoreCase;
        IOrderedEnumerable<Product> Order<T>(Func<Product, T> key, IComparer<T>? comparer = null) =>
            descending ? _products.OrderByDescending(key, comparer) : _products.OrderBy(key, comparer);

        IOrderedEnumerable<Product> sorted = field switch
        {
            "id" => Order(p => p.Id),
            "name" => Order(p => p.Name, text),
            "brand" => Order(p => p.Brand, text),
            "category" => Order(p => p.Category, text),
            "price" => Order(p => p.Price),
            "quantity" => Order(p => p.Quantity),
            _ => throw new ArgumentException("Sort field must be: id, name, brand, category, price, quantity.")
        };
        return sorted.ThenBy(p => p.Id).ToList();
    }

    private static Func<Product, bool> BuildFilter(string key, string value)
    {
        switch (key)
        {
            case "id":
                int id = WholeNumber(key, value);
                return p => p.Id == id;
            case "name": return p => Has(p.Name, value);
            case "brand": return p => Has(p.Brand, value);
            case "category": return p => Has(p.Category, value);
            case "minprice":
                decimal min = Number(key, value);
                return p => p.Price >= min;
            case "maxprice":
                decimal max = Number(key, value);
                return p => p.Price <= max;
            case "minqty":
                int minQty = WholeNumber(key, value);
                return p => p.Quantity >= minQty;
            case "maxqty":
                int maxQty = WholeNumber(key, value);
                return p => p.Quantity <= maxQty;
            default:
                throw new ArgumentException(
                    $"Unknown parameter '{key}'. Allowed: id, name, brand, category, minprice, maxprice, minqty, maxqty.");
        }
    }

    private static bool Has(string text, string part) => text.Contains(part, StringComparison.OrdinalIgnoreCase);

    private static int WholeNumber(string key, string value) =>
        int.TryParse(value, out int n) && n >= 0
            ? n : throw new ArgumentException($"'{key}' must be a non-negative whole number.");

    private static decimal Number(string key, string value) =>
        decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal n) && n >= 0
            ? n : throw new ArgumentException($"'{key}' must be a non-negative number, e.g. 12.50.");

    private static void CheckRange(IReadOnlyDictionary<string, string> c, string minKey, string maxKey)
    {
        if (c.TryGetValue(minKey, out var min) && c.TryGetValue(maxKey, out var max)
            && Number(minKey, min) > Number(maxKey, max))
            throw new ArgumentException($"'{minKey}' cannot be greater than '{maxKey}'.");
    }
}
