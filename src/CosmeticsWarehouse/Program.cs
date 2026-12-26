using CosmeticsWarehouse.Controllers;
using CosmeticsWarehouse.DAL;
using CosmeticsWarehouse.Services;
using CosmeticsWarehouse.Views;

const string Email = "erlan_mustakimov@student.itpu.uz";

var view = new ConsoleView(Console.In, Console.Out);
InventoryService inventory;
try
{
    string path = Path.Combine(AppContext.BaseDirectory, "inventory.txt");
    inventory = new InventoryService(new FileProductRepository(path));
}
catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
{
    view.ShowMessage($"Error: cannot read the inventory file. {ex.Message}");
    return 1;
}

foreach (string warning in inventory.Warnings) view.ShowMessage($"Warning: {warning}");

view.ShowMessage("=== Cosmetics Warehouse Search System ===");
view.ShowMessage("Version: 1.0.0   Created: 26.12.2026");
view.ShowMessage($"Developer: Yerlan Mustakimov <{Email}>");
view.ShowMessage($"Products loaded: {inventory.Count}");

ICommand[] commands = [new ListCommand(inventory, view), new SearchCommand(inventory, view)];
new ConsoleApp(commands, view).Run();
return 0;
