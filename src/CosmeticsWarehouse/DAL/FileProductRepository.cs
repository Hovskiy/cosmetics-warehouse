using System.Globalization;
using CosmeticsWarehouse.Domain;

namespace CosmeticsWarehouse.DAL;

public class FileProductRepository(string path) : IProductRepository
{
    private const decimal MaxPrice = 1_000_000m;

    public LoadResult Load() => Parse(File.ReadLines(path));

    public static LoadResult Parse(IEnumerable<string> lines)
    {
        var products = new List<Product>();
        var warnings = new List<string>();
        var ids = new HashSet<int>();
        int number = 0;

        foreach (string line in lines)
        {
            number++;
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith('#')) continue;

            Product? product = ParseLine(line);
            if (product is not null && ids.Add(product.Id))
                products.Add(product);
            else
                warnings.Add($"Line {number} skipped (wrong format or duplicate ID).");
        }
        return new LoadResult(products, warnings);
    }

    private static Product? ParseLine(string line)
    {
        string[] p = line.Split(';', StringSplitOptions.TrimEntries);
        bool valid = p.Length == 6
            & int.TryParse(p.ElementAtOrDefault(0), out int id)
            & decimal.TryParse(p.ElementAtOrDefault(4), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price)
            & int.TryParse(p.ElementAtOrDefault(5), out int quantity);

        return valid && id > 0 && p[1].Length > 0 && p[2].Length > 0 && p[3].Length > 0
               && price >= 0 && price <= MaxPrice && quantity >= 0
            ? new Product(id, p[1], p[2], p[3], price, quantity)
            : null;
    }
}
