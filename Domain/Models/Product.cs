namespace Domain.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public decimal Price { get; set; }
    public long Barcode { get; set; }
    public string? ImagePath { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;

    public int CategoryId { get; set; }
    public Category? Category { get; set; } = null!;
}
