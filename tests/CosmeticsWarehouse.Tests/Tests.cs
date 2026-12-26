using CosmeticsWarehouse.Controllers;
using CosmeticsWarehouse.DAL;
using CosmeticsWarehouse.Domain;
using CosmeticsWarehouse.Services;
using CosmeticsWarehouse.Views;
using Xunit;

namespace CosmeticsWarehouse.Tests;

public class Tests
{
    private const string ValidLine = "1;Matte Lipstick;GlowLab;Lipstick;12.50;40";

    private class FakeRepository(params Product[] products) : IProductRepository
    {
        public LoadResult Load() => new(products, Array.Empty<string>());
    }

    private static InventoryService CreateService() => new(new FakeRepository(
        new Product(1, "Matte Lipstick", "GlowLab", "Lipstick", 12.50m, 40),
        new Product(2, "Face Cream", "PureSkin", "Skincare", 18.00m, 0)));

    private static string Run(string commands)
    {
        var output = new StringWriter();
        var inventory = CreateService();
        var view = new ConsoleView(new StringReader(commands), output);
        ICommand[] list = [new ListCommand(inventory, view), new SearchCommand(inventory, view)];
        new ConsoleApp(list, view).Run();
        return output.ToString();
    }

    [Theory]
    [InlineData("search name=\"face cream\"", "Found: 1")]
    [InlineData("SEARCH Category=LIP maxprice=12.50", "Found: 1")]
    [InlineData("search minqty=0 maxqty=0", "Face Cream")]
    [InlineData("search brand=none", "No products found.")]
    [InlineData("search", "Error: Usage")]
    [InlineData("search name=face cream", "Error: Usage")]
    [InlineData("search name=\"\"", "Error: Usage")]
    [InlineData("search id=abc", "whole number")]
    [InlineData("search minprice=-1", "non-negative")]
    [InlineData("search minprice=20 maxprice=10", "cannot be greater")]
    [InlineData("search color=red", "Unknown parameter")]
    [InlineData("search id=1 id=2", "repeated")]
    [InlineData("list", "Stock value: $500.00")]
    [InlineData("list size", "Sort field")]
    [InlineData("list price up", "Order must be")]
    [InlineData("list price desc now", "Error: Usage")]
    [InlineData("dance", "unknown command")]
    [InlineData("exit", "Goodbye!")]
    public void Command_PrintsExpectedText(string command, string expected) =>
        Assert.Contains(expected, Run(command));

    [Fact]
    public void Sort_Descending_PutsMostExpensiveFirst()
    {
        var inventory = CreateService();
        Assert.Equal(2, inventory.Sort("price", true)[0].Id);
    }

    [Theory]
    [InlineData("bad line")]
    [InlineData("0;A;B;C;1;1")]
    [InlineData("3;;B;C;1;1")]
    [InlineData("3;A;B;C;-1;1")]
    [InlineData("3;A;B;C;1;x")]
    [InlineData("3;A;B;C;99999999;1")]
    public void Parse_SkipsInvalidLine(string line)
    {
        LoadResult result = FileProductRepository.Parse(new[] { line });
        Assert.Empty(result.Products);
        Assert.Single(result.Warnings);
    }

    [Fact]
    public void Parse_SkipsDuplicateId()
    {
        LoadResult result = FileProductRepository.Parse(new[] { ValidLine, ValidLine });
        Assert.Single(result.Products);
        Assert.Single(result.Warnings);
    }
}
