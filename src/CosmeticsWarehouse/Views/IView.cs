using CosmeticsWarehouse.Domain;

namespace CosmeticsWarehouse.Views;

public interface IView
{
    string? ReadCommand();
    void ShowProducts(IReadOnlyList<Product> products);
    void ShowMenu(IEnumerable<string> commandHelp);
    void ShowMessage(string message);
}
