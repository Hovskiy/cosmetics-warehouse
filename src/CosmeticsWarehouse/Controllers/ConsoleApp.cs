using CosmeticsWarehouse.Views;

namespace CosmeticsWarehouse.Controllers;

public class ConsoleApp(IEnumerable<ICommand> commands, IView view)
{
    private readonly Dictionary<string, ICommand> _commands =
        commands.ToDictionary(c => c.Name, StringComparer.OrdinalIgnoreCase);

    public void Run()
    {
        PrintMenu();
        while (true)
        {
            string? line = view.ReadCommand();
            if (line is null) return;

            string[] parts = line.Trim().Split(' ', 2);
            string name = parts[0].ToLowerInvariant();
            string arguments = parts.Length > 1 ? parts[1].Trim() : "";

            if (name == "exit")
            {
                view.ShowMessage("Goodbye!");
                return;
            }
            if (name == "help") PrintMenu();
            else if (name.Length > 0) Execute(name, arguments);
        }
    }

    private void Execute(string name, string arguments)
    {
        if (!_commands.TryGetValue(name, out ICommand? command))
        {
            view.ShowMessage($"Error: unknown command '{name}'. Type 'help'.");
            return;
        }
        try { command.Execute(arguments); }
        catch (ArgumentException ex) { view.ShowMessage($"Error: {ex.Message}"); }
    }

    private void PrintMenu() => view.ShowMenu(_commands.Values.Select(c => c.Help));
}
