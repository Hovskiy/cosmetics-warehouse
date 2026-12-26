namespace CosmeticsWarehouse.Domain;

public record Product(int Id, string Name, string Brand, string Category, decimal Price, int Quantity);
