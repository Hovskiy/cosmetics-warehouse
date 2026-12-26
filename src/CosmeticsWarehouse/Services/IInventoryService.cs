using CosmeticsWarehouse.Domain;

namespace CosmeticsWarehouse.Services;

public interface IInventoryService
{
    IReadOnlyList<Product> Search(IReadOnlyDictionary<string, string> criteria);
    IReadOnlyList<Product> Sort(string field, bool descending);
}
