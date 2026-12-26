using CosmeticsWarehouse.Domain;

namespace CosmeticsWarehouse.DAL;

public record LoadResult(IReadOnlyList<Product> Products, IReadOnlyList<string> Warnings);

public interface IProductRepository
{
    LoadResult Load();
}
